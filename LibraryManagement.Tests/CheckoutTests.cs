using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace LibraryManagement.Tests
{
    public class CheckoutTests
    {
        [Fact]
        public async Task CheckoutEndpointIsConfiguredAndReturnsCorrectResponse()
        {
            // Arrange
            var httpClient = new WebApplicationFactory<LibraryManagement.Api.Startup>().Server.CreateClient();

            var requestContent = """
                {
                  "memberId": "MEMBER-001",
                  "bookIsbn": "978-0132350884",
                  "checkoutDate": "2024-01-15",
                  "dueDate": "2024-02-15"
                }
                """;

            // Act
            var httpResponseMessage = await httpClient.PostAsync("/checkout", new StringContent(requestContent));

            // Assert
            httpResponseMessage.StatusCode.Should().Be(HttpStatusCode.OK);
            var readAsStringAsync = await httpResponseMessage.Content.ReadAsStringAsync();
            readAsStringAsync.Should().Be("{\"success\": true, \"dueDate\": \"2024-02-15\"}");
        }
    }
}
