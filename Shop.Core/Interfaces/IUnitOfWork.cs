
using Shop.Core.Interfaces.IRepositories;

namespace Shop.Core.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        IMerchantRepository Merchants { get; }

        ICompanyRepository Companies { get; }

        IMerchantApplicationRepository MerchantApplications { get; }

        ICompanyTypeRepository CompanyTypes { get; }
        Task<int> CompleteAsync();
    }
}
