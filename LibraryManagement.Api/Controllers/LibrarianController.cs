using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace LibraryManagement.Api.Controllers
{
    [Route("librarian")]
    public class LibrarianController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetLibrarian()
        {
            return Ok(new LibrarianResponseModel
            {
                Name = "Sarah Johnson",
                EmployeeId = "EMP-2024-001",
                AccessLevel = "Senior Librarian",
                Token = "lib-12345-67890-abcdef-ghijk"
            });
        }
    }

    public class LibrarianResponseModel
    {
        [JsonProperty] public string Name { get; set; }
        [JsonProperty] public string EmployeeId { get; set; }
        [JsonProperty] public string AccessLevel { get; set; }
        [JsonProperty] public string Token { get; set; }
    }
}
