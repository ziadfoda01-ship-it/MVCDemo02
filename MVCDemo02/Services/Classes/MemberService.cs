using AutoMapper;
using MVCDemo03.Entities;
using MVCDemo03.Repositories.Classes;
using MVCDemo03.Repositories.Interfeses;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Members;

namespace MVCDemo03.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IMapper mapper;
        private readonly IMembershipRepository membershipRepo;

        public MemberService(IGenericRepository<Member> memberRepository,IMapper mapper,IMembershipRepository membershipRepo)
        {
           _memberRepository = memberRepository;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
        }


        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        { 
           var members = await _memberRepository.GetAllAsync(ct);

           var MemberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);
            return MemberVM;
        }
        public async Task<bool?> AddAsync(CreateMemberViewModel createMember, CancellationToken ct)
        {
            // Chack Email,Phone 
            if (await _memberRepository.CheckAnyAsync(m => m.Email == createMember.Email)) return false;
            if (await _memberRepository.CheckAnyAsync(m => m.Phone == createMember.Phone)) return false;
           var Member = mapper.Map<Member>(createMember);
            var result =await _memberRepository.AddAsync(Member, ct)>0;
            return result;

        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default)
        {
            var Member = await _memberRepository.GetFirstOrDefaultAsync(m => m.Id == id, ct);
            if (Member is null ) return null;
            // => member =>updateMemberViewModel
            var MemberVM = mapper.Map<UpdateMemberViewModel>(Member);
            return MemberVM;
        }

        public async Task<bool> UpdateMemberAsync(int id,UpdateMemberViewModel updateMember , CancellationToken ct)
        {
            var member = await _memberRepository.GetFirstOrDefaultAsync(m=>m.Id == id);
            if (member is null)return false;
            // Implement the update logic here
            if (await _memberRepository.CheckAnyAsync(m => m.Email == updateMember.Email && m.Id != id)) return false;
            if (await _memberRepository.CheckAnyAsync(m => m.Phone == updateMember.Phone && m.Id != id)) return false;
            // Update the member properties
            // => updateMember => member
            mapper.Map(updateMember, member);
            return await _memberRepository.UpdateAsync(member,ct ) > 0;

        }

        public async Task<MemberDetailsViewModel> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, ct);
                if (member is null) return null;
            //Member => MemberDetailsViewModel 
            var MemberVM = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DatfBirth = member.DateOfBirth.ToString(),
                Address =$" {member.Address.BuildingNumber}-{member.Address.Street}- {member.Address.City}"
            };
            return MemberVM;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
          var DeleteMember = await _memberRepository.GetFirstOrDefaultAsync(m => m.Id == id, ct);
            if (DeleteMember is null) return false;
            var flag = await membershipRepo.AnyAsync(m=>m.Id==id && m.EndDate > DateTime.Now ,ct);
            if (flag) return false;
            return await _memberRepository.DeleteAsync(DeleteMember, ct) > 0;
        }
    }
}
