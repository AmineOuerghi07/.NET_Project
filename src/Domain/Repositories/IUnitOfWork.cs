namespace Domain.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }

        IUserDeviceRepository UserDevices { get; }

        Task CompleteAsync(); // for the informations of the number of affected rows 

    }
}
