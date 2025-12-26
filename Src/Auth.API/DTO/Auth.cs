using FluentValidation;

namespace Auth.API.DTO
{
    public class LoginRequest
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
    public class ResetPasswordRequest
    {
        public int UserId { get; set; }   // or email, depending on your workflow
        public string OldPassword { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }
    public class ConfirmResetPasswordRequest
    {
        public string ResetKey { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }
    public class ForgotPasswordRequest
    {
        public string Email { get; set; } = null!;
    }

    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.")
                .MaximumLength(150).WithMessage("Email cannot exceed 150 characters.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.")
                .MaximumLength(100).WithMessage("Password cannot exceed 100 characters.");
        }
    }
    public class AuthResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public bool IsForcePasswordReset { get; set; }
        public DateTime ExpireAt { get; set; }
    }

    public class RefreshRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
    }
}
