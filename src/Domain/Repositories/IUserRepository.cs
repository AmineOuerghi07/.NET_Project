using Domain.Entities;
using Domain.Repositories.Base;
using Domain.ValueObjects;


namespace Domain.Repositories
{
    public interface IUserRepository:IBaseRepository<User,Guid>
    {

        Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);

        Task<bool> IsEmailUniqueAsync(Email email, CancellationToken cancellationToken = default);

    }
}
