using Shop.Infrastructure.Data;

namespace Shop.Infrastructure.Repositories.Abstractions
{
   public abstract class BaseRepository<T> where T : class
    {

        protected readonly StoreContext _context;


        protected BaseRepository(StoreContext context)
        {
            _context = context;
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }

        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }


        public abstract Task<IReadOnlyList<T>> GetAllAsync();


    }
}
