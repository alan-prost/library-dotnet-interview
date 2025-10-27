using LibraryManagement.Api.Domain.Books;
using System.Collections.Generic;

namespace LibraryManagement.Tests.DataHelpers
{
    public static class ListOfBooks
    {
        public static readonly List<Book> UnsortedBooks = new List<Book>
        {
            new Book("Clean Code", "Robert Martin", "978-0132350884", "Programming", true, 2008, 0.0),
            new Book("Programming Fundamentals", "John Doe", "978-1234567890", "Programming", false, 2020, 5.0),
            new Book("The Great Gatsby", "F. Scott Fitzgerald", "978-0743273565", "Fiction", true, 1925, 0.0),
            new Book("Database Design", "Jane Smith", "978-0987654321", "Computer Science", true, 2019, 0.0),
            new Book("Advanced Algorithms", "Alice Johnson", "978-1122334455", "Computer Science", false, 2021, 10.0),
        };

        public static readonly List<Book> SortedByPopularity = new List<Book>
        {
            new Book("Clean Code", "Robert Martin", "978-0132350884", "Programming", true, 2008, 0.0),
            new Book("Database Design", "Jane Smith", "978-0987654321", "Computer Science", true, 2019, 0.0),
            new Book("Programming Fundamentals", "John Doe", "978-1234567890", "Programming", false, 2020, 5.0),
            new Book("Advanced Algorithms", "Alice Johnson", "978-1122334455", "Computer Science", false, 2021, 10.0),
            new Book("The Great Gatsby", "F. Scott Fitzgerald", "978-0743273565", "Fiction", true, 1925, 0.0),
        };
    }
}
