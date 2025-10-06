using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Entities.RefreshToken;
using JobPortal.Domain.Entities.Tokens;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace JobPortal.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly ILogger<AuthService> _logger;
        private readonly IUserContextService _userContext;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IUnitOfWork _uow;
        private readonly IEmailService _emailService;

        public AuthService(ILogger<AuthService> logger, IUserContextService userContext, 
            IPasswordHasher passwordHasher, IJwtTokenGenerator jwtTokenGenerator, 
            IEmailService emailService, IUnitOfWork uow)
        {
            _logger = logger;
            _userContext = userContext;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
            _emailService = emailService;
            _uow = uow;
        }

        public async Task<Result<LoginResponseDto>> LoginAsync(LoginDto loginDto)
        {
            //Check for null user or invalid password
            var user = await _uow.Auths.GetByUsernameAsync(loginDto.Username);
            if (user == null)
            {
                _logger.LogWarning("Login failed invalid credentials for user {Username}", loginDto.Username);
                return Result<LoginResponseDto>.Fail("Invalid Credentials!!!");
            }

            //Verify encrypted user password is correct or not
            var verifyPassword = _passwordHasher.Verify(loginDto.Password, user.Password);
            if (!verifyPassword)
            {
                _logger.LogWarning("Login failed invalid credentials for user {Username}", loginDto.Username);
                return Result<LoginResponseDto>.Fail("Invalid Credentials!!!");
            }

            //Check if user is inactive
            if (!user.IsActive)
            {
                _logger.LogWarning("User is inactive : {Username} ", loginDto.Username);
                return Result<LoginResponseDto>.Fail("User is inactive");
            }

            //Generate token and add roles for authorization
            var roleNames = user.UserRoleMapping.Select(urm => urm.Role.Name).ToList();
            var accessToken = _jwtTokenGenerator.GenerateToken(user, roleNames);
            var refreshToken = GenerateRefreshToken();
            var date = DateTime.Now;

            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                CreatedAt = date,
                ExpiresAt = date.AddDays(7),
                DeviceInfo = loginDto.deviceInfo,
            };

            await _uow.RefreshTokens.AddAsync(refreshTokenEntity);
            await _uow.SaveChangesAsync();
            return Result<LoginResponseDto>.Success( new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            }, "User logged in successfully.");
        }

        public async Task<Result<LoginResponseDto>> RefreshTokenAsync(RefreshTokenRequestDto refreshTokenRequestDto)
        {
            var existingToken = await _uow.RefreshTokens.GetByRefreshTokenAsync(refreshTokenRequestDto.RefreshToken);

            if (existingToken == null || !existingToken.IsActive) 
            {
                _logger.LogWarning("Invalid or expired refresh token.");
                return Result<LoginResponseDto>.Fail("Invalid or expired refresh token.");
            }

            var user = await _uow.Users.GetByIdAsync(existingToken.UserId);
            if (user == null)
            {
                _logger.LogWarning("User not found.");
                return Result<LoginResponseDto>.Fail("User not found.");
            }

            //Revoke the current refresh token
            var date = DateTime.Now;
            existingToken.RevokedAt = date;
            _uow.RefreshTokens.Update(existingToken);
            await _uow.SaveChangesAsync();

            //Issue new tokens
            var newRefreshToken = GenerateRefreshToken();
            var newRefreshTokenEntity = new RefreshToken
            {
                Token = newRefreshToken,
                UserId = user.Id,
                CreatedAt = date,
                ExpiresAt = date.AddDays(7),
                DeviceInfo = existingToken.DeviceInfo,
            };

            await _uow.RefreshTokens.AddAsync(newRefreshTokenEntity);
            await _uow.SaveChangesAsync();

            var roleNames = user.UserRoleMapping.Select(urm => urm.Role.Name).ToList();
            var accessToken = _jwtTokenGenerator.GenerateToken(user, roleNames);

            return Result<LoginResponseDto>.Success(new LoginResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken,
            }, "Token refreshed successfully.");
        }

        public async Task<Result<bool>> LogoutAsync()
        {
            var currentUserId = _userContext.GetCurrentUserId();
            var token = await _uow.RefreshTokens.GetByIdAsync(currentUserId);

            if(token == null)
            {
                _logger.LogWarning("Token not found.");
                return Result<bool>.Fail("Token not found.");
            }
            var date = DateTime.Now;
            token.RevokedAt = date;
            await _uow.SaveChangesAsync();

            return Result<bool>.Success(true, "Logged out successfully");
        }

        private string GenerateRefreshToken()
        {
            var randomBytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        public async Task<Result<string>> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto)
        {
            var user = await _uow.Auths.GetByUsernameAsync(forgotPasswordDto.Username);
            if (user == null)
            {
                _logger.LogWarning($"User with username {forgotPasswordDto.Username} not found");
                return Result<string>.Fail($"User with username {forgotPasswordDto.Username} not found");
            }

            bool isValidEmail = string.Equals(user.Email, forgotPasswordDto.Email, StringComparison.OrdinalIgnoreCase);
            if (isValidEmail) 
            {
                _logger.LogInformation("Valid email address entered.");
                var token = new PasswordResetToken
                {
                    UserId = user.Id,
                    Token = Guid.NewGuid().ToString(),
                    Expiry = DateTime.Now.AddMinutes(15),
                    IsUsed = false
                };

                await _uow.PasswordResetTokens.CreateAsync(token);
                await _uow.SaveChangesAsync();

                var email = await _emailService.SendResetPasswordEmailAsync(user.Email, token.Token);
                if(email == null)
                {
                    _logger.LogError($"Error occurred while sending email.", email.Message);
                    return Result<string>.Fail(email.Message);
                }
            }
            else
            {
                _logger.LogError($"Invalid email id {forgotPasswordDto.Email} of username {forgotPasswordDto.Username}");
                return Result<string>.Fail($"Invalid email id {forgotPasswordDto.Email}");
            }
            return Result<string>.Success(user.Email, $"A reset password link has been sent to you email address.");
        }

        public async Task<Result<string>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
        {
            if (resetPasswordDto.NewPassword != resetPasswordDto.ConfirmPassword)
            {
                _logger.LogWarning($"New password and confirm password does not match.");
                return Result<string>.Fail($"New password and confirm password does not match.");
            }

            var token = await _uow.PasswordResetTokens.GetValidTokenAsync(resetPasswordDto.Token); 
            if (token == null)
            {
                _logger.LogWarning($"Invalid link with token: {resetPasswordDto.Token}");
                return Result<string>.Fail($"Invalid link please check again.");
            }

            var user = await _uow.Users.GetByIdAsync(token.UserId);
            if (user == null)
            {
                _logger.LogWarning($"User not found for password reset token: {resetPasswordDto.Token}");
                return Result<string>.Fail($"User not found for password reset token.");
            }

            //Encrypt user password before adding
            var date = DateTime.Now;
            user.Password = _passwordHasher.Hash(resetPasswordDto.NewPassword);
            user.ModifiedOn = date;

            await _uow.Auths.UpdateAsync(user);
            await _uow.SaveChangesAsync();

            token.IsUsed = true;
            _uow.PasswordResetTokens.MarkAsUsedAsync(token);
            await _uow.SaveChangesAsync();

            return Result<string>.Success(resetPasswordDto.Token, $"Password reset successfully.");

        }
    }
}
