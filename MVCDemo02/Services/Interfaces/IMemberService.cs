using MVCDemo03.Repositories.Classes;
using MVCDemo03.ViewModels.Members;

namespace MVCDemo03.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct=default);
        Task<bool?> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetDetailsAsync(int id, CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct= default);
        Task<bool> UpdateMemberAsync(int id,UpdateMemberViewModel updateMember , CancellationToken ct = default );
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
    }
}   
