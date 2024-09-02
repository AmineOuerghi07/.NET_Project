using Domain.Entities;
using Domain.Repositories.Base;

namespace Domain.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }

        Task CompleteAsync(); // for the informations of the number of affected rows 

    }
}
