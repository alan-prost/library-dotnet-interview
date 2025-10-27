using Flurl;
using Flurl.Http;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagement.Api.Domain.HttpClients
{
    public interface IBookHttpClient
    {
        Task<IEnumerable<Books.Book>> GetBooks();
    }

    public class BookHttpClient : IBookHttpClient
    {
        private readonly string _bookUrl = "https://dev-library-management.azurewebsites.net/api/resource/books";

        public async Task<IEnumerable<Books.Book>> GetBooks()
        {
            try
            {
                var books = await _bookUrl
                    .SetQueryParam("token", "lib-12345-67890-abcdef-ghijk")
                    .WithHeader("Accept", "application/json")
                    .GetJsonAsync<Books.Book[]>();

                return books;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}
