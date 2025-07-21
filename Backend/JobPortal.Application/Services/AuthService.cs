using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.DTOs.Common;
using JobPortal.Application.DTOs.User;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Application.Interfaces.Users;
using JobPortal.Domain.Entities.User;

namespace JobPortal.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IUnitOfWork _uow;

        public AuthService(IPasswordHasher passwordHasher, IJwtTokenGenerator jwtTokenGenerator, IUnitOfWork uow)
        {
            _passwordHasher = passwordHasher;
            _jwtTokenGenerator = jwtTokenGenerator;
            _uow = uow;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _uow.Auths.GetByUsernameAsync(loginDto.Username);
            var verifyPassword = _passwordHasher.Verify(loginDto.Password, user.Password);

            if (!user.IsActive)
                throw new Exception("User is Inactive.");

            if (user == null || !verifyPassword)
                throw new Exception("Invalid Credentials!!!");

            var roleNames = user.UserRoleMapping.Select(urm => urm.Role.Name).ToList();
            var token = _jwtTokenGenerator.GenerateToken(user, roleNames);
            return new LoginResponseDto { Token = token };
        }

        public Task LogoutAsync()
        {
            throw new NotImplementedException();
        }

        public async Task ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
        {
            var user = await _uow.Auths.GetByUsernameAsync(resetPasswordDto.Username);
            if (user == null)
                throw new Exception($"User with username '{resetPasswordDto.Username}' not found");

            user.Password = _passwordHasher.Hash(resetPasswordDto.NewPassword);
            user.ModifiedOn = DateTime.Now;
            await _uow.Auths.UpdateAsync(user);
            await _uow.SaveChangesAsync();
        }

    }
}
