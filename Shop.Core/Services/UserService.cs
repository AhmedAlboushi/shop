
using Shop.Core.Dtos.User;
using Shop.Core.Entities;
using Shop.Core.Enums;
using Shop.Core.Interfaces.IRepositories;
using Shop.Core.Interfaces.IServices;
using System.Linq;
namespace Shop.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task CreateUserAsync(CreateUserDto userDto)
        {
            if (await _userRepository.DoesUserNameExist(userDto.UserName)) throw new InvalidOperationException("Username already exists");

            var user = new User()
            {
                UserName = userDto.UserName,
                CreatedAt = DateTime.UtcNow,
                Email = userDto.Email,
                IsActive = true,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.Password),
                RoleId = (short)UserRole.Customer
            };
            await _userRepository.AddAsync(user);
        }

        public async Task<IReadOnlyList<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();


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
           var user = await _userRepository.GetByEmailAsync(email);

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
            var user = await _userRepository.GetByIdAsync(userId);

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

            var user = await _userRepository.GetByUsernameAsync(username);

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

        public async Task UpdateUserAsync(int userId,UpdateUserDto userDto)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null) throw new KeyNotFoundException("User doesn't exist");
            if (await _userRepository.DoesUserNameExist(userDto.UserName)) throw new InvalidOperationException("Username already exists");



            user.UserName = userDto.UserName;

           _userRepository.Update(user);


            // PUT UNIT WORK HERE!


        }
    }
}
