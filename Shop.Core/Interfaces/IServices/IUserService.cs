using Shop.Core.Entities;
using Shop.Core.Dtos.User;


namespace Shop.Core.Interfaces.IServices
{
    public interface IUserService
    {
        Task<UserDto?> GetUserByIdAsync(int requestUserId,int userId);
        Task<IReadOnlyList<UserDto>> GetAllUsersAsync(int page=1,int pageSize = 20);
        Task UpdateUserAsync(int requestUserId,int userId,UpdateUserDto userDto);
        Task<UserDto?> GetUserByEmailAsync(int userId,string email);
        Task<UserDto?> GetUserByUsernameAsync(int userId,string username);

    }
}
