
using Shop.Core.Interfaces.IRepositories;

namespace Shop.Core.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        Task<int> CompleteAsync();
    }
}
