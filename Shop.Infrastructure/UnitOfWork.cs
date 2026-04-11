using Shop.Core.Interfaces;
using Shop.Core.Interfaces.IRepositories;
using Shop.Infrastructure.Data;

namespace Shop.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly StoreContext _context;
    public IUserRepository Users { get; }

    public UnitOfWork(StoreContext context, IUserRepository users)
    {
        _context = context;
        Users = users;
    }

    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }
}