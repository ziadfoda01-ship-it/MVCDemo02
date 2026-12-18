using AutoMapper;
using GymManagement.ViewModels.Memberships;
using GymManagement.ViewModels.SessionViewModels;
using MVCDemo03.Entities;
using MVCDemo03.ViewModels.Members;
using MVCDemo03.ViewModels.Trainers;

namespace MVCDemo03.Profils
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // CreateMap<Member, MemberViewModel>();
            MemberMaping();
            MembersipeMaping();
            SessionMaping();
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
            //CreateMap TrainerViewModel=> Trainer 
            CreateMap<Trainer, TrainerViewModel>()
       .ForMember(d => d.Address, opt => opt.MapFrom(s =>
           $"{s.Address.BuildingNumber}, {s.Address.Street}, {s.Address.City}"))
       .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender.ToString()))
       .ForMember(d => d.Specialties, opt => opt.MapFrom(s => s.Specialties.ToString()))
       .ForMember(d => d.DateOfBirth, opt => opt.MapFrom(s => s.DateOfBirth.ToString()));
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(d => d.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));
            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(d => d.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));
            CreateMap<Trainer, TrainerToUpdateViewModel>()
    .ForMember(d => d.BuildingNumber,
        o => o.MapFrom(s => s.Address.BuildingNumber))
    .ForMember(d => d.City,
        o => o.MapFrom(s => s.Address.City))
    .ForMember(d => d.Street,
        o => o.MapFrom(s => s.Address.Street));

            
        }
        private void MembersipeMaping()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(m=>m.MemberName , opt=> opt.MapFrom(s=>s.Member.Name))
                .ForMember(d => d.PlanName, opt => opt.MapFrom(s => s.Plan.Name));
            CreateMap<MemberSelectListViewModel, Member>();
            CreateMap<PlanSelectListViewModel, Plan>();
            CreateMap<Plan, PlanSelectListViewModel>();
            CreateMap<PlanSelectListViewModel, Plan>();
            CreateMap<Member, MemberSelectListViewModel>();

        }
        private void SessionMaping()
        {
            CreateMap<Session, SessionViewModel>();
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<UpdateSessionViewModel, Session>();
        }
    }
}
