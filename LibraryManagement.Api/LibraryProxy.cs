using Flurl;
using Flurl.Http;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Api
{
    public class LibraryProxy
    {
        public static async Task CheckoutBook(HttpContext context)
        {
            var proxyUrl = "https://dev-library-management.azurewebsites.net/api/resource/checkout";
            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8);
            var postRequestContent = await reader.ReadToEndAsync();

            var response = await proxyUrl
                .SetQueryParam("token", "lib-12345-67890-abcdef-ghijk")
                .WithHeader("Accept", "*/*")
                .WithHeader("Content-Type", "application/json-patch+json")
                .PostAsync(new StringContent(postRequestContent));

            var responseContentString = await response.Content.ReadAsStringAsync();

            await context.Response.WriteAsync(responseContentString);
        }
    }
}
