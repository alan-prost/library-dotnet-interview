using System.Collections.Generic;

namespace LibraryManagement.Api.Domain.Members
{
    public class Member : ValueObject
    {
        public Member(string memberId, string name, string email, string membershipType, List<BookLoan> loans)
        {
            MemberId = memberId;
            Name = name;
            Email = email;
            MembershipType = membershipType;
            Loans = loans;
        }

        public string MemberId { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string MembershipType { get; private set; }
        public List<BookLoan> Loans { get; private set; }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return MemberId;
            yield return Name;
            yield return Email;
            yield return MembershipType;
            yield return Loans;
        }
    }

    public class BookLoan
    {
        public BookLoan(string bookIsbn, string loanDate, string dueDate, bool isOverdue)
        {
            BookIsbn = bookIsbn;
            LoanDate = loanDate;
            DueDate = dueDate;
            IsOverdue = isOverdue;
        }

        public string BookIsbn { get; }
        public string LoanDate { get; }
        public string DueDate { get; }
        public bool IsOverdue { get; }
    }
}
