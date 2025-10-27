using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Api.Domain.HttpClients;
using LibraryManagement.Api.Domain.Books;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagement.Api.Controllers
{
    [Route("/books")]
    public class BookController : ControllerBase
    {
        [HttpGet("/search")]
        public async Task<ActionResult<IEnumerable<Book>>> SearchBooks([FromQuery] string searchType, [FromQuery] string query)
        {
            var searchBooksQueryHandler =
                new GetAvailableBooksQueryHandler(new BookHttpClient(), new MemberHttpClient());

            var getBooksQuery = new GetAvailableBooksQuery(searchType, query);
            var queryResponse = await searchBooksQueryHandler.Handle(getBooksQuery);
            return Ok(queryResponse.Books);
        }

        [HttpGet("/overdue")]
        public async Task<ActionResult<IEnumerable<Book>>> GetOverdueBooks()
        {
            var overdueBooksHandler =
                new GetAvailableBooksQueryHandler(new BookHttpClient(), new MemberHttpClient());

            var overdueQuery = new GetAvailableBooksQuery("overdue", "");
            var queryResponse = await overdueBooksHandler.Handle(overdueQuery);
            return Ok(queryResponse.Books);
        }
    }
}
