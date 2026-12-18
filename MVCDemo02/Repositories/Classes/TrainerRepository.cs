using Microsoft.EntityFrameworkCore;
using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Classes
{
    
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepositories 
    {
        private readonly GymDbContext dbcontext;

        public TrainerRepository(GymDbContext dbcontext ) :base(dbcontext)
                {
            this.dbcontext = dbcontext;
        }

        #region Add Trainer
        public async Task<int> AddTrainerAsync(Trainer trainer, CancellationToken ct)
        {
            await dbcontext.Trainers.AddAsync(trainer, ct);
            return await SaveAsync(ct);
        } 
        #endregion

        public async Task<bool> CheckAnyAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct)
        {
            return await dbcontext.Trainers.AnyAsync(exp, ct);
        }

        public Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
          dbcontext.Trainers.Remove(trainer);
            return SaveAsync(ct);
        }

        public Task<Trainer?> GetFirstOrDefaultAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default)
        {
            return dbcontext.Trainers.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<IEnumerable<Trainer>> GetTrainerAsync(CancellationToken ct)
        {
            return await dbcontext.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct)
        {
         return dbcontext.Trainers.FirstOrDefaultAsync(t => t.Id == id, ct);
        }

        public Task<int> UpdateAsync(CancellationToken ct)
        {
            return SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {

            return await dbcontext.SaveChangesAsync(ct);
        }
    }
}
