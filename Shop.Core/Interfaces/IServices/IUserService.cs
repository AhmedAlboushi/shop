using Shop.Core.Entities;
using Shop.Core.Dtos.User;


namespace Shop.Core.Interfaces.IServices
{
    public interface IUserService
    {

        Task<UserDto?> GetUserByIdAsync(int userId);
        Task<IReadOnlyList<UserDto>> GetAllUsersAsync(int page=1,int pageSize = 20);
        Task<UserDto> CreateUserAsync(CreateUserDto userDto);
        Task<UserDto> UpdateUserAsync(int userId,UpdateUserDto userDto);
        Task<UserDto?> GetUserByEmailAsync(string email);
        Task<UserDto?> GetUserByUsernameAsync(string username);

    }
}
