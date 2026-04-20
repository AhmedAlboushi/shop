
using Shop.Core.Dtos.User;
using Shop.Core.Entities;
using Shop.Core.Enums;
using Shop.Core.Helpers;
using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IRepositories;
using Shop.Core.Interfaces.IServices;
using System.Linq;
namespace Shop.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPermissionService _permissionService;
        public UserService(IUnitOfWork unitOfWork, IPermissionService permissionService)
        {
            _unitOfWork = unitOfWork;
            _permissionService = permissionService;
        }

        public async Task<IReadOnlyList<UserDto>> GetAllUsersAsync(int page = 1,int pageSize = 20)
        {
        (page,pageSize) = PaginationHelper.Verify(page, pageSize);

            var users = await _unitOfWork.Users.GetAllAsync(page, pageSize);


            return users.Select(user => new UserDto()
            {
                UserId = user.UserId,
                UserName = user.UserName,
                CreatedAt = DateTime.UtcNow,
                Email = user.Email,
                Phone = user.Phone,
                IsActive = user.IsActive,
                RoleName = ((UserRole)user.RoleId).ToString(),
            }).ToList();
        }

        public async Task<UserDto?> GetUserByEmailAsync(int userId ,string email)
        {
           var user = await _unitOfWork.Users.GetByEmailAsync(email);

            if (user == null)
                throw new KeyNotFoundException("User doesn't exist");

            _permissionService.UserAuthorization(userId, user);


            return new UserDto()
            {
                UserId = user.UserId,
                UserName= user.UserName,
                CreatedAt= DateTime.UtcNow,
                IsActive= user.IsActive,
                Phone = user.Phone,
                Email = user.Email,
                RoleName = ((UserRole)user.RoleId).ToString(),
            };
        }

        public async Task<UserDto?> GetUserByIdAsync(int requestUserId, int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User doesn't exist");

            _permissionService.UserAuthorization(requestUserId, user);

            return new UserDto()
            {
                UserId = user.UserId,
                UserName = user.UserName,
                CreatedAt = DateTime.UtcNow,
                Phone = user.Phone,
                IsActive = user.IsActive,
                Email = user.Email,
                RoleName = ((UserRole)user.RoleId).ToString(),
            };
        }

        public async Task<UserDto?> GetUserByUsernameAsync(int userId, string username)
        {

            var user = await _unitOfWork.Users.GetByUsernameAsync(username);

            if (user == null)
                throw new KeyNotFoundException("User doesn't exist");

            _permissionService.UserAuthorization(userId, user);


            return new UserDto()
            {
                UserId = user.UserId,
                UserName = user.UserName,
                CreatedAt = DateTime.UtcNow,
                Phone= user.Phone,
                IsActive = user.IsActive,
                Email = user.Email,
                RoleName = ((UserRole)user.RoleId).ToString(),
            };
        }

        public async Task UpdateUserAsync(int requestUserId, int userId,UpdateUserDto userDto)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User doesn't exist");

            _permissionService.UserAuthorization(userId, user);


            if (await _unitOfWork.Users.DoesUserNameExistAsync(userDto.UserName))
                throw new InvalidOperationException("Username already exists");



            user.UserName = userDto.UserName;

           _unitOfWork.Users.Update(user);


           await _unitOfWork.CompleteAsync();

         

        }
    }
}
