using Microsoft.EntityFrameworkCore;
using Shop.Core.Entities;
using Shop.Core.Interfaces.IRepositories;
using Shop.Infrastructure.Data;

namespace Shop.Infrastructure.Repositories
{
    public class CompanyTypeRepository : ICompanyTypeRepository
    {
        private readonly ShopContext _context;
        public CompanyTypeRepository(ShopContext context)
        {
            _context = context;
        }
        public async Task<IReadOnlyCollection<CompanyType>> GetAllAsync()
        {
            return await _context.CompanyTypes
                .ToListAsync();
        }

        public async Task<CompanyType?> GetByIdAsync(int companyTypeId)
        {
            return await _context.CompanyTypes
                .FindAsync(companyTypeId);
        }

 
    }
}
