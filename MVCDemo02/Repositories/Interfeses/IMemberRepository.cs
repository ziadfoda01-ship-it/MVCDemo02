using MVCDemo03.Entities;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Interfeses
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct =default);
        Task<Member?> GetByIdAsync(int id , CancellationToken ct = default);
        Task<int> AddAsync(Member member, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);
        Task<bool> CheckAnyAsync(Expression<Func<Member, bool>> exp, CancellationToken ct= default);
        Task<Member?> GetFirstOrDefaultAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default);
    }
}
