using AutoMapper;
using MVCDemo03.Repositories.Interfeses;
using MVCDemo03.Services.Interfaces;
using MVCDemo03.ViewModels.Members;

namespace MVCDemo03.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper mapper;

        public MemberService(IMemberRepository memberRepository,IMapper mapper)
        {
           _memberRepository = memberRepository;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        { 
           var members = await _memberRepository.GetAllAsync(ct);

           var MemberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);
            return MemberVM;
        }
    }
}
