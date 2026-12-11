using AutoMapper;
using MVCDemo03.Entities;
using MVCDemo03.ViewModels.Members;

namespace MVCDemo03.Profils
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // CreateMap<Member, MemberViewModel>();
            MemberMaping();
        }
        private void MemberMaping()
        {
            CreateMap<CreateMemberViewModel, Member>()
    .ForMember(d => d.Address, opt => opt.MapFrom(src => new Address
    {
        City = src.City,
        BuildingNumber = src.BuildingNumber,
        Street = src.Street
    }))
    .ForMember(d => d.DateOfBirth,
        opt => opt.MapFrom(src => DateOnly.FromDateTime(src.DateOfBirth)));
            CreateMap<Member, MemberViewModel>()
    .ForMember(dest => dest.Gender,
        opt => opt.MapFrom(src => src.Gender.ToString()));
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(d => d.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(d => d.Street, opt => opt.MapFrom(src => src.Address.Street));
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(d => d.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {

                    {
                        D.Address.BuildingNumber = S.BuildingNumber;
                        D.Address.City = S.City;
                        D.Address.Street = S.Street;
                        D.UpdatedAt = DateTime.Now;
                    }
                });


        }
    }
}
