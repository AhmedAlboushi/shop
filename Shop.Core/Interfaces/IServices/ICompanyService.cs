

using Shop.Core.Dtos.Company;
using Shop.Core.Entities;

namespace Shop.Core.Interfaces.IServices
{
    public interface ICompanyService
    {
        Task<CompanyDto?> GetByIdAsync(int companyId);
        Task<IReadOnlyList<CompanyDto>> GetAllAsync(int page, int pageSize);

        Task<CompanyDto?> GetByCompanyNameAsync(string companyName);

        Task<CompanyDto?> GetByMerchantIdAsync(int merchantId);

        Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto companyDto);
        Task UpdateCompanyAsync(int userId, int companyId, UpdateCompanyDto companyDto);


    }
}
