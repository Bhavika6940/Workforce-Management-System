using AutoMapper;
using JobPortal.Application.DTOs.User;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Application.Interfaces.Jobs;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Application.Interfaces.Users;
using JobPortal.Domain.Entities.User;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace JobPortal.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public UserService(IPasswordHasher passwordHasher, IHttpContextAccessor httpContextAccessor, 
            IUnitOfWork uow, IMapper mapper)
        {
            _passwordHasher = passwordHasher;
            _httpContextAccessor = httpContextAccessor;
            _mapper = mapper;
            _uow = uow;
        }

        private int GetCurrentUserId()
        {
            var userIdString = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdString, out var id) ? id : throw new UnauthorizedAccessException();
        }

        public async Task<IEnumerable<UserListDto>> GetAllAsync()
        {
            var users = await _uow.Users.GetAllAsync();
            return _mapper.Map<IEnumerable<UserListDto>>(users);
        }

        public async Task<UserDto> GetByUsernameAsync(string username)
        {
            var user = await _uow.Users.GetByUsernameAsync(username);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> GetByUserIdAsync(int id)
        {
            var user = await _uow.Users.GetByIdAsync(id);
            if (user == null && !user.IsActive)
            {
                throw new Exception("User not found.");
            }

            return _mapper.Map<UserDto>(user);
        }

        public async Task AddUserAsync(CreateUserDto createUserDto)
        {
            var existingUser = await _uow.Users.GetByUsernameAsync(createUserDto.Username);
            if (existingUser != null)
                throw new Exception("Username is already taken.");

            var currentUserId = GetCurrentUserId();

            var user = _mapper.Map<User>(createUserDto);
            user.Password = _passwordHasher.Hash(createUserDto.Password);
            user.CreatedBy = currentUserId;
            user.CreatedOn = DateTime.Now;
            user.ModifiedBy = currentUserId;
            user.ModifiedOn = DateTime.Now;
            user.UserRoleMapping = createUserDto.RoleIds.Select(roleId =>
                new UserRoleMapping
                {
                    RoleId = roleId,
                    CreatedBy = currentUserId,
                    CreatedOn = DateTime.Now,
                    ModifiedBy = currentUserId,
                    ModifiedOn = DateTime.Now
                }).ToList();

            await _uow.Users.AddAsync(user);
            await _uow.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(UpdateUserDto updateUserDto)
        {
            var user = await _uow.Users.GetByIdAsync(updateUserDto.Id);
            if (user == null)
                throw new Exception("User not found.");

            _mapper.Map(updateUserDto, user);

            var currentUserId = GetCurrentUserId();
            user.Password = _passwordHasher.Hash(updateUserDto.Password);
            user.ModifiedBy = currentUserId;
            user.ModifiedOn = DateTime.Now;

            await _uow.Users.UpdateAsync(user);
            await _uow.SaveChangesAsync();
        }

        public async Task DeleteUsersync(int userId)
        {
            var user = await _uow.Users.GetByIdAsync(userId);
            if (user == null)
                throw new Exception("User not found.");

            var hasCreatedJobs = await _uow.Jobs.HasJobsCreatedByUserAsync(userId);
            if(hasCreatedJobs)
            {
                throw new InvalidOperationException("Cannot delete user: User has created jobs.");
            }

            await _uow.Users.DeleteAsync(user);
            await _uow.SaveChangesAsync();
        }
    }
}