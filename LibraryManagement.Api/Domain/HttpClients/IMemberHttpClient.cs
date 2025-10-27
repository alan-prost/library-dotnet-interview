using Flurl;
using Flurl.Http;
using LibraryManagement.Api.Domain.Members;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagement.Api.Domain.HttpClients
{
    public interface IMemberHttpClient
    {
        Task<IEnumerable<Member>> GetMembers();
    }

    public class MemberHttpClient : IMemberHttpClient
    {
        private readonly string _memberUrl = "https://dev-library-management.azurewebsites.net/api/resource/members";

        public async Task<IEnumerable<Member>> GetMembers()
        {
            try
            {
                var members = await _memberUrl
                    .SetQueryParam("token", "lib-12345-67890-abcdef-ghijk")
                    .WithHeader("Accept", "application/json")
                    .GetJsonAsync<List<Member>>();

                return members;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
    }
}
