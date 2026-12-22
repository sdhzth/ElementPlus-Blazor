using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace ElementPlus.ComponentTests
{
    /// <summary>
    /// 部署配置守卫：Dockerfile / docker-compose 里写死的项目路径必须真实存在。
    /// 历史坑：Dockerfile 指向 template/Samples/Renders/ServerRender/Element.ServerRender.csproj
    /// （单数 template + 仓库里根本不存在该示例），docker build 第一步就失败；
    /// 这类错误单测和构建都扫不到，只有真正跑 docker 才暴露。
    /// </summary>
    public class DeploymentConfigGuardTests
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
            throw new InvalidOperationException("找不到仓库根（要含 src/Components/Element.csproj）。");
        }

        [Fact]
        public void DockerfileProjectPathsExist()
        {
            var root = FindRepoRoot();
            var dockerfile = File.ReadAllText(Path.Combine(root, "Dockerfile"));

            var matches = Regex.Matches(dockerfile, @"(?:dotnet\s+(?:restore|build|publish)\s+""?)([^\s""]+\.csproj)");
            Assert.True(matches.Count > 0, "Dockerfile 里找不到任何 dotnet restore/build/publish 的 csproj 路径");

            foreach (Match match in matches)
            {
                var relative = match.Groups[1].Value.Replace('\\', Path.DirectorySeparatorChar);
                var full = Path.Combine(root, relative);
                Assert.True(File.Exists(full), "Dockerfile 引用的项目不存在：" + relative);
            }
        }

        [Fact]
        public void ComposeFileDeclaresModernVersion()
        {
            var root = FindRepoRoot();
            var compose = File.ReadAllText(Path.Combine(root, "docker-compose.yml"));
            Assert.Contains("version:", compose);
        }
    }
}
