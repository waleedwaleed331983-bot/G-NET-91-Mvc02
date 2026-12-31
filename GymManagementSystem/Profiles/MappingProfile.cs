using AutoMapper;
using GymManagementSystem.Entities; 
using GymManagementSystem.ViewModels.Member;
using GymManagementSystem.ViewModels.MemberShip;
using GymManagementSystem.ViewModels.Plan;
using GymManagementSystem.ViewModels.Session;
using GymManagementSystem.ViewModels.Trainer;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Member, MemberViewModel>();
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.MemberShips.Select(ms=>ms.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MemberShipStatus, opt => opt.MapFrom(src => src.MemberShips.First().StartDate >= DateTime.UtcNow ? "Upcoming" : "Active"))
                .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.PlaMemberShipStartDate, opt => opt.MapFrom(src => src.MemberShips.First().StartDate.ToString()))
                .ForMember(dest => dest.PlaMemberShipEndDate, opt => opt.MapFrom(src => src.MemberShips.First().EndDate.ToString()));
            CreateMap<Plan, PlanViewModel>();
            CreateMap<Plan, PlanUpdatedViewModel>();
            CreateMap<PlanUpdatedViewModel, Plan>().ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<CreateMemberViewModel, Member>().ForMember(dest => dest.Photo, opt => opt.Ignore())
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                City = src.City,
                BuildingNumber = src.BuildingNumber,
                Street = src.Street
            }));
            CreateMap<Member, UpdateMemberViewModel>();
            CreateMap<UpdateMemberViewModel, Member>();
            CreateMap<Member, MemberDetailsViewModel>();
            CreateMap<Trainer, TrainerViewModel>().ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));
            CreateMap<Trainer, TrainerDetailsViewModel>().IncludeBase<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.DateOfBirth.ToString("yyyy-MM-dd")));
            CreateMap<CreateTrainerViewModel, Trainer>().ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => DateTime.Now));
            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name));

            CreateMap<UpdateTrainerViewModel, Trainer>().ForPath(dest => dest.Address.BuildingNumber, opt => opt.MapFrom(src => src.BuildingNumber))
                .ForPath(dest => dest.Address.Street, opt => opt.MapFrom(src => src.Street))
                .ForPath(dest => dest.Address.City, opt => opt.MapFrom(src => src.City));
            CreateMap<MemberShip, MemberShipViewModel>()
            .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
            .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name));
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name));
            CreateMap<Session, SessionDetailsViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Description));
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<UpdateSessionViewModel, Session>()
                .ForMember(dest => dest.Trainer, opt => opt.Ignore())
                .ForMember(dest => dest.Capacity, opt => opt.Ignore());

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
    }
}