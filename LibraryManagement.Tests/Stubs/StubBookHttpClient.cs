using LibraryManagement.Api.Domain.HttpClients;
using LibraryManagement.Api.Domain.Books;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagement.Tests.Stubs
{
    public class StubBookHttpClient : IBookHttpClient
    {
        private List<Book> BooksToReturn { get; set; }

        public static StubBookHttpClient WithBooks(List<Book> booksToReturn)
        {
            return new StubBookHttpClient
            {
                BooksToReturn = booksToReturn
            };
        }

        public static StubBookHttpClient WithEmptyBooks()
        {
            return new StubBookHttpClient
            {
                BooksToReturn = new List<Book>()
            };
        }

        public Task<IEnumerable<Book>> GetBooks()
        {
            return Task.FromResult(BooksToReturn.AsEnumerable());
        }
    }
}
