using MVCDemo03.Entities;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Interfeses
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default);
        Task<int> UpdatetoAsync( CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
        Task<bool> CheckAnyAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default);
        Task<TEntity?> GetFirstOrDefaultAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default);
        Task<int> CountAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct);
    }
}
