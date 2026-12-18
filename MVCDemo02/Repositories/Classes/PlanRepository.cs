using Microsoft.EntityFrameworkCore;
using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Classes
{
    public class PlanRepository :GenericRepository<Plan>, IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        //private readonly GymDbContext _dbContext= new GymDbContext();
        public PlanRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        

        public async Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ?
                await _dbContext.Plans.AsNoTracking().ToListAsync(ct) :
             await _dbContext.Plans.AsNoTracking().Where(exp).ToListAsync(ct);

            
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync(new object[] { id }, cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine($"{ex}");
                return 0;
            }
        }
    }
}
