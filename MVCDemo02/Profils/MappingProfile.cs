using AutoMapper;
using MVCDemo03.Entities;
using MVCDemo03.ViewModels.Members;

namespace MVCDemo03.Profils
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
                {
                   // CreateMap<Member, MemberViewModel>();
                   MemberMaping();
        }
        private void MemberMaping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D=>D.Gender , opt=>opt .MapFrom(s=>s.Gender.ToString()));

        }
    }
}
