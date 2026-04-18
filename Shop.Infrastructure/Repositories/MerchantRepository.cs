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
        private readonly ShopContext _shopContext;
        public MerchantRepository(ShopContext shopContext)
        {
          _shopContext = shopContext;
        }
        public async Task AddAsync(Merchant merchant)
        {
            await _shopContext
                .AddAsync(merchant);
        }

        public async Task<bool> DoesCompanyNameExist(string companyName)
        {
            return await _shopContext.Merchants
                .AnyAsync(m=>m.Company.CompanyName == companyName);
        }

        public async Task<IReadOnlyList<Merchant>> GetAllAsync(int page, int pageSize)
        {
            return await _shopContext.Merchants    
                .Skip((page-1)*pageSize)
                .Take(pageSize)
                .Include(m => m.Company)
                .Include(m=>m.User)
                .ToListAsync();
        }

        public async Task<Merchant?> GetByCompanyNameAsync(string companyName)
        {
            return await _shopContext.Merchants
                .Include(m=>m.User)
                .Include(m=>m.Company)
                .FirstOrDefaultAsync(m=>m.Company.CompanyName == companyName);
        }

        public async Task<Merchant?> GetByEmailAsync(string email)
        {
            return await _shopContext.Merchants
                 .Include(m => m.User)
                 .Include(m => m.Company)
                .FirstOrDefaultAsync(m=>m.User.Email == email);
        }

        public async Task<Merchant?> GetByIdAsync(int userId)
        {
            return await _shopContext.Merchants
                .Include(m => m.User)
                .Include(m=>m.Company)
                .FirstOrDefaultAsync(m=>m.UserId == userId);
        }

        public async Task<bool> MerchantExistsForUser(int userId)
        {
            return await _shopContext.Merchants
                .AnyAsync(m=>m.UserId == userId);
        }



        public void Update(Merchant merchant)
        {
             _shopContext.Merchants.Update(merchant);
        }
    }
}
