using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IRepositories;
using Shop.Infrastructure.Data;

namespace Shop.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly StoreContext _context;
    public IUserRepository Users { get; }
    public IMerchantRepository Merchants { get; }


    public UnitOfWork(StoreContext context, IUserRepository users, IMerchantRepository merchants)
    {
        _context = context;
        Users = users;
        Merchants = merchants;
    }

    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }
}