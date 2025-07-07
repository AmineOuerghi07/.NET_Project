using Domain.Repositories;
using Infrastracture.Repositories;
using Persistence.Context;

namespace Infrastracture
{
    public class UnitOfWork : IUnitOfWork
    {

        protected readonly ApplicationDbContext _applicationDbContext;
        public UnitOfWork(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
            Users = new UserRepository(applicationDbContext);
            UserDevices = new UserDeviceRepository(applicationDbContext);
        }
        public IUserRepository Users { get; private set; }

        public IUserDeviceRepository UserDevices { get; private set; }

        public async Task CompleteAsync()
        {
            await _applicationDbContext.SaveChangesAsync();
        }

        public void Dispose()
        {
            _applicationDbContext.Dispose();
        }

        /*in the controller we will inject the IUnitOfWork insted of the repositories */
    }
}
