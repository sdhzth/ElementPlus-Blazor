using System;
using System.Globalization;
using System.Reflection;
using ElementPlus;
using Xunit;

namespace ElementPlus.ComponentTests
{
    /// <summary>
    /// 表单原始值是字符串时的区域性解析护栏。
    ///
    /// 前端 Element Plus 用 Number() 解析，只认点号小数点；.NET 侧若用
    /// CultureInfo.CurrentCulture 解析字符串，de-DE/fr-FR 下 "1.5" 会被当成
    /// 千分位写成 15 —— 同一份表单数据在不同机器上得出不同分数/滑块值。
    /// 库内其它数值转换（ElChartGrow、ElPivot*）早已统一 InvariantCulture，
    /// 这里补齐 ElRate / ElSlider 的遗漏。
    /// </summary>
    public class CultureInvariantNumericParsingTests
    {
        [Theory]
        [InlineData("de-DE")]
        [InlineData("fr-FR")]
        [InlineData("ru-RU")]
        public void ElRateParsesDotDecimalRegardlessOfCurrentCulture(string cultureName)
        {
            var method = typeof(ElRate).GetMethod("ConvertToDouble", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.NotNull(method);

            var previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo(cultureName);
                var result = (double?)method.Invoke(null, new object[] { "1.5" });
                Assert.Equal(1.5, result);
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }
    }
}
