using Auth.API.DTO;
using Auth.API.Repository;
using Auth.API.Utilities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Auth.API.Service
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _config;
        private readonly IUserRoleRepository _roleRepository;

        public AuthService(IUserRepository userRepository, IUserRoleRepository userRoleRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _config = config;
            _roleRepository = userRoleRepository;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
                throw new AuthException("User not found", 404);

            if (user.Suspend == true)
                throw new AuthException("User account is suspended", 403);

            if (!PasswordHelper.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt))
                throw new AuthException("InvalID credentials", 401);

            if (user.ForcePasswordReset == true)
            {
                user.ResetKey = Guid.NewGuid();
                user.ResetKeyExpiry = DateTime.UtcNow.AddHours(1);
                await _userRepository.UpdateAsync(user);

                throw new AuthException("Password reset required", 403);
            }
            var rolesResponse = await _roleRepository.GetUserRolesByUserId(user.ID);
            List<string> listRoles = new List<string>();
            if (rolesResponse?.Roles != null && rolesResponse.Roles.Any())
            {
                listRoles = rolesResponse.Roles.Select(x => x.Name).ToList();
            }
            var (accessToken, expiresAt) = GenerateJwtToken(user, listRoles);
            var refreshToken = GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userRepository.UpdateAsync(user);

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpireAt = expiresAt,
                IsForcePasswordReset = user.ForcePasswordReset == null ? false : user.ForcePasswordReset.Value

            };
        }
        public async Task<AuthResponse> RefreshTokenAsync(RefreshRequest request)
        {
            var handler = new JwtSecurityTokenHandler();
            JwtSecurityToken? jwtToken;

            try
            {
                jwtToken = handler.ReadJwtToken(request.AccessToken);
            }
            catch
            {
                throw new AuthException("InvalID access token format", 400);
            }

            var userID = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;
            if (string.IsNullOrEmpty(userID))
                throw new AuthException("InvalID token claims", 400);

            var user = await _userRepository.GetByIdAsync(int.Parse(userID), request.RefreshToken, false);
            if (user == null)
                throw new AuthException("User not found", 404);

            if (user.RefreshToken != request.RefreshToken)
                throw new AuthException("InvalID refresh token", 401);

            if (user.RefreshTokenExpiryTime < DateTime.UtcNow)
                throw new AuthException("Refresh token expired", 401);

            // Generate new tokens
            var rolesResponse = await _roleRepository.GetUserRolesByUserId(user.ID);
            List<string> listRoles = new List<string>();
            if (rolesResponse?.Roles != null && rolesResponse.Roles.Any())
            {
                listRoles = rolesResponse.Roles.Select(x => x.Name).ToList();
            }
            var (accessToken, expiresAt) = GenerateJwtToken(user, listRoles);
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userRepository.UpdateAsync(user);

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken,
                ExpireAt = expiresAt,
                IsForcePasswordReset = user.ForcePasswordReset == null ? false : user.ForcePasswordReset.Value

            };
        }
        public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
                throw new AuthException("User not found", 401);

            // valIDate old password
            if (!PasswordHelper.VerifyPassword(request.OldPassword, user.PasswordHash, user.PasswordSalt))
                throw new AuthException("InvalID credentials", 401);

            // hash new password
            var (hash, salt) = PasswordHelper.HashPassword(request.NewPassword);
            user.PasswordHash = hash;
            user.PasswordSalt = salt;
            user.ForcePasswordReset = false; // clear reset flag
            user.UpdatedDate = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            return true;
        }

        public async Task<bool> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
                throw new AuthException("User not found", 401);

            // generate reset token (Guid)
            user.ResetKey = Guid.NewGuid();
            user.ResetKeyExpiry = DateTime.UtcNow.AddHours(1);

            await _userRepository.UpdateAsync(user);

            // TODO: Send email with reset link (resetToken)

            return true;
        }
        public async Task<bool> ConfirmResetPasswordAsync(ConfirmResetPasswordRequest request)
        {
            var user = await _userRepository.GetByResetKeyAsync(Guid.Parse(request.ResetKey));
            if (user == null)
                throw new AuthException("InvalID credentials", 401);

            if (user.ResetKeyExpiry == null || user.ResetKeyExpiry < DateTime.UtcNow)
                throw new AuthException("Reset key has expired", 401);

            // hash new password
            var (hash, salt) = PasswordHelper.HashPassword(request.NewPassword);

            user.PasswordHash = hash;
            user.PasswordSalt = salt;
            user.ForcePasswordReset = false;
            user.ResetKey = null;
            user.ResetKey = null;
            user.UpdatedDate = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);

            return true;
        }
        private (string Token, DateTime ExpiresAt) GenerateJwtToken(User user, List<string> roles)
        {
            var jwtKey = _config["Jwt:Key"] ?? throw new InvalidOperationException("JWT key is missing in configuration.");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(15);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.ID.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, user.CompanyID.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            if (roles != null && roles.Any())
            {
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return (new JwtSecurityTokenHandler().WriteToken(token), expires);
        }

        private string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }
    }
}
