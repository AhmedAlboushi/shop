

using Shop.Core.Entities;

namespace Shop.Core.Interfaces.IRepositories
{
    public interface IMerchantApplicationRepository
    {
        Task<MerchantApplication?> GetByIdAsync(int merchantApplicationId);
        Task<IReadOnlyList<MerchantApplication>> GetAllAsync(int page, int pageSize);
        Task<IReadOnlyList<MerchantApplication>> GetAllApprovedAsync(int page, int pageSize);
        Task<IReadOnlyList<MerchantApplication>> GetAllRejectedAsync(int page, int pageSize);
        Task<IReadOnlyList<MerchantApplication>> GetAllPendingAsync(int page, int pageSize);

        Task AddAsync(MerchantApplication merchantApplication);
        void ApproveApplication(MerchantApplication merchantApplication);

        void RejectApplication(MerchantApplication merchantApplication);

        Task<MerchantApplication?> GetByUserIdAsync(int userId);

        public Task<bool> DoesActiveApplicationExistAsync(int userId);

    }
}
