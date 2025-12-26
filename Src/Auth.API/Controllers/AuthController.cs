using Auth.API.DTO;
using Auth.API.Service;
using Auth.API.Utilities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Auth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, [FromServices] IValidator<LoginRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(ApiResponse<string>.Fail(
                    string.Join("; ", validationResult.Errors.Select(f => $"{f.PropertyName}: {f.ErrorMessage}"))));
            }
            var result = await _authService.LoginAsync(request);
            return Ok(ApiResponse<AuthResponse>.Success(result, "Login Successful!"));
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest refreshToken)
        {
            var result = await _authService.RefreshTokenAsync(refreshToken);
            return Ok(ApiResponse<AuthResponse>.Success(result, "Token refreshed successfully!"));
        }
    }
}
