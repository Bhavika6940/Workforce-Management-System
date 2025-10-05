using AutoMapper;
using JobPortal.Application.Common;
using JobPortal.Application.DTOs.User;
using JobPortal.Application.Interfaces.Auth;
using JobPortal.Application.Interfaces.Shared;
using JobPortal.Application.Interfaces.Users;
using JobPortal.Domain.Entities.Users;
using Microsoft.Extensions.Logging;

namespace JobPortal.Application.Services
{
    public class UserService : IUserService
    {
        private readonly ILogger<UserService> _logger;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUserContextService _userContext;
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public UserService(ILogger<UserService> logger, IPasswordHasher passwordHasher, 
            IUserContextService userContext, IUnitOfWork uow, IMapper mapper)
        {
            _logger = logger;
            _passwordHasher = passwordHasher;
            _userContext = userContext;
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<Result<PaginatedResponse<UserListDto>>> GetAllFilterAsync(UserFiltersDto userFiltersDto)
        {
            _logger.LogInformation("Get all users called.");
            var (users, totalCount) = await _uow.Users.GetAllAsync(userFiltersDto);
            var userDtos = _mapper.Map<List<UserListDto>>(users);

            var result = new PaginatedResponse<UserListDto>(userDtos, totalCount, 
                userFiltersDto.PageNumber, userFiltersDto.PageSize);

            if (result == null)
            {
                _logger.LogWarning("User not found");
                return Result<PaginatedResponse<UserListDto>>.Fail("Users not found");
            }

            return Result<PaginatedResponse<UserListDto>>.Success(result, "Users retrieved successfully.");
        }

        public async Task<Result<List<GetAllUsersDto>>> GetUsersByRoleAsync(List<string> roleNames)
        {
            var users = await _uow.Users.GetUsersByRoleAsync(roleNames);

            if (users == null)
            {
                _logger.LogWarning("Users not found.");
                return Result<List<GetAllUsersDto>>.Fail("Users not found.");
            }

            var result = _mapper.Map<List<GetAllUsersDto>>(users);
            return Result<List<GetAllUsersDto>>.Success(result, "Users retrieved successfully.");
        }

        public async Task<Result<UserDto>> GetByUsernameAsync(string username)
        {
            //Find user data using username
            var user = await _uow.Users.GetByUsernameAsync(username);
            if (user == null)
            {
                _logger.LogWarning("User not found in GetByUsername with username : {username}", username);
                return Result<UserDto>.Fail("User not found");
            }

            var result = _mapper.Map<UserDto>(user);
            return Result<UserDto>.Success(result, "User by username retrieved successfully."); 
        }

        public async Task<Result<UserDto>> GetByUserIdAsync(int id)
        {
            //Find user data using id
            var user = await _uow.Users.GetByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User not found in GetByUserId with id : {id}", id);
                return Result<UserDto>.Fail("User not found");
            }

            //Map user and roles with id and name
            var result = _mapper.Map<UserDto>(user);
            return Result<UserDto>.Success(result, "User by userid retrieved successfully.");
        }

        public async Task<Result<int>> AddUserAsync(CreateUserDto createUserDto)
        {
            //Find user data using username
            var existingUser = await _uow.Users.GetByUsernameAsync(createUserDto.Username);
            if (existingUser != null)
            {
                _logger.LogWarning("Username is already taken by another user : {Username}", createUserDto.Username);
                return Result<int>.Fail("Username is already taken.");
            }

            if (createUserDto.RoleIds == null || !createUserDto.RoleIds.Any())
            {
                _logger.LogWarning("Atleast one role must be assigned.");
                return Result<int>.Fail("Atleast one role must be assigned..");
            }

            //Add current user details and encrypt password  
            var currentUserId = _userContext.GetCurrentUserId();
            var user = _mapper.Map<User>(createUserDto);
            user.Password = _passwordHasher.Hash(createUserDto.Password);
            user.CreatedBy = currentUserId;
            user.ModifiedBy = currentUserId;

            //Map user with role id in the UserRoleMapping table
            user.UserRoleMapping = createUserDto.RoleIds.Select(roleId =>
                new UserRoleMapping
                {
                    RoleId = roleId,
                    CreatedBy = currentUserId,
                    ModifiedBy = currentUserId,
                }).ToList();

            await _uow.Users.AddAsync(user);
            await _uow.SaveChangesAsync();
            return Result<int>.Success(user.Id, "User added successfully.");
        }

        public async Task<Result<int>> UpdateUserAsync(UpdateUserDto updateUserDto)
        {
            if (updateUserDto.RoleIds == null || !updateUserDto.RoleIds.Any())
            {
                _logger.LogWarning("Atleast one role must be assigned.");
                return Result<int>.Fail("Atleast one role must be assigned..");
            }

            //Find user data using id
            var user = await _uow.Users.GetByIdAsync(updateUserDto.Id);
            if (user == null)
            {
                _logger.LogWarning("User not found while updating user with Id : {Id}", updateUserDto.Id);
                return Result<int>.Fail("User not found");
            }
            _mapper.Map(updateUserDto, user);

            //Add current user details and encrypt password
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;

            user.ModifiedBy = currentUserId;
            user.ModifiedOn = date;

            //Remove existing role ids and add new in UserRoleMappings
            _uow.Users.RemoveUserRoleMappingsAsync(updateUserDto.Id);
            user.UserRoleMapping = updateUserDto.RoleIds.Select(roleId =>
                new UserRoleMapping
                {
                    RoleId = roleId,
                    CreatedBy = currentUserId,
                    ModifiedBy = currentUserId,
                    ModifiedOn = date
                }).ToList();

            _uow.Users.Update(user);
            await _uow.SaveChangesAsync();

            return Result<int>.Success(user.Id,"User updated successfully.");
        }

        public async Task<Result<int>> DeleteUserAsync(int userId)
        {
            //Get user by user id and check if exists
            var user = await _uow.Users.GetByIdAsync(userId);
            if (user == null) 
            {
                _logger.LogWarning("User not found for deleting user with Id : {Id}", userId);
                return Result<int>.Fail("User not found");
            }

            //Check if user has created any jobs 
            var hasCreatedJobs = await _uow.Jobs.HasJobsCreatedByUserAsync(userId);
            if(hasCreatedJobs)
            {
                _logger.LogWarning("User created job cannot delete user with user id: {userId}", userId);
                return Result<int>.Fail("Cannot delete user: User has created jobs.");
            }

            //Soft delete user
            var currentUserId = _userContext.GetCurrentUserId();
            var date = DateTime.Now;
            user.ModifiedBy = currentUserId;
            user.ModifiedOn = date;
            user.IsDeleted = true;

            //Delete user rolemapping as well
            foreach (var mapping in user.UserRoleMapping)
            {
                mapping.IsDeleted = true;
                mapping.ModifiedBy = currentUserId;
                mapping.ModifiedOn = date; 
            }

            _uow.Users.Delete(user);
            await _uow.SaveChangesAsync();

            return Result<int>.Success(user.Id, "User deleted successfully.");
        }
    }
}