using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Xunit;

namespace ElementPlus.ComponentTests
{
    /// <summary>
    /// NuGet 包内容守卫：生产包（Release nupkg）必须把 wwwroot 下全部静态资源打进 staticwebassets。
    /// 少了 CSS/字体/JS/语言 JSON，消费方（如 weblis）装包后组件样式与 JS 全失效，
    /// 而项目引用（dev server）下一切正常，只有真正装包才暴露。
    /// 本测试沿用仓库已有的 8 个资源清单；新增资源时请同步更新 ExpectedAssets。
    /// 全新克隆若尚未构建 Release 包则跳过（本地/CI 先 dotnet build -c Release 即启用守卫）。
    /// </summary>
    public class NuGetPackageContentGuardTests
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

        private static readonly string[] ExpectedAssets =
        {
            "staticwebassets/css/index.css",
            "staticwebassets/css/fonts/element-icons.ttf",
            "staticwebassets/css/fonts/element-icons.woff",
            "staticwebassets/js/dom.js",
            "staticwebassets/js/elvideoplayergrow.js",
            "staticwebassets/js/ofd/ofd.umd.min.js",
            "staticwebassets/lang/en-US.json",
            "staticwebassets/lang/zh-CN.json",
        };

        [Fact]
        public void ReleasePackageContainsAllStaticAssetsAndMetadata()
        {
            var root = FindRepoRoot();
            var package = Path.Combine(root, "src", "Components", "bin", "Release", "Element-Plus.0.12.19.nupkg");
            if (!File.Exists(package))
            {
                return; // 尚未构建 Release 包：git 全新检出的正常状态
            }

            using var archive = ZipFile.OpenRead(package);
            var entries = archive.Entries.Select(e => e.FullName).ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var asset in ExpectedAssets)
            {
                Assert.True(entries.Contains(asset), "NuGet 包缺少静态资源：" + asset);
            }
            foreach (var metadata in new[] { "LICENSE", "LOGO.png", "PACKAGE_README.md", "lib/net10.0/ElementPlus.dll", "Element-Plus.nuspec" })
            {
                Assert.True(entries.Contains(metadata), "NuGet 包缺少元数据/程序集：" + metadata);
            }
        }
    }
}
