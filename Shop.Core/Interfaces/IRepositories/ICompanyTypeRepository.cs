using Shop.Core.Entities;

namespace Shop.Core.Interfaces.IRepositories
{
    public interface ICompanyTypeRepository
    {
        public Task<CompanyType?> GetByIdAsync(int companyTypeId);

        public Task<IReadOnlyCollection<CompanyType>> GetAllAsync();

    }
}
