using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.MembershipViewModels;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.ViewModels.TrainerViewModels;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {


            CreateMap<Member, MemberViewModel>();

            CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender.ToString()))

            .ForMember(dest => dest.DateOfBirth,
                opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))

            .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuldingNumber}-{src.Address.Street}"))

            .ForMember(dest => dest.PlanName,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))

            .ForMember(dest => dest.MembershipStartDate,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))

            .ForMember(dest => dest.MembershipEndDate,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))

            .ForMember(dest => dest.MembershipStatus,
                opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().Status : null));



            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => new Address()
                    {
                        BuldingNumber = src.BuildingNumber,
                        City = src.City,
                        Street = src.Street
                    }));


            CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuldingNumber))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));


            CreateMap<UpdateMemberViewModel, Member>()
            .AfterMap((src, dest) =>
            {
                dest.Address.BuldingNumber = src.BuildingNumber;
                dest.Address.City = src.City;
                dest.Address.Street = src.Street;

            });


            CreateMap<Trainer, TrainerViewModel>()
            .ForMember(dest => dest.Address,
             opt => opt.MapFrom(src =>
             $"{src.Address.BuldingNumber}-{src.Address.Street}, {src.Address.City}"));



            CreateMap<Trainer, TrainerDetailsViewModel>()
          .IncludeBase<Trainer, TrainerViewModel>()
          .ForMember(dest => dest.Gender,
              opt => opt.MapFrom(src => src.Gender.ToString()))
          .ForMember(dest => dest.DateOfBirth,
              opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()));


            CreateMap<CreateTrainerViewModel, Trainer>()
         .ForMember(dest => dest.Address,
             opt => opt.MapFrom(src => new Address()
             {
                 BuldingNumber = src.BuildingNumber,
                 City = src.City,
                 Street = src.Street
             }));


            CreateMap<Trainer, TrainerToUpdateViewModel>()
            .ForMember(dest => dest.BuildingNumber,
                opt => opt.MapFrom(src => src.Address.BuldingNumber))
            .ForMember(dest => dest.Street,
                opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.City,
                opt => opt.MapFrom(src => src.Address.City));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
            .ForMember(dest => dest.Name, opt => opt.Ignore())
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
            {
                BuldingNumber = src.BuildingNumber,
                Street = src.Street,
                City = src.City
            }));


           CreateMap<Membership, MembershipViewModel>();

            CreateMap<Member, MemberSelectListViewModel>();

           CreateMap<Plan, PlanSelectListViewModel>();
        }
    }
}
