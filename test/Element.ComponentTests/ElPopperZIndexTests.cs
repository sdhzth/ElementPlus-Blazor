using Bunit;
using ElementPlus;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Xunit;

namespace ElementPlus.ComponentTests
{
    /// <summary>
    /// 浮层 z-index 全局递增栈（<see cref="PopperZIndex"/>）：Tooltip/Popconfirm/Popover 嵌套使用时，
    /// 后打开的浮层必须盖在先打开的上面。bUnit 没有布局引擎，这里钉的是「取号边沿 + 相对大小 + 幂等」，
    /// 真实叠放由 Playwright 探针（verify-tooltip-popconfirm.cjs）实测。
    /// </summary>
    public class ElPopperZIndexTests : BunitContext
    {
        public ElPopperZIndexTests()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            Services.AddElementPlusServices();
        }

        private static int OffsetOf(string style)
        {
            // z-index:calc(var(--el-index-popper, 2000) + N)
            var marker = " + ";
            var i = style.IndexOf(marker);
            Assert.True(i >= 0, $"未找到 z-index 偏移，style={style}");
            var tail = style.Substring(i + marker.Length);
            var end = tail.IndexOf(')');
            Assert.True(end > 0, $"偏移格式异常，style={style}");
            return int.Parse(tail.Substring(0, end));
        }

        [Fact]
        public void AllPoppers_UseScopedCalcStyle()
        {
            var tip = Render<ElTooltip>(p => p.Add(x => x.Content, "提示").AddChildContent("<button>t</button>"));
            tip.Find(".el-tooltip__trigger").MouseEnter();
            var tipStyle = tip.Find(".el-tooltip__popper").GetAttribute("style");
            Assert.Contains("calc(var(--el-index-popper, 2000) + ", tipStyle);

            var conf = Render<ElPopconfirm>(p => p.Add(x => x.Title, "确认?").AddChildContent("<button>c</button>"));
            conf.Find(".el-popconfirm__reference-wrapper").Click();
            Assert.Contains("calc(var(--el-index-popper, 2000) + ", conf.Find(".el-popconfirm").GetAttribute("style"));

            var pop = Render<ElPopover>(p => p.Add(x => x.Content, "内容").AddChildContent("<button>p</button>"));
            pop.Find(".el-popover__reference-wrapper").MouseEnter();
            pop.WaitForAssertion(() => Assert.Single(pop.FindAll(".el-popover")), timeout: TestWait.Timeout);
            Assert.Contains("calc(var(--el-index-popper, 2000) + ", pop.Find(".el-popover").GetAttribute("style"));
        }

        [Fact]
        public void LaterOpenedPopperGetsHigherOffset()
        {
            // 同一测试内先后打开：tooltip 先、popconfirm 后 → 后者偏移必须更大
            var tip = Render<ElTooltip>(p => p.Add(x => x.Content, "提示").AddChildContent("<button>t</button>"));
            tip.Find(".el-tooltip__trigger").MouseEnter();
            var tipOffset = OffsetOf(tip.Find(".el-tooltip__popper").GetAttribute("style"));

            var conf = Render<ElPopconfirm>(p => p.Add(x => x.Title, "确认?").AddChildContent("<button>c</button>"));
            conf.Find(".el-popconfirm__reference-wrapper").Click();
            var confOffset = OffsetOf(conf.Find(".el-popconfirm").GetAttribute("style"));

            Assert.True(confOffset > tipOffset, $"后开的确认框偏移应更大：tooltip={tipOffset}, confirm={confOffset}");
        }

        [Fact]
        public void ReRenderWhileVisibleDoesNotChangeOffset()
        {
            var conf = Render<ElPopconfirm>(p => p.Add(x => x.Title, "确认?").AddChildContent("<button>c</button>"));
            conf.Find(".el-popconfirm__reference-wrapper").Click();
            var before = OffsetOf(conf.Find(".el-popconfirm").GetAttribute("style"));

            // 停留在显示态的多次重渲染不应重新取号（幂等）
            conf.Render();
            conf.Render();
            var after = OffsetOf(conf.Find(".el-popconfirm").GetAttribute("style"));

            Assert.Equal(before, after);
        }

        [Fact]
        public void ReopenGetsFreshHigherOffset()
        {
            var conf = Render<ElPopconfirm>(p => p.Add(x => x.Title, "确认?").AddChildContent("<button>c</button>"));
            var wrapper = conf.Find(".el-popconfirm__reference-wrapper");
            wrapper.Click();
            var first = OffsetOf(conf.Find(".el-popconfirm").GetAttribute("style"));

            // 关闭 → 再开：应拿到更大的偏移（后开在上，避免停留在旧层级）
            wrapper.Click();
            Assert.Empty(conf.FindAll(".el-popconfirm"));
            wrapper.Click();
            var second = OffsetOf(conf.Find(".el-popconfirm").GetAttribute("style"));

            Assert.True(second > first, $"重开偏移应更大：first={first}, second={second}");
        }

        [Fact]
        public void PopperZIndex_NextMonotonic()
        {
            var a = PopperZIndex.Next();
            var b = PopperZIndex.Next();
            var c = PopperZIndex.Next();
            Assert.True(b > a && c > b, $"全局分配器应单调递增：{a},{b},{c}");
            Assert.Contains("calc(var(--el-index-popper, 2000) + ", PopperZIndex.Style(a));
        }
    }
}
