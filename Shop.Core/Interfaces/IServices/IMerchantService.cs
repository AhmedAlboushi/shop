using Shop.Core.Dtos.Merchant;
using Shop.Core.Entities;

namespace Shop.Core.Interfaces.IServices
{
    public interface IMerchantService
    {
        Task<MerchantDto?> GetByIdAsync(int userId);
        Task<IReadOnlyList<MerchantDto>> GetAllAsync(int page, int pageSize);
        Task<MerchantDto> CreateMerchantAsync(CreateMerchantDto merchantDto);
        Task UpdateCompanyNameAsync(UpdateMerchantDto merchantDto);
        Task DisableMerchantAsync(int userId,int merchantId);
        Task EnableMerchantAsync(int userId, int merchantId);
        Task<MerchantDto?> GetByEmailAsync(string email);
        Task<MerchantDto?> GetByCompanyNameAsync(string companyName);


    }
}
