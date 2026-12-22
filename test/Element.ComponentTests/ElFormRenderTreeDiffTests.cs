using Bunit;
using ElementPlus;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ElementPlus.ComponentTests
{
    /// <summary>
    /// ElForm 手写渲染树的序列号回归护栏。
    ///
    /// 历史隐患：BuildRenderTree 用 `var seq = 1; seq++` 连续分配，
    /// 且 `Name` 条件帧位于 onsubmit / 事件 / AddElementReferenceCapture 之前。
    /// Name 由空变非空（或反之）会令后续帧序列号整体平移，元素引用捕获
    /// 与旧树同序列的异类型帧相撞 → Blazor diff 抛
    /// NotImplementedException: Unexpected frame type during RemoveOldFrame: ElementReferenceCapture。
    /// 修法：条件帧也占固定槽位（跳过不占用后续编号）。
    /// </summary>
    public class ElFormRenderTreeDiffTests : BunitContext
    {
        public ElFormRenderTreeDiffTests()
        {
            Services.AddElementPlusServices();
        }

        [Fact]
        public void NameAppears_KeepsRenderTreeDiffable()
        {
            var cut = Render<ElForm>();
            Assert.Empty(cut.Find("form").GetAttribute("name") ?? string.Empty);

            cut.Render(p => p.Add(x => x.Name, "order-form"));

            Assert.Equal("order-form", cut.Find("form").GetAttribute("name"));
        }

    }
}
