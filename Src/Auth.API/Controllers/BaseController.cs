using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Auth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // 👈 all derived controllers require authentication
    public abstract class BaseController : ControllerBase
    {
        protected int UserId
        {
            get
            {
                if (User.Identity.IsAuthenticated)
                {
                    var userIdClaim = User?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                    return userIdClaim != null ? int.Parse(userIdClaim.Value) : 0;
                }
                else
                {
                    return 0;
                }
            }
        }
        protected bool IsSuperAdmin
        {
            get
            {
                if (User.Identity.IsAuthenticated)
                {
                    var roleClaim = User?.Claims
                    .FirstOrDefault(c => c.Type == ClaimTypes.Role &&
                                         c.Value.Equals("Super Admin", StringComparison.OrdinalIgnoreCase));

                    return roleClaim != null;
                }
                else
                {
                    return false;
                }
            }
        }
        protected int CompanyId
        {
            get
            {
                if (User.Identity.IsAuthenticated)
                {
                    var companyClaim = User?.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Name);
                    return companyClaim != null ? int.Parse(companyClaim.Value) : 0;
                }
                else
                {
                    return 0;
                }
            }
        }
    }
}
