using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IRepositories;
using Shop.Infrastructure.Data;

namespace Shop.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly ShopContext _context;
    public IUserRepository Users { get; }
    public IMerchantRepository Merchants { get; }
    public ICompanyRepository Companies { get; }

    public IMerchantApplicationRepository MerchantApplications { get; }

    public ICompanyTypeRepository CompanyTypes { get; } 

    public UnitOfWork(ShopContext context,
        IUserRepository users,
        IMerchantRepository merchants,
        ICompanyRepository companies,
        IMerchantApplicationRepository merchantApplications,
        ICompanyTypeRepository companyTypes)
    {
        _context = context;
        Users = users;
        Merchants = merchants;
        Companies = companies;
        MerchantApplications = merchantApplications;
        CompanyTypes = companyTypes;
    }

    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }
}