using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using ElementPlus;
using Xunit;

namespace ElementPlus.ComponentTests
{
    /// <summary>
    /// async void 回归护栏。
    ///
    /// async void 的异常无法被调用方捕获，会直接抛到 SynchronizationContext；
    /// 在 Blazor Server 下这意味着整个 circuit 中断，且这类崩溃在 bUnit 里
    /// 往往表现为"测试进程突然崩掉"，极难定位。库内允许保留的 async void 仅限
    /// 事件处理器签名不可改的场景，且必须同步 handler + `_ = XxxAsync()` 包装，
    /// 使异步部分返回可观察的 Task。
    ///
    /// 本守卫扫描历史出过问题的 4 个组件，禁止重新引入 async void。
    /// </summary>
    public class AsyncVoidGuardTests
    {
        public static TheoryData<Type> ComponentsWithTimerOrCollectionCallbacks => new()
        {
            typeof(ElCarousel),
            typeof(ElCountdown),
            typeof(ElRate),
            typeof(ElCheckboxGroup<>),
        };

        [Theory]
        [MemberData(nameof(ComponentsWithTimerOrCollectionCallbacks))]
        public void NoAsyncVoidMethods(Type componentType)
        {
            var offenders = componentType
                .GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .Where(m => m.ReturnType == typeof(void)
                         && m.GetCustomAttribute<AsyncStateMachineAttribute>() != null)
                .Select(m => m.Name)
                .ToArray();

            Assert.True(offenders.Length == 0,
                componentType.Name + " 存在 async void 方法：" + string.Join(", ", offenders));
        }
    }
}
