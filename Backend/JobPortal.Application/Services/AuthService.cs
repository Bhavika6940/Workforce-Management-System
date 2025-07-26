using JobPortal.Application.Common;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Application.Interfaces.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace JobPortal.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly ILogger<AuthService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IUnitOfWork _uow;

        public AuthService(ILogger<AuthService> logger, IHttpContextAccessor httpContextAccessor ,IPasswordHasher passwordHasher, IJwtTokenGenerator jwtTokenGenerator, IUnitOfWork uow)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
            _uow = uow;
        }

        private int GetCurrentUserId()
        {
            //Find logged in user id 
            var userIdString = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdString, out var id) ? id : throw new UnauthorizedAccessException();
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
            var token = _jwtTokenGenerator.GenerateToken(user, roleNames);
            return Result<LoginResponseDto>.Success(new LoginResponseDto { Token = token }, "Token generated succesfully.");
        }

        public Task<Result<string>> LogoutAsync()
        {
            //Unimplememted method
            throw new NotImplementedException();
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
            var currentUserId = GetCurrentUserId();
            user.Password = _passwordHasher.Hash(resetPasswordDto.NewPassword);
            user.ModifiedBy = currentUserId;
            user.ModifiedOn = DateTime.Now;

            await _uow.Auths.UpdateAsync(user);
            await _uow.SaveChangesAsync();

            return Result<int>.Success(currentUserId, $"Password reset successfully for username {resetPasswordDto.Username}");
        }
    }
}
