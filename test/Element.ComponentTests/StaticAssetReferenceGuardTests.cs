using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace ElementPlus.ComponentTests
{
    /// <summary>
    /// 静态资源引用守卫：C# 里写死的 _content/... 资源路径必须在库 wwwroot 里有对应文件。
    /// bUnit 不加载真实静态资源，拼错路径永远绿；本轮用真实 dev server 逐个探测确认
    /// 库 CSS/字体/JS/语言 JSON 与 X/Markdown 的 JS 全部 HTTP 200，这里把结论固化为文件守卫。
    /// </summary>
    public class StaticAssetReferenceGuardTests
    {
        private static string FindRepoRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "src", "Components", "Element.csproj")))
                {
                    return dir.FullName;
                }
                dir = dir.Parent;
            }
            throw new InvalidOperationException("找不到仓库根。 ");
        }

        [Fact]
        public void HardcodedContentAssetPathsResolveToRealFiles()
        {
            var root = FindRepoRoot();
            // 静态资源 web root 名到磁盘源目录的映射
            var webRootToSource = new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            webRootToSource.Add("Element-Plus", "src/Components/wwwroot");
            webRootToSource.Add("Element-Plus.X", "src/X/wwwroot");
            webRootToSource.Add("Element-Plus.Markdown", "src/Markdown/wwwroot");

            var csFiles = Directory.GetFiles(Path.Combine(root, "src"), "*.cs", SearchOption.AllDirectories)
                .Where(p => !p.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar)
                         && !p.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar))
                .ToArray();

            var pathPattern = new Regex(@"_content/([A-Za-z0-9_.-]+)/([A-Za-z0-9_./-]+\.[A-Za-z0-9]+)");
            var checkedCount = 0;
            foreach (var cs in csFiles)
            {
                var text = File.ReadAllText(cs);
                foreach (Match m in pathPattern.Matches(text))
                {
                    var webRoot = m.Groups[1].Value;
                    var relative = m.Groups[2].Value;
                    // 跳过通配/{locale}.json 这类模板写法
                    if (relative.Contains("{") || relative.Contains("*"))
                    {
                        continue;
                    }
                    Assert.True(webRootToSource.TryGetValue(webRoot, out var sourceDir),
                        Path.GetFileName(cs) + " 引用了未知静态资源根：" + webRoot);
                    var full = Path.Combine(root, sourceDir, relative.Replace('/', Path.DirectorySeparatorChar));
                    Assert.True(File.Exists(full),
                        Path.GetFileName(cs) + " 引用的静态资源不存在：" + m.Value);
                    checkedCount++;
                }
            }
            Assert.True(checkedCount >= 3, "只扫到 " + checkedCount + " 处静态资源引用，正则或路径已失效");
        }
    }
}
