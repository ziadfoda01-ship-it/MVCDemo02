using GymManagement.ViewModels;
using MVCDemo03.Repositories.Interfeses;

namespace MVCDemo03.ViewModels.Analytical
{
    public class AnalyticalServisc : IAnalyticalServicess
    {
        private readonly IMemberRepository memberRepo;
        private readonly ISessionRepository sessionRepo;
        private readonly IPlanRepository planRepo;
        private readonly ITrainerRepositories trainerRepo;
        private readonly IMembershipRepository membershipRepo;

        public AnalyticalServisc(IMemberRepository memberRepo, ISessionRepository sessionRepo, 
                                 IPlanRepository planRepo, ITrainerRepositories TrainerRepo,IMembershipRepository membershipRepo)
                {
            this.memberRepo = memberRepo;
            this.sessionRepo = sessionRepo;
            this.planRepo = planRepo;
            trainerRepo = TrainerRepo;
            this.membershipRepo = membershipRepo;
        }
        public async Task<AnalyticsViewModel> analyticsView(CancellationToken ct)
        {
            var now = DateTime.Now;
            var PlanInActive = await planRepo.GetAllAsync(p => p.IsActive, ct);
            return new AnalyticsViewModel
            {
                TotalMembers = await memberRepo.CountAsync(null, ct),
                TotalTrainers = await trainerRepo.CountAsync(null, ct),
                ActiveMembers = await memberRepo.CountAsync(m => m.MemberSubscriptions.Any(S => S.StartDate <= DateTime.Now && S.EndDate > DateTime.Now), ct),
                UpcomingSessions = await sessionRepo.CountAsync(S => S.StartDate > now, ct),
                OngoingSessions = await sessionRepo.CountAsync(S => S.StartDate <= now && S.EndDate > now, ct),
                CompletedSessions = await sessionRepo.CountAsync(S => S.EndDate <= now, ct),
                ActivePlans = PlanInActive.Count()






            };
        }
    }
}
