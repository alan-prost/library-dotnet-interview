using LibraryManagement.Api.Domain.Members;
using System.Collections.Generic;

namespace LibraryManagement.Tests.DataHelpers
{
    public static class MemberData
    {
        public static readonly List<Member> MembersWithOverdueBooks = new List<Member>
        {
            new Member("MEMBER-001", "John Smith", "john@email.com", "Premium", new List<BookLoan>
            {
                new BookLoan("978-0132350884", "2024-01-01", "2024-01-15", true)
            }),
            new Member("MEMBER-002", "Jane Doe", "jane@email.com", "Standard", new List<BookLoan>
            {
                new BookLoan("978-1234567890", "2024-01-20", "2024-02-20", false)
            })
        };

        public static readonly List<Member> MembersWithLoanHistory = new List<Member>
        {
            new Member("MEMBER-001", "John Smith", "john@email.com", "Premium", new List<BookLoan>
            {
                new BookLoan("978-0132350884", "2024-01-01", "2024-01-15", false),
                new BookLoan("978-0132350884", "2023-12-01", "2023-12-15", false),
                new BookLoan("978-0987654321", "2024-01-10", "2024-02-10", false)
            }),
            new Member("MEMBER-002", "Jane Doe", "jane@email.com", "Standard", new List<BookLoan>
            {
                new BookLoan("978-0987654321", "2023-11-01", "2023-11-15", false),
                new BookLoan("978-1234567890", "2024-01-20", "2024-02-20", false)
            }),
            new Member("MEMBER-003", "Bob Wilson", "bob@email.com", "Premium", new List<BookLoan>
            {
                new BookLoan("978-0132350884", "2023-10-01", "2023-10-15", false)
            })
        };
    }
}
