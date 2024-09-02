
namespace Domain.Repositories.Base
{
    public interface IBaseRepository<T,S>

    {
        Task<T?> GetByIdAsync(S id ,CancellationToken cancellation=default);
        void Update(T entity, CancellationToken cancellation = default);
        void DeleteById(T entity,CancellationToken cancellation = default );
        void Add(T entity, CancellationToken cancellation = default);
    }
}
