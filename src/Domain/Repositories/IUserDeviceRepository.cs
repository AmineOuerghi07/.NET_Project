using Domain.Entities;
using Domain.Repositories.Base;

namespace Domain.Repositories
{
    public interface IUserDeviceRepository : IBaseRepository<UserDevice, Guid>
    {
        Task<UserDevice?> GetByTokenAsync(string token, CancellationToken cancellationToken = default);

        Task<List<UserDevice>?> GetByUserId(Guid userID, CancellationToken cancellationToken = default);

        Task<bool> DeleteByToken(string token);
    }
}
