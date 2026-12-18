using Microsoft.EntityFrameworkCore;
using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Classes
{
    
    public class GenericRepository<TEntity> :IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext dbContext;
        public GenericRepository(GymDbContext dbContext)
                {
                    this.dbContext = dbContext;
                }

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            await dbContext.Set<TEntity>().AddAsync(entity, ct);
            return await SaveAsync(ct);
        }

        public async Task<bool> CheckAnyAsync(System.Linq.Expressions.Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AnyAsync(exp, ct);
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct)
        {
            return exp is null ? await dbContext.Set<TEntity>().CountAsync(ct) :

                await dbContext.Set<TEntity>().CountAsync(exp,ct);

        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Set<TEntity>().Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
           return await dbContext.Set<TEntity>().FindAsync(id, ct);
        }

        public async Task<TEntity?> GetFirstOrDefaultAsync(System.Linq.Expressions.Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FirstOrDefaultAsync(exp, ct);
        }
            

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            return await SaveAsync(ct);
            
        }

        public async Task<int> UpdatetoAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
          try
            {
            return await dbContext.SaveChangesAsync(ct);

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
