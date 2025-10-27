using LibraryManagement.Api.Domain.HttpClients;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagement.Api.Domain.Books
{
    public class GetAvailableBooksQuery
    {
        public string SearchType { get; }
        public string Query { get; }

        public GetAvailableBooksQuery(string searchType, string query)
        {
            SearchType = searchType;
            Query = query;
        }
    }

    public class GetAvailableBooksQueryHandler
    {
        private readonly IBookHttpClient _bookHttpClient;
        private readonly IMemberHttpClient _memberHttpClient;

        public GetAvailableBooksQueryHandler(
            IBookHttpClient bookHttpClient,
            IMemberHttpClient memberHttpClient)
        {
            _bookHttpClient = bookHttpClient;
            _memberHttpClient = memberHttpClient;
        }

        public async Task<GetAvailableBooksQueryResponse> Handle(GetAvailableBooksQuery getBooksQuery)
        {
            var books = await _bookHttpClient.GetBooks();
            var bookList = books.ToList();
            
            if (getBooksQuery.SearchType == "title")
                return new GetAvailableBooksQueryResponse(bookList.Where(book => book.Title.Contains(getBooksQuery.Query)));
            else if (getBooksQuery.SearchType == "author")
                return new GetAvailableBooksQueryResponse(bookList.Where(book => book.Author.Contains(getBooksQuery.Query)));
            else if (getBooksQuery.SearchType == "category")
                return new GetAvailableBooksQueryResponse(bookList.Where(book => book.Category.Contains(getBooksQuery.Query)));
            else if (getBooksQuery.SearchType == "available")
                return new GetAvailableBooksQueryResponse(bookList.Where(book => book.IsAvailable));
            else if (getBooksQuery.SearchType == "overdue")
                return new GetAvailableBooksQueryResponse(await GetOverdueBooks(bookList));
            else if (getBooksQuery.SearchType == "popular")
                return new GetAvailableBooksQueryResponse(await GetPopularBooks(bookList));
            else
                return new GetAvailableBooksQueryResponse(bookList);
        }

        private async Task<IEnumerable<Book>> GetOverdueBooks(IEnumerable<Book> books)
        {
            var members = await _memberHttpClient.GetMembers();
            
            var overdueBooks = from member in members
                              let overdueLoans = member.Loans.Where(loan => loan.IsOverdue)
                              from loan in overdueLoans
                              join book in books on loan.BookIsbn equals book.Isbn
                              select book;

            return overdueBooks.Distinct();
        }

        private async Task<IEnumerable<Book>> GetPopularBooks(IEnumerable<Book> books)
        {
            var members = await _memberHttpClient.GetMembers();
            
            var popularBooks = from member in members
                             let allLoans = member.Loans
                             from loan in allLoans
                             group loan by loan.BookIsbn into loansGroupedByIsbn
                             let bookAndLoanCount = new
                             {
                                 LoanCount = loansGroupedByIsbn.Count(),
                                 Book = books.SingleOrDefault(book => book.Isbn == loansGroupedByIsbn.Key)
                             }
                             orderby bookAndLoanCount.LoanCount descending
                             select bookAndLoanCount.Book;

            var orderedBooks = popularBooks.ToList();
            var booksThatWereNotLoaned = books.Except(orderedBooks);
            orderedBooks.AddRange(booksThatWereNotLoaned);
            return orderedBooks;
        }
    }

    public class GetAvailableBooksQueryResponse
    {
        public GetAvailableBooksQueryResponse(IEnumerable<Book> books)
        {
            Books = books;
        }

        public IEnumerable<Book> Books { get; }
    }
}
