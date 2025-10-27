using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json;
using LibraryManagement.Api.Controllers;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace LibraryManagement.Tests
{
    public class LibrarianControllerTests
    {
        [Fact]
        public void GetLibrarianReturnsCorrectDetails_ForSarah()
        {
            // Act
            var result = new LibrarianController().GetLibrarian();

            // Assert
            var objectResult = Assert.IsType<OkObjectResult>(result);
            objectResult.StatusCode.Should().Be(StatusCodes.Status200OK);
            var librarianResponseModel = Assert.IsType<LibrarianResponseModel>(objectResult.Value);
            librarianResponseModel.Name.Should().Be("Sarah Johnson");
            librarianResponseModel.EmployeeId.Should().Be("EMP-2024-001");
            librarianResponseModel.AccessLevel.Should().Be("Senior Librarian");
            librarianResponseModel.Token.Should().Be("lib-12345-67890-abcdef-ghijk");
        }

        [Fact]
        public async Task LibrarianEndpointIsConfiguredAndReturnsCorrectJsonResponse()
        {
            // Arrange
            var httpClient = new WebApplicationFactory<LibraryManagement.Api.Startup>().Server.CreateClient();

            // Act
            var httpResponseMessage = await httpClient.GetAsync("/librarian");

            // Assert
            httpResponseMessage.StatusCode.Should().Be(HttpStatusCode.OK);
            var readAsStringAsync = await httpResponseMessage.Content.ReadAsStringAsync();
            var librarianResponseModel = JsonConvert.DeserializeObject<LibrarianResponseModel>(readAsStringAsync);
            librarianResponseModel.Name.Should().Be("Sarah Johnson");
            librarianResponseModel.EmployeeId.Should().Be("EMP-2024-001");
            librarianResponseModel.AccessLevel.Should().Be("Senior Librarian");
            librarianResponseModel.Token.Should().Be("lib-12345-67890-abcdef-ghijk");
        }
    }
}
