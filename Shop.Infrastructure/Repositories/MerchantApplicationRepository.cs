
using Microsoft.EntityFrameworkCore;
using Shop.Core.Entities;
using Shop.Core.Enums;
using Shop.Core.Interfaces.IRepositories;
using Shop.Infrastructure.Data;

namespace Shop.Infrastructure.Repositories
{
    public class MerchantApplicationRepository : IMerchantApplicationRepository
    {

        private readonly ShopContext _context;
        public MerchantApplicationRepository(ShopContext context)
        {
                _context = context;
        }
        public async Task AddAsync(MerchantApplication merchantApplication)
        {
            await _context.MerchantApplications
                .AddAsync(merchantApplication);
        }

        public void ApproveApplication(MerchantApplication merchantApplication)
        {
            _context.MerchantApplications
                .Update(merchantApplication);
        }

        public async Task<IReadOnlyList<MerchantApplication>> GetAllApprovedAsync(int page, int pageSize)
        {
            return await _context.MerchantApplications
              .Where(ma => ma.Status == ApplicationStatus.Approved)
              .Skip((page - 1) * pageSize)
              .Take(pageSize)
              .ToListAsync();
        }

        public async Task<IReadOnlyList<MerchantApplication>> GetAllAsync(int page, int pageSize)
        {
            return await _context.MerchantApplications
                .Skip((page-1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<MerchantApplication>> GetAllPendingAsync(int page, int pageSize)
        {
            return await _context.MerchantApplications
                .Where(ma => ma.Status == ApplicationStatus.Pending)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<MerchantApplication>> GetAllRejectedAsync(int page, int pageSize)
        {
            return await _context.MerchantApplications
               .Where(ma => ma.Status == ApplicationStatus.Rejected)
               .Skip((page - 1) * pageSize)
               .Take(pageSize)
               .ToListAsync();
        }

        public async Task<MerchantApplication?> GetByIdAsync(int merchantApplication)
        {
            return await _context.MerchantApplications
                .FindAsync(merchantApplication);
        }

        public async Task<MerchantApplication?> GetByUserIdAsync(int userId)
        {
            return await _context.MerchantApplications
                .FirstOrDefaultAsync(ma=>ma.UserId == userId);
        }

        public void RejectApplication(MerchantApplication merchantApplication)
        {
            _context.MerchantApplications.Update(merchantApplication);
        }
        public async Task<bool> DoesActiveApplicationExistAsync(int userId)
        {
            return await _context.MerchantApplications
                .AnyAsync(ma => ma.UserId == userId &&
           (ma.Status == ApplicationStatus.Pending ||
            ma.Status == ApplicationStatus.Approved));
        }
    }
}
