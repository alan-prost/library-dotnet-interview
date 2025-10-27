using FluentAssertions;
using LibraryManagement.Api.Domain.Books;
using LibraryManagement.Tests.DataHelpers;
using LibraryManagement.Tests.Stubs;
using System.Threading.Tasks;
using Xunit;

namespace LibraryManagement.Tests
{
    public class GetAvailableBooksQueryHandlerTests
    {
        [Fact]
        public async Task ShouldReturnEmptyListOfBooks()
        {
            // Arrange
            var getBooksQuery = new GetAvailableBooksQuery("title", "nonexistent");
            var getBooksQueryHandler = new GetAvailableBooksQueryHandler(
                StubBookHttpClient.WithEmptyBooks(),
                StubMemberHttpClient.WithNoMembers());

            // Act
            var getBooksQueryResponse = await getBooksQueryHandler.Handle(getBooksQuery);

            // Assert
            getBooksQueryResponse.Books.Should().BeEmpty();
        }

        [Fact]
        public async Task ShouldReturnBooksFilteredByTitle()
        {
            // Arrange
            var getBooksQuery = new GetAvailableBooksQuery("title", "Programming");
            var getBooksQueryHandler = new GetAvailableBooksQueryHandler(
                StubBookHttpClient.WithBooks(ListOfBooks.UnsortedBooks),
                StubMemberHttpClient.WithNoMembers());

            // Act
            var getBooksQueryResponse = await getBooksQueryHandler.Handle(getBooksQuery);

            // Assert
            getBooksQueryResponse.Books.Should().HaveCount(2);
            getBooksQueryResponse.Books.Should().OnlyContain(book => book.Title.Contains("Programming"));
        }

        [Fact]
        public async Task ShouldReturnBooksFilteredByAuthor()
        {
            // Arrange
            var getBooksQuery = new GetAvailableBooksQuery("author", "Martin");
            var getBooksQueryHandler = new GetAvailableBooksQueryHandler(
                StubBookHttpClient.WithBooks(ListOfBooks.UnsortedBooks),
                StubMemberHttpClient.WithNoMembers());

            // Act
            var getBooksQueryResponse = await getBooksQueryHandler.Handle(getBooksQuery);

            // Assert
            getBooksQueryResponse.Books.Should().HaveCount(1);
            getBooksQueryResponse.Books.Should().OnlyContain(book => book.Author.Contains("Martin"));
        }

        [Fact]
        public async Task ShouldReturnAvailableBooks()
        {
            // Arrange
            var getBooksQuery = new GetAvailableBooksQuery("available", "");
            var getBooksQueryHandler = new GetAvailableBooksQueryHandler(
                StubBookHttpClient.WithBooks(ListOfBooks.UnsortedBooks),
                StubMemberHttpClient.WithNoMembers());

            // Act
            var getBooksQueryResponse = await getBooksQueryHandler.Handle(getBooksQuery);

            // Assert
            getBooksQueryResponse.Books.Should().OnlyContain(book => book.IsAvailable);
        }

        [Fact]
        public async Task ShouldReturnOverdueBooks()
        {
            // Arrange
            var getBooksQuery = new GetAvailableBooksQuery("overdue", "");
            var getBooksQueryHandler = new GetAvailableBooksQueryHandler(
                StubBookHttpClient.WithBooks(ListOfBooks.UnsortedBooks),
                StubMemberHttpClient.WithMembers(MemberData.MembersWithOverdueBooks));

            // Act
            var getBooksQueryResponse = await getBooksQueryHandler.Handle(getBooksQuery);

            // Assert
            getBooksQueryResponse.Books.Should().HaveCount(1);
            getBooksQueryResponse.Books.Should().OnlyContain(book => book.Isbn == "978-0132350884");
        }

        [Fact]
        public async Task ShouldReturnPopularBooks()
        {
            // Arrange
            var getBooksQuery = new GetAvailableBooksQuery("popular", "");
            var getBooksQueryHandler = new GetAvailableBooksQueryHandler(
                StubBookHttpClient.WithBooks(ListOfBooks.UnsortedBooks),
                StubMemberHttpClient.WithMembers(MemberData.MembersWithLoanHistory));

            // Act
            var getBooksQueryResponse = await getBooksQueryHandler.Handle(getBooksQuery);

            // Assert
            getBooksQueryResponse.Books.Should().Equal(ListOfBooks.SortedByPopularity);
        }
    }
}
