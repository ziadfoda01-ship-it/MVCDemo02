using MVCDemo03.Entities;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Interfeses
{
    public interface IPlanRepository : IGenericRepository<Plan>

    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>> exp, CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
