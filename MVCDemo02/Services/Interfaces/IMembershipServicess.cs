using GymManagement.ViewModels.Memberships;

namespace MVCDemo03.Services.Interfaces
{
    public interface IMembershipServicess
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetAllPlanAsync(CancellationToken ct = default);
        Task<bool> CreatMembership(CreateMemberShipViewModel createMembership , CancellationToken ct);
        Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct);
    }
}
