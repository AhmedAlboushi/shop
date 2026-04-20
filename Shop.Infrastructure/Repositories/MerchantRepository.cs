using Microsoft.EntityFrameworkCore;
using Shop.Core.Entities;
using Shop.Core.Enums;
using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IRepositories;
using Shop.Infrastructure.Data;
using System.Threading.Tasks;


namespace Shop.Infrastructure.Repositories
{
    public class MerchantRepository : IMerchantRepository
    {
        private readonly ShopContext _context;
        public MerchantRepository(ShopContext shopContext)
        {
          _context = shopContext;
        }
        public async Task AddAsync(Merchant merchant)
        {
            await _context
                .AddAsync(merchant);
        }

        public async Task<bool> DoesCompanyNameExist(string companyName)
        {
            return await _context.Merchants
                .AnyAsync(m=>m.Company.CompanyName == companyName);
        }

        public async Task<IReadOnlyList<Merchant>> GetAllAsync(int page, int pageSize)
        {
            return await _context.Merchants    
                .Skip((page-1)*pageSize)
                .Take(pageSize)
                .Include(m => m.Company)
                .Include(m=>m.User)
                .ToListAsync();
        }

        public async Task<Merchant?> GetByCompanyNameAsync(string companyName)
        {
            return await _context.Merchants
                .Include(m=>m.User)
                .Include(m=>m.Company)
                .FirstOrDefaultAsync(m=>m.Company.CompanyName == companyName);
        }

        public async Task<Merchant?> GetByEmailAsync(string email)
        {
            return await _context.Merchants
                 .Include(m => m.User)
                 .Include(m => m.Company)
                .FirstOrDefaultAsync(m=>m.User.Email == email);
        }

        public async Task<Merchant?> GetByIdAsync(int merchantId)
        {
            return await _context.Merchants
                .Include(m => m.User)
                .Include(m=>m.Company)
                .FirstOrDefaultAsync(m=>m.MerchantId == merchantId);
        }

        public async Task<bool> DoesMerchantExistForUserAsync(int userId)
        {
            return await _context.Merchants
                .AnyAsync(m=>m.UserId == userId);
        }



        public void Update(Merchant merchant)
        {
             _context.Merchants
                .Update(merchant);
        }

        public async Task<bool> DoesMerchantExistAsync(int merchantId)
        {
            return await _context.Merchants
                .AnyAsync(m => m.MerchantId == merchantId);
        }

   
    }
}
