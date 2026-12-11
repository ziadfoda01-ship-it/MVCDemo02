using Microsoft.EntityFrameworkCore;
using MVCDemo03.Contexts;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using System.Linq.Expressions;

namespace MVCDemo03.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
             dbContext.Members.Add(member);  
            return await SaveAsync(ct);// Save changes
             
        }

        public async Task<bool> CheckAnyAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Members.AnyAsync(exp, ct);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            dbContext.Members.Remove(member);
            return await SaveAsync(ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Members.FindAsync(id,ct);
          
        }

        public Task<Member?> GetFirstOrDefaultAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
         return dbContext.Members.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
         return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync (CancellationToken ct)
        {

            return await dbContext.SaveChangesAsync(ct);
        }
    }
}
