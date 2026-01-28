using Catalogue.Domain.Entities.Users;
using Catalogue.Domain.Interfaces.Repositories;
using Catalogue.Infrastructure.Persistence.Context;
using Catalogue.Infrastructure.Persistence.Repositories.Common;

namespace Catalogue.Infrastructure.Persistence.Repositories.Users;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext dbContext) : base(dbContext){}
}