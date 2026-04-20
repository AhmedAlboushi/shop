using Shop.Core.Entities;


namespace Shop.Core.Interfaces.IRepositories
{
    public interface IMerchantRepository
    {

        Task<Merchant?> GetByIdAsync(int userId);
        Task<IReadOnlyList<Merchant>> GetAllAsync(int page, int pageSize);
        Task AddAsync(Merchant merchant);
        void Update(Merchant merchant);
        Task<Merchant?> GetByEmailAsync(string email);
        Task<Merchant?> GetByCompanyNameAsync(string companyName);

        Task<bool> DoesMerchantExistAsync(int merchantId);
        Task<bool> DoesMerchantExistForUserAsync(int userId);


    }
}
