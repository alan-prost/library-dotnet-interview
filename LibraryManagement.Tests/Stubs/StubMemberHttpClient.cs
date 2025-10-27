using LibraryManagement.Api.Domain.HttpClients;
using LibraryManagement.Api.Domain.Members;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagement.Tests.Stubs
{
    public class StubMemberHttpClient : IMemberHttpClient
    {
        private List<Member> MembersToReturn { get; set; }

        public static StubMemberHttpClient WithMembers(List<Member> membersToReturn)
        {
            return new StubMemberHttpClient
            {
                MembersToReturn = membersToReturn
            };
        }

        public static StubMemberHttpClient WithNoMembers()
        {
            return new StubMemberHttpClient
            {
                MembersToReturn = new List<Member>()
            };
        }

        public Task<IEnumerable<Member>> GetMembers()
        {
            return Task.FromResult(MembersToReturn.AsEnumerable());
        }
    }
}
