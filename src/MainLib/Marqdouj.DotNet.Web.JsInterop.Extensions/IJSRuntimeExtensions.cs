using Microsoft.JSInterop;

namespace Marqdouj.DotNet.Web.JsInterop.Extensions
{
    /// <summary>
    /// Provides extension methods for working with the <see cref="IJSRuntime"/>, translating JavaScript
    /// exceptions to <see cref="JS2CSharpException"/>.
    /// </summary>
    public static class IJSRuntimeExtensions
    {
        /// <summary>
        /// Wraps calls to IJSRuntime.InvokeAsync with a try/catch.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsRuntime"></param>
        /// <param name="identifier"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        /// <exception cref="JS2CSharpException"></exception>
        public static async ValueTask<T> InvokeAsyncTC<T>(this IJSRuntime jsRuntime, string identifier, params object?[]? args)
        {
            try
            {
                return await jsRuntime.InvokeAsync<T>(identifier, args);
            }
            catch (JSException ex)
            {
                throw new JS2CSharpException(ex);
            }
        }

        /// <summary>
        /// Wraps calls to IJSRuntime.InvokeVoidAsync with a try/catch.
        /// </summary>
        /// <param name="jsRuntime"></param>
        /// <param name="identifier"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        /// <exception cref="JS2CSharpException"></exception>
        public static async ValueTask InvokeVoidAsyncTC(this IJSRuntime jsRuntime, string identifier, params object?[]? args)
        {
            try
            {
                await jsRuntime.InvokeVoidAsync(identifier, args);
            }
            catch (JSException ex)
            {
                throw new JS2CSharpException(ex);
            }
        }
    }
}
