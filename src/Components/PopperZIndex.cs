using System.Threading;

namespace ElementPlus
{
    /// <summary>
    /// 浮层 z-index 全局分配器（对齐 Element Plus 的 <c>useZIndex</c>）。
    /// <para>
    /// 本库没有 EP 那套 teleport 到 body 的传送门——Tooltip / Popconfirm / Popover 的浮层内联渲染在各自
    /// 触发 span 内。当它们嵌套使用时（典型：Tooltip 包住「标签+输入框+按钮」，按钮点击弹 Popconfirm），
    /// 两者 z-index 若同为 <c>var(--el-index-popper, 2000)</c>，就完全靠 DOM 顺序定胜负：tooltip 浮层排在
    /// confirm 之后 → 提示文字盖住「确定/取消」。
    /// </para>
    /// <para>
    /// 这里在浮层<b>打开那一刻</b>取一个单调递增的偏移，渲染成
    /// <c>z-index:calc(var(--el-index-popper, 2000) + N)</c>：既保留宿主覆盖 CSS 变量的能力，
    /// 又保证后打开的浮层恒在上面。EP 同样是全局单调不回退，行为一致。
    /// </para>
    /// </summary>
    public static class PopperZIndex
    {
        private static int counter;

        /// <summary>
        /// 取下一个浮层层级偏移（从 1 开始单调递增，线程安全）。
        /// </summary>
        public static int Next() => Interlocked.Increment(ref counter);

        /// <summary>
        /// 生成内联 z-index 声明。基点读 CSS 变量，未定义时回退 2000（EP 口径）。
        /// </summary>
        public static string Style(int offset) => $"z-index:calc(var(--el-index-popper, 2000) + {offset})";
    }
}
