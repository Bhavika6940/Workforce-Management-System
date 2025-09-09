using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Domain.Entities;
using JobPortal.Domain.Entities.RefreshToken;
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

        public AuthService(ILogger<AuthService> logger, IUserContextService userContext ,IPasswordHasher passwordHasher, IJwtTokenGenerator jwtTokenGenerator, IUnitOfWork uow)
        {
            _logger = logger;
            _userContext = userContext;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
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
            var acesstoken = _jwtTokenGenerator.GenerateToken(user, roleNames);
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
                AccessToken = acesstoken,
                RefreshToken = refreshToken
            }, "Token generated succesfully.");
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
            var acesstoken = _jwtTokenGenerator.GenerateToken(user, roleNames);

            return Result<LoginResponseDto>.Success(new LoginResponseDto
            {
                AccessToken = acesstoken,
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
   
        public async Task<Result<int>> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
        {
            var user = await _uow.Auths.GetByUsernameAsync(resetPasswordDto.Username);
            if (user == null)
            {
                _logger.LogWarning($"User with username {resetPasswordDto.Username} not found");
                return Result<int>.Fail($"User with username {resetPasswordDto.Username} not found");
            }

            //Encrypt user password before adding
            var currentUserId = 1; //_userContext.GetCurrentUserId();
            var date = DateTime.Now;
            user.Password = _passwordHasher.Hash(resetPasswordDto.NewPassword);
            user.ModifiedBy = currentUserId;
            user.ModifiedOn = date;

            await _uow.Auths.UpdateAsync(user);
            await _uow.SaveChangesAsync();

            return Result<int>.Success(currentUserId, $"Password reset successfully for username {resetPasswordDto.Username}");
        }
    }
}
