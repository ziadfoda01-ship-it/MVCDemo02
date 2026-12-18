using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;

namespace MVCDemo03.Repositories.Classes
{
    public class SessionReposirory:GenericRepository<Session>,ISessionRepository
    {
        private readonly GymDbContext dbcontext;
        public SessionReposirory(GymDbContext dbContext):base(dbContext)

        {
            this. dbcontext = dbContext;
        }
    }
}
