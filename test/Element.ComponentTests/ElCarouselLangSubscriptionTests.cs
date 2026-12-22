using Bunit;
using ElementPlus;
using ElementPlus.Lang;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace ElementPlus.ComponentTests
{
    /// <summary>
    /// ElCarousel 的语言订阅护栏：箭头 aria-label 取的是应用级词条，切语言后必须跟着换。
    /// 历史上 Carousel 在基类 ElementComponentBase 的订阅之外又自己订阅了一次，
    /// 每次切语言触发两次 StateHasChanged；基类订阅已覆盖同一件事，派生类订阅纯属冗余。
    /// 删掉冗余订阅后本测试仍须通过，用来证明基类订阅足够。
    /// </summary>
    public class ElCarouselLangSubscriptionTests : BunitContext
    {
        private const string ZhJson = @"{ ""el"": { ""carousel"": { ""leftArrow"": ""上一张ZH"", ""rightArrow"": ""下一张ZH"" } } }";
        private const string EnJson = @"{ ""el"": { ""carousel"": { ""leftArrow"": ""PreviousZH"", ""rightArrow"": ""NextZH"" } } }";

        public ElCarouselLangSubscriptionTests()
        {
            Services.AddElementPlusServices();
        }

        private static RenderFragment Items(int count)
        {
            return builder =>
            {
                for (var i = 0; i < count; i++)
                {
                    var seq = i * 3;
                    builder.OpenComponent<ElCarouselItem>(seq);
                    builder.AddAttribute(seq + 1, "ChildContent", (RenderFragment)(inner => inner.AddContent(0, "slide" + i)));
                    builder.CloseComponent();
                }
            };
        }

        [Fact]
        public async Task ArrowAriaLabelsFollowLanguageSwitch()
        {
            var lang = TestLang.Loaded(new Dictionary<string, string>
            {
                { "zh-CN", ZhJson },
                { "en-US", EnJson },
            }, "zh-CN");
            Services.AddSingleton<ILang>(lang);

            var cut = Render<ElCarousel>(p => p
                .Add(x => x.Autoplay, false)
                .Add(x => x.ChildContent, Items(3)));

            Assert.Equal("上一张ZH", cut.Find(".el-carousel__arrow--left").GetAttribute("aria-label"));
            Assert.Equal("下一张ZH", cut.Find(".el-carousel__arrow--right").GetAttribute("aria-label"));

            // 切语言要在渲染器调度队列里做，否则事件排的渲染批处理可能被等不到。
            await cut.InvokeAsync(() => lang.SetLangAsync("en-US"));
            cut.Render();

            Assert.Equal("PreviousZH", cut.Find(".el-carousel__arrow--left").GetAttribute("aria-label"));
            Assert.Equal("NextZH", cut.Find(".el-carousel__arrow--right").GetAttribute("aria-label"));
        }
    }
}
