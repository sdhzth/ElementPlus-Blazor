using Bunit;
using ElementPlus;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using Xunit;

namespace ElementPlus.ComponentTests
{
    /// <summary>
    /// 表头/表体两张独立 &lt;table&gt; 必须都内联 table-layout:fixed。
    ///
    /// 根因（消费方实拍：Shijian 页标题列与内容整体错位、中间多出空白窄列）：
    /// 本库的表头(.el-table__header)与表体(.el-table__body)是两张独立 table，只为默认 fixed 而依赖
    /// wwwroot/css/index.css。一旦宿主 CSS（页面样式 / 第三方 CSS 框架 / 打包器顺序变化）把它们
    /// 覆盖成 table-layout:auto，两张表就会各自按内容算列宽、越往右偏差越大（实测偏差达数百 px）。
    /// 对齐 Element Plus：布局模式属于表格自身契约，应内联在 style 上，外部 CSS 无法覆盖。
    /// </summary>
    public class ElTableTableLayoutTests : BunitContext
    {
        public ElTableTableLayoutTests()
        {
            Services.AddElementPlusServices();
            JSInterop.Mode = JSRuntimeMode.Loose;
        }

        public class Row { public string Name { get; set; } }

        private IRenderedComponent<ElTable> Render(string tableLayout = null)
        {
            var child = new RenderFragment(b =>
            {
                b.OpenComponent<ElTableColumn>(0);
                b.AddAttribute(1, "Property", "Name");
                b.AddAttribute(2, "Text", "名称");
                b.CloseComponent();
            });
            return Render<ElTable>(p => p
                .Add(x => x.DataSource, new List<Row>())
                .Add(x => x.AutoGenerateColumns, false)
                .Add(x => x.HasSelectionColumn, false)
                .Add(x => x.TableLayout, tableLayout)
                .AddChildContent(child));
        }

        [Fact]
        public void Default_PinsFixedOnHeaderAndBody()
        {
            var cut = Render();
            var header = cut.Find(".el-table__header").GetAttribute("style");
            var body = cut.Find(".el-table__body").GetAttribute("style");
            Assert.Contains("table-layout:fixed", header);
            Assert.Contains("table-layout:fixed", body);
        }

        [Theory]
        [InlineData("auto")]
        [InlineData("fixed")]
        public void ExplicitTableLayout_IsRespectedOnBothTables(string value)
        {
            var cut = Render(value);
            Assert.Contains($"table-layout:{value}", cut.Find(".el-table__header").GetAttribute("style"));
            Assert.Contains($"table-layout:{value}", cut.Find(".el-table__body").GetAttribute("style"));
        }

        [Fact]
        public void Css_PinsFixedWithImportantOnBothTables()
        {
            // 库 CSS 必须给表头/表体钉死 table-layout:fixed!important：
            // 消费方页面样式（app.css 等在库 CSS 之后加载）会以普通优先级覆盖无 !important 的 fixed，
            // 两张独立 table 各自算列宽 → 标题列与内容错位。
            var root = FindRepoRoot();
            var css = System.IO.File.ReadAllText(System.IO.Path.Combine(root, "src", "Components", "wwwroot", "css", "index.css"));
            Assert.Contains(".el-table__body,.el-table__footer,.el-table__header{table-layout:fixed!important", css);
        }

        private static string FindRepoRoot()
        {
            var dir = new System.IO.DirectoryInfo(System.AppContext.BaseDirectory);
            while (dir != null && !System.IO.File.Exists(System.IO.Path.Combine(dir.FullName, "src", "Components", "wwwroot", "css", "index.css")))
                dir = dir.Parent;
            Assert.NotNull(dir);
            return dir.FullName;
        }
    }
}
