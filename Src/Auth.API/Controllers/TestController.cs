using Auth.API.DTO;
using Auth.API.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Auth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            TestDTO test = new TestDTO();
            test.UserId = UserId;
            test.CompanyId = CompanyId;
            test.IsSuperAdmin = IsSuperAdmin;
            return Ok(ApiResponse<TestDTO>.Success(test, ""));
        }
    }
}
