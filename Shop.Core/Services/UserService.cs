
using Shop.Core.Dtos.User;
using Shop.Core.Entities;
using Shop.Core.Enums;
using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IRepositories;
using Shop.Core.Interfaces.IServices;
using System.Linq;
namespace Shop.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserDto> CreateUserAsync(CreateUserDto userDto)
        {
            if (await _unitOfWork.Users.DoesUserNameExist(userDto.UserName)) throw new InvalidOperationException("Username already exists");

            if (await _unitOfWork.Users.DoesUserEmailExist(userDto.Email)) throw new InvalidOperationException("Email already exists");


            var user = new User()
            {
                UserName = userDto.UserName,
                CreatedAt = DateTime.UtcNow,
                Email = userDto.Email,
                IsActive = true,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.Password),
                RoleId = (short)UserRole.Customer
            };
            await _unitOfWork.Users.AddAsync(user);

            await _unitOfWork.CompleteAsync();

            return new UserDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                RoleName = ((UserRole)(user.RoleId)).ToString()
            };
        }

        public async Task<IReadOnlyList<UserDto>> GetAllUsersAsync(int page = 1,int pageSize = 20)
        {
            var users = await _unitOfWork.Users.GetAllAsync(page, pageSize);


            return users.Select(user => new UserDto()
            {
                UserId = user.UserId,
                UserName = user.UserName,
                CreatedAt = DateTime.UtcNow,
                Email = user.Email,
                IsActive = true,
                RoleName = ((UserRole)user.RoleId).ToString(),
            }).ToList();
        }

        public async Task<UserDto?> GetUserByEmailAsync(string email)
        {
           var user = await _unitOfWork.Users.GetByEmailAsync(email);

            if (user == null) throw new KeyNotFoundException("User doesn't exist");


            return new UserDto()
            {
                UserId = user.UserId,
                UserName= user.UserName,
                CreatedAt= DateTime.UtcNow,
                IsActive= true,
                Email = user.Email,
                RoleName = ((UserRole)user.RoleId).ToString(),
            };
        }

        public async Task<UserDto?> GetUserByIdAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            if (user == null) throw new KeyNotFoundException("User doesn't exist");

            return new UserDto()
            {
                UserId = user.UserId,
                UserName = user.UserName,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                Email = user.Email,
                RoleName = ((UserRole)user.RoleId).ToString(),
            };
        }

        public async Task<UserDto?> GetUserByUsernameAsync(string username)
        {

            var user = await _unitOfWork.Users.GetByUsernameAsync(username);

            if (user == null) throw new KeyNotFoundException("User doesn't exist");

            return new UserDto()
            {
                UserId = user.UserId,
                UserName = user.UserName,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                Email = user.Email,
                RoleName = ((UserRole)user.RoleId).ToString(),
            };
        }

        public async Task<UserDto> UpdateUserAsync(int userId,UpdateUserDto userDto)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            if (user == null) throw new KeyNotFoundException("User doesn't exist");
            if (await _unitOfWork.Users.DoesUserNameExist(userDto.UserName)) throw new InvalidOperationException("Username already exists");



            user.UserName = userDto.UserName;

           _unitOfWork.Users.Update(user);


           await _unitOfWork.CompleteAsync();

            return new UserDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email
            };

        }
    }
}
