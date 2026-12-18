using Microsoft.EntityFrameworkCore;
using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Classes
{
    public class MembershipRepository:  GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext):base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public Task<bool> AnyAsync(Expression<Func<Membership, bool>> exe, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipWithMemberAndPlan(Expression<Func<Membership, bool>>? exp, CancellationToken ct = default)
        {
            return exp is null ?
                   await dbContext.Memberships.Include(m => m.Member).Include(x => x.Plan).ToListAsync(ct)
                  :await dbContext.Memberships.Include(m => m.Member).Include(x => x.Plan).Where(exp).ToListAsync(ct); 
        }
        public async Task<DateTime?> GetLeastEndDateAsync(int MemberId, DateTime Now, CancellationToken ct)
        {
            return await dbContext.Memberships.Where(M => M.MemberId == MemberId && DateTime.Now > Now).MaxAsync(M =>(DateTime?) M.EndDate, ct);
        }

  

        
    }
}
