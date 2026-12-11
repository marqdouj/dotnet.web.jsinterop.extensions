using Microsoft.JSInterop;
using Marqdouj.DotNet.Web.JsInterop.Extensions;

namespace Sandbox
{
    internal static class ExampleJSRuntime
    {

        extension(IJSRuntime jsRuntime)
        {
            public async ValueTask<string> Prompt(string message)
            {
                return await jsRuntime.InvokeAsyncTC<string>("prompt", message);
            }

            public async ValueTask ThrowError()
            {
                await jsRuntime.InvokeVoidAsyncTC("throwError");
            }

            public async ValueTask<string> GetBrowserInfo()
            {
                return await jsRuntime.InvokeAsyncTC<string>("getBrowserInfo");
            }
        }
    }
}
