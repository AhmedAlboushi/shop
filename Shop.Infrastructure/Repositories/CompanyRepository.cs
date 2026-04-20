using Microsoft.EntityFrameworkCore;
using Shop.Core.Entities;
using Shop.Core.Interfaces.IRepositories;
using Shop.Infrastructure.Data;

namespace Shop.Infrastructure.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly ShopContext _companyContext;
        public CompanyRepository(ShopContext companyContext)
        {
            _companyContext = companyContext;
        }

        public async Task AddAsync(Company company)
        {
           await _companyContext.Companies
                .AddAsync(company);
        }

        public async Task<bool> DoesCompanyExistAsync(int companyId)
        {
            return await _companyContext.Companies
                .AnyAsync(c=>c.CompanyId == companyId);
        }

        public async Task<bool> DoesCompanyNameExistAsync(string companyName)
        {
            return await _companyContext.Companies
                .AnyAsync(c => c.CompanyName == companyName);
        }

        public async Task<bool> DoesMerchantHaveCompanyAsync(int merchantId)
        {
            return await _companyContext.Companies
                .AnyAsync(c=>c.MerchantId == merchantId);
        }

        public async Task<IReadOnlyList<Company>> GetAllAsync(int page, int pageSize)
        {
            return await _companyContext.Companies
                .Skip((page-1)*pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Company?> GetByCompanyNameAsync(string companyName)
        {
            return await _companyContext.Companies
                .FirstOrDefaultAsync(c=>c.CompanyName == companyName);
        }

        public async Task<Company?> GetByIdAsync(int companyId)
        {
            return await _companyContext.Companies
              .FirstOrDefaultAsync(c => c.CompanyId == companyId);
        }

        public async Task<Company?> GetByMerchantIdAsync(int merchantId)
        {
            return await _companyContext.Companies
            .FirstOrDefaultAsync(c => c.MerchantId == merchantId);
        }

        public void Update(Company company)
        {
            _companyContext.Update(company);
        }
    }
}
