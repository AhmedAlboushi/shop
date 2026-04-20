

using Shop.Core.Dtos.MerchantApplication;
using Shop.Core.Entities;

namespace Shop.Core.Interfaces.IServices
{
    public interface IMerchantApplicationService
    {
        Task<MerchantApplicationDto?> GetByIdAsync(int userId,int merchantApplicationId);
        Task<MerchantApplicationDto?> GetByUserIdAsync(int requestUserId, int userId);
        Task<IReadOnlyList<MerchantApplicationDto>> GetAllAsync(int page, int pageSize);
        Task<IReadOnlyList<MerchantApplicationDto>> GetAllApprovedAsync(int page, int pageSize);
        Task<IReadOnlyList<MerchantApplicationDto>> GetAllRejectedAsync(int page, int pageSize);
        Task<IReadOnlyList<MerchantApplicationDto>> GetAllPendingAsync(int page, int pageSize);

        Task<MerchantApplicationDto> CreateMerchantApplicationAsync(int userId,CreateMerchantApplicationDto merchantApplicationDto);
        Task ApproveApplication(int merchantApplicationId);

        Task RejectApplication(int merchantApplicationId);


    }
}
