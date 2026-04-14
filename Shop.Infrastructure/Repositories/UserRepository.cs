using Microsoft.EntityFrameworkCore;
using Shop.Core.Entities;
using Shop.Core.Interfaces.IRepositories;
using Shop.Infrastructure.Data;
using Shop.Infrastructure.Repositories.Abstractions;

namespace Shop.Infrastructure.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(StoreContext context) : base(context)
        {
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.UserCredential)
                .FirstOrDefaultAsync(u => u.UserId == id);
        }
        public async Task<bool> DoesUserEmailExist(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);

        }

        public async Task<bool> DoesUserNameExist(string username)
        {
            return await _context.Users.AnyAsync(u => u.UserName == username);
        }

        public async Task<IReadOnlyList<User>> GetAllAsync(int page,int pageSize)
        {
          return await _context.Users
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
         
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u=>u.UserCredential)
                .FirstOrDefaultAsync(u=>u.Email == email);

        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                                .Include(u => u.UserCredential)
                       .FirstOrDefaultAsync(u => u.UserName == username);
        }
    }
}
