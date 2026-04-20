
using Shop.Core.Entities;

namespace Shop.Core.Interfaces.IServices
{
    public interface ICompanyTypeService
    {
        public Task<CompanyType?> GetByIdAsync(int companyTypeId);

        public Task<string> GetTypeNameByIdAsync(int companyTypeId);

        public Task<IReadOnlyCollection<CompanyType>> GetAllAsync();
    }
}
