using MVCDemo03.Entities;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Interfeses
{
    public interface IMembershipRepository:IGenericRepository<Membership> 
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> exe , CancellationToken ct = default);
        Task<IEnumerable<Membership>> GetAllMembershipWithMemberAndPlan( Expression<Func<Membership, bool>>?exp = null ,CancellationToken ct = default);
        Task<DateTime?> GetLeastEndDateAsync(int MemberId, DateTime Now, CancellationToken ct);
    }
}
