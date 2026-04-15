using Microsoft.EntityFrameworkCore;
using Shop.Core.Entities;
using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IRepositories;
using Shop.Infrastructure.Data;
using System.Threading.Tasks;


namespace Shop.Infrastructure.Repositories
{
    public class MerchantRepository : IMerchantRepository
    {
        private readonly StoreContext _storeContext;
        public MerchantRepository(StoreContext storeContext)
        {
          _storeContext = storeContext;
        }
        public async Task AddAsync(Merchant merchant)
        {
            await _storeContext
                .AddAsync(merchant);
        }

        public async Task<bool> DoesCompanyNameExist(string companyName)
        {
            return await _storeContext.Merchants
                .AnyAsync(m=>m.CompanyName == companyName);
        }

        public async Task<IReadOnlyList<Merchant>> GetAllAsync(int page, int pageSize)
        {
            return await _storeContext.Merchants
                .ToListAsync();
        }

        public async Task<Merchant?> GetByCompanyNameAsync(string companyName)
        {
            return await _storeContext.Merchants
                .FirstOrDefaultAsync(m=>m.CompanyName == companyName);
        }

        public async Task<Merchant?> GetByEmailAsync(string email)
        {
            return await _storeContext.Merchants
                .FirstOrDefaultAsync(m=>m.User.Email == email);
        }

        public async Task<Merchant?> GetByIdAsync(int userId)
        {
            return await _storeContext.Merchants
                .FirstOrDefaultAsync(m=>m.UserId == userId);
        }

        public void Update(Merchant merchant)
        {
             _storeContext.Merchants.Update(merchant);
        }
    }
}
