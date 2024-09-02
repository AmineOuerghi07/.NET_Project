
using Domain.Entities;
using Domain.Repositories;
using Domain.Repositories.Base;
using Domain.ValueObjects;
using Infrastracture.Repositories.Base;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Infrastracture.Repositories
{
    public class UserRepository : BaseRepository<User, Guid>, IUserRepository
    {
        public UserRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public async Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default)
        {
         return   await _applicationDbContext.Set<User>()
                       .FirstOrDefaultAsync(user => user.Email.Value == email.Value, cancellationToken);
        }

        public async Task<bool> IsEmailUniqueAsync(Email email, CancellationToken cancellationToken = default)
        {
            return !await _applicationDbContext.Set<User>().AnyAsync(u => u.Email.Value == email.Value , cancellationToken);
                
        }
    }
}
