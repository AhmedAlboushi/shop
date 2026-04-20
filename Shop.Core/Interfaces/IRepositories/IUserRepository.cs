using Shop.Core.Entities;

namespace Shop.Core.Interfaces.IRepositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int userId);
        Task<IReadOnlyList<User>> GetAllAsync(int page,int pageSize);
        Task AddAsync(User user);
        void Update(User user);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByUsernameAsync(string username);

        Task<bool> DoesUserExistByIdAsync(int userId);
        Task<bool> DoesUserNameExistAsync(string username);

        Task<bool> DoesUserEmailExistAsync(string email);

    }
}
