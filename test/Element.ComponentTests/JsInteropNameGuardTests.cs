using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace ElementPlus.ComponentTests
{
    /// <summary>
    /// JS interop 名字守卫：C# 里 InvokeAsync/InvokeVoidAsync 调用的自定义 JS 函数，
    /// 必须在库的 wwwroot JS 文件里有定义。bUnit 的 JSRuntime 是 mock，这种名字漂移
    /// 单测永远绿，只有真实浏览器跑到那条路径才抛 JSException。
    ///
    /// 历史坑：ElementHelper / ElementJS 的 ChildMoveToBodyAsync 调用 "childMoveToBody"，
    /// 但 JS 里早改名为 elementTeleportToBody（ElImage 用的新名字），两处旧调用从未被
    /// 浏览器回归触发，一直是坏的。
    /// </summary>
    public class JsInteropNameGuardTests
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

        // 浏览器 / DOM 内置，不需要库提供定义
        private static readonly HashSet<string> BrowserBuiltins = new(StringComparer.Ordinal)
        {
            "alert", "eval", "remove", "console", "setTimeout", "clearTimeout",
            "import" // ES 动态 import()：C# 侧 InvokeAsync<IJSObjectReference>("import", url)
        };

        [Fact]
        public void EveryCustomJsCallHasADefinitionInLibraryJs()
        {
            var root = FindRepoRoot();
            var sourceFiles = Directory.GetFiles(Path.Combine(root, "src"), "*.cs", SearchOption.AllDirectories)
                .Where(p => !p.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar)
                         && !p.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar))
                .ToArray();

            var jsFiles = new[]
                {
                    "src/Components/wwwroot/js/dom.js",
                    "src/Components/wwwroot/js/elvideoplayergrow.js",
                    "src/Markdown/wwwroot/js/dom.js",
                    "src/X/wwwroot/js/x.js",
                }
                .Select(p => Path.Combine(root, p))
                .Where(File.Exists)
                .ToArray();

            var definitions = new HashSet<string>(StringComparer.Ordinal);
            foreach (var js in jsFiles)
            {
                var text = File.ReadAllText(js);
                foreach (Match m in Regex.Matches(text, @"(?:window\.|\bfunction\s+)([a-zA-Z_$][a-zA-Z0-9_$]*)\s*=?\s*(?:function|\()?"))
                {
                    definitions.Add(m.Groups[1].Value);
                }
                // window.foo = function / window.foo = (…)=> 之外的赋值形式
                foreach (Match m in Regex.Matches(text, @"window\.([a-zA-Z_$][a-zA-Z0-9_$]*)\s*="))
                {
                    definitions.Add(m.Groups[1].Value);
                }
            }

            if (definitions.Count == 0)
            {
                throw new InvalidOperationException("没扫到任何 JS 函数定义，正则或路径已失效");
            }

            var callPattern = new Regex(@"Invoke(?:Void)?Async\s*<[^>]*>\s*\(\s*""([a-zA-Z_$][a-zA-Z0-9_$]*)""");
            var unknown = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var cs in sourceFiles)
            {
                var text = File.ReadAllText(cs);
                foreach (Match m in callPattern.Matches(text))
                {
                    var name = m.Groups[1].Value;
                    if (BrowserBuiltins.Contains(name) || definitions.Contains(name))
                    {
                        continue;
                    }
                    unknown.Add(name + " (" + Path.GetFileName(cs) + ")");
                }
            }

            Assert.True(unknown.Count == 0,
                "以下 JS 调用在库 JS 里找不到定义：\n" + string.Join("\n", unknown));
        }
    }
}
