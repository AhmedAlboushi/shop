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

        public async Task<bool> DoesUserNameExist(string username)
        {
            return await _context.Users.AnyAsync(u => u.UserName == username);
        }

        public override async Task<IReadOnlyList<User>> GetAllAsync()
        {
          return await _context.Users.ToListAsync();
         

         
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u=>u.Email == email);

        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                       .FirstOrDefaultAsync(u => u.UserName == username);
        }
    }
}
