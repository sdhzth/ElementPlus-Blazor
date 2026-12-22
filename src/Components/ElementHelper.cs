using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace ElementPlus
{
    public class ElementHelper
    {
        private readonly ElementReference elementReference;
        private readonly IJSRuntime jSRuntime;
        public Style Style { get; }

        public ElementHelper(ElementReference elementReference, IJSRuntime jSRuntime)
        {
            this.elementReference = elementReference;
            this.jSRuntime = jSRuntime;
            this.Style = new Style(elementReference, jSRuntime);
        }

        public async Task<string[]> UploadFileAsync(string fileName, string url)
        {
            return await jSRuntime.InvokeAsync<string[]>("uploadFile", elementReference, fileName, url);
        }

        public async Task<string[]> UploadFileAsync(string fileName, string url, string method, string fileFieldName, bool withCredentials, IDictionary<string, string> headers, IDictionary<string, string> data)
        {
            return await jSRuntime.InvokeAsync<string[]>("uploadFile", elementReference, fileName, url, new
            {
                method,
                fileFieldName,
                withCredentials,
                headers,
                data
            });
        }

        public async Task<string[][]> ScanFilesAsync()
        {
            var files = await jSRuntime.InvokeAsync<dynamic>("scanFiles", elementReference);
            return JsonSerializer.Deserialize<string[][]>(files.ToString());
        }

        public async Task ClickAsync()
        {
            await jSRuntime.InvokeVoidAsync("click", elementReference);
        }

        public async Task TriggerAsync(string eventName)
        {
            await jSRuntime.InvokeVoidAsync("trigger", elementReference, eventName);
        }

        public async Task<int> GetClientWidthAsync()
        {
            return await jSRuntime.InvokeAsync<int>("getClientWidth", elementReference);
        }
        public async Task<int> GetClientHeightAsync()
        {
            return await jSRuntime.InvokeAsync<int>("getClientHeight", elementReference);
        }

        public async Task SubmitAsync(string url)
        {
            await jSRuntime.InvokeVoidAsync("submitForm", elementReference, url);
        }

        internal void RegisterAnimationEndAsync()
        {
            
        }

        public async Task<int> GetOffsetLeftAsync()
        {
            return await jSRuntime.InvokeAsync<int>("getOffsetLeft", elementReference);
        }

        public ValueTask ClearAsync()
        {
            return jSRuntime.InvokeVoidAsync("clear", elementReference);
        }

        public async Task<int> GetOffsetTopAsync()
        {
            return await jSRuntime.InvokeAsync<int>("getOffsetTop", elementReference);
        }

        public ValueTask FocusAsync()
        {
            return jSRuntime.InvokeVoidAsync("execFocus", elementReference);
        }

        public ValueTask BlurAsync()
        {
            return jSRuntime.InvokeVoidAsync("execBlur", elementReference);
        }

        public ValueTask SelectAsync()
        {
            return jSRuntime.InvokeVoidAsync("execSelect", elementReference);
        }

        public async Task ChildMoveToBodyAsync()
        {
            // JS 侧函数早已改名为 elementTeleportToBody（见 dom.js 与 ElImage 的调用）；
            // 旧名 childMoveToBody 从未定义，浏览器会抛 JSException。
            await jSRuntime.InvokeAsync<object>("elementTeleportToBody", elementReference);
        }

        public async Task<ElementReference> GetChildAsync(int index)
        {
            return await jSRuntime.InvokeAsync<ElementReference>("getChild", elementReference, index);
        }

        public async Task<BoundingClientRect> GetBoundingClientRectAsync()
        {
            return await jSRuntime.InvokeAsync<BoundingClientRect>("getBoundingClientRect", elementReference);
        }

        public async Task<float> GetTopRelativeBodyAsync()
        {
            return await jSRuntime.InvokeAsync<float>("getTopRelativeBody", elementReference);
        }

        public async Task<float> GetLeftRelativeBodyAsync()
        {
            return await jSRuntime.InvokeAsync<float>("getLeftRelativeBody", elementReference);
        }

        public async Task<bool> IsScrollAtEndAsync()
        {
            return await jSRuntime.InvokeAsync<bool>("isScrollAtEnd", elementReference);
        }

        public async Task<int> GetScrollLeftAsync()
        {
            return await jSRuntime.InvokeAsync<int>("getScrollLeft", elementReference);
        }

        public async Task SetScrollLeftAsync(int value)
        {
            await jSRuntime.InvokeVoidAsync("setScrollLeft", elementReference, value);
        }

        public async Task SetDisabledAsync(bool isDisabled)
        {
            await jSRuntime.InvokeVoidAsync("setDisabled", elementReference, isDisabled);
        }

        public async Task RemoveAsync()
        {
            await jSRuntime.InvokeAsync<int>("removeSelf", elementReference);
        }

        public async Task AppendAsync(ElementReference element)
        {
            await jSRuntime.InvokeAsync<object>("elementAppendChild", elementReference, element);
        }

        /// <summary>
        /// 按 EP 口径给本元素补/撤 Loading 遮罩所需的定位上下文
        /// （<c>el-loading-parent--relative</c>）。EP 只在 computed position 不是
        /// absolute/fixed/sticky 时才加，见 <c>loading/src/service.mjs#addClassList</c>。
        /// </summary>
        public async Task LoadingParentRelativeAsync(bool on)
        {
            await jSRuntime.InvokeVoidAsync("elementLoadingParentRelative", elementReference, on);
        }
    }
}
