using Domain.Entities;
using Domain.Repositories;
using Infrastracture.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Infrastracture.Repositories
{
    public class UserDeviceRepository : BaseRepository<UserDevice, Guid>, IUserDeviceRepository
    {
        public UserDeviceRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public async Task<bool> DeleteByToken(string token)
        {
            UserDevice? userDevice = await GetByTokenAsync(token);
            if (userDevice == null)
            {
                return false;
            }
            try
            {
                _applicationDbContext.UserDevices.Remove(userDevice);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }

            return true;
        }

        public async Task<UserDevice?> GetByTokenAsync(string token, CancellationToken cancellationToken = default)
        {
            return await _applicationDbContext.Set<UserDevice>().FirstOrDefaultAsync(n => n.FCMToken == token, cancellationToken);
        }

        public async Task<List<UserDevice>?> GetByUserId(Guid userID, CancellationToken cancellationToken = default)
        {
            return _applicationDbContext.Set<UserDevice>().Where(n => n.UserID == userID).ToList();
        }
    }
}
