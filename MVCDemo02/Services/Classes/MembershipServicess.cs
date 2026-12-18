using AutoMapper;
using GymManagement.ViewModels.Memberships;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Interfeses;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Members;

namespace MVCDemo03.Services.Classes
{
    public class MembershipServicess : IMembershipServicess
    {
        private readonly IMembershipRepository membershipRepo;
        private readonly IGenericRepository<Member> member;
        private readonly IPlanRepository planRepo;
        private readonly IMapper mapper;

        public MembershipServicess(IMembershipRepository membershipRepo
                                  ,IPlanRepository planRepo,IGenericRepository<Member> memberRepo, IMapper mapper )
                {
            this.membershipRepo = membershipRepo;
            this.planRepo = planRepo;
            this.member = memberRepo;
            this.mapper = mapper;
        }


        public async Task<IEnumerable<MembershipViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var membersipe = await membershipRepo.GetAllMembershipWithMemberAndPlan(ct: ct);
            var membershipVM = mapper.Map<IEnumerable<MembershipViewModel>>(membersipe);

            return membershipVM;
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plan = await planRepo.GetAllAsync(p=>p.IsActive == true , ct);
            // Member => PlanSelectListViewModel
            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plan);

        }

        async Task<IEnumerable<MemberSelectListViewModel>> IMembershipServicess.GetAllMembersAsync(CancellationToken ct)
        {
            var Member = await member.GetAllAsync(ct);
            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(Member);
        }
        public async Task<bool> CreatMembership(CreateMemberShipViewModel createMembership, CancellationToken ct)
        {
            if (!await member.CheckAnyAsync(m => m.Id == createMembership.MemberId, ct)) return false;
            var plan = await planRepo.GetPlanByIdAsync(createMembership.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;
            var startDate = createMembership.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Now.Date) return false;
            var lateastEndDate = await membershipRepo.GetLeastEndDateAsync(createMembership.MemberId, DateTime.Now,ct);
            if (lateastEndDate.HasValue && startDate <= lateastEndDate.Value) return false;
            var membership = new Membership()
            {
                MemberId = createMembership.MemberId,
                PlanId = createMembership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await membershipRepo.AddAsync(membership, ct) > 0;


        }

        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct)
        {
            var membership = await membershipRepo.GetFirstOrDefaultAsync(
        m => m.Id == membershipId, ct);

            if (membership is null) return false;

            var now = DateTime.Now;

            if (membership.StartDate > now)
                return await membershipRepo.DeleteAsync(membership, ct) > 0;

            if (membership.EndDate <= now)
                return false;

            membership.EndDate = now;
            membership.UpdatedAt = now;

            return await membershipRepo.UpdatetoAsync(ct) > 0;
        }
    }
}
