using MVCDemo03.Entities;
using MVCDemo03.Repositories.Classes;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Interfeses
{
    public interface ITrainerRepositories :IGenericRepository<Trainer>
    {
        Task<IEnumerable<Trainer>> GetTrainerAsync(CancellationToken ct);
        Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct);
        Task<int> AddTrainerAsync(Trainer trainer, CancellationToken ct);
         Task<bool> CheckAnyAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct);
        Task<int> UpdateAsync(CancellationToken ct);
        Task<int> DeleteAsync(Trainer trainer, CancellationToken ct= default);
        Task<Trainer?> GetFirstOrDefaultAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);




    }
}
