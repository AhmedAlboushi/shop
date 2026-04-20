

using Shop.Core.Entities;

namespace Shop.Core.Interfaces.IRepositories
{
    public interface ICompanyRepository
    {
        Task<Company?> GetByIdAsync(int companyId);
        Task<IReadOnlyList<Company>> GetAllAsync(int page, int pageSize);
        Task AddAsync(Company company);
        void Update(Company company);

        Task<Company?> GetByCompanyNameAsync(string companyName);

        Task<Company?> GetByMerchantIdAsync(int merchantId);

        Task<bool> DoesCompanyExistAsync(int companyId);

        Task<bool> DoesCompanyNameExistAsync(string companyName);
        Task<bool> DoesMerchantHaveCompanyAsync(int merchantId);
    }
}
