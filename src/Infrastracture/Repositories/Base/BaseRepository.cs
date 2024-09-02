
using Domain.Repositories.Base;
using Persistence.Context;

namespace Infrastracture.Repositories.Base
{
    public class BaseRepository<T, S> : IBaseRepository<T, S> where T : class where S : notnull
    {
        protected readonly ApplicationDbContext _applicationDbContext;
        public BaseRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public async void Add(T entity, CancellationToken cancellation = default)
        {
            await _applicationDbContext.Set<T>().AddAsync(entity, cancellation);
        }

        public void DeleteById(T entity, CancellationToken cancellation = default)
        {
            _applicationDbContext.Set<T>().Remove(entity);

        }

        public async Task<T?> GetByIdAsync(S id, CancellationToken cancellation = default)
        {
            return await _applicationDbContext.Set<T>().FindAsync(id, cancellation);
        }

        public void Update(T entity, CancellationToken cancellation = default)
        {
            _applicationDbContext.Set<T>().Update(entity);
        }
    }
}
