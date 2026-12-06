
using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModel.Member;
using GymManagementSystem.ViewModel.Trainer;
using GymManagementSystem.Views.Member;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapTrainer();
        }

        private void MapMember()
        {
            // Member -> MemberViewModel
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src =>
                        src.Gender.ToString()));

            // Member -> MemberDetailsViewModel
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src =>
                        $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))

                .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src =>
                        src.MemberShips.Select(ms => ms.Plan.Name)
                            .FirstOrDefault()))

                .ForMember(dest => dest.MembershipStartDate,
                    opt => opt.MapFrom(src =>
                        src.MemberShips.Any()
                            ? src.MemberShips.First().StartDate.ToShortDateString()
                            : null))

                .ForMember(dest => dest.MembershipEndDate,
                    opt => opt.MapFrom(src =>
                        src.MemberShips.Any()
                            ? src.MemberShips.First().EndDate.ToShortDateString()
                            : null))

                .ForMember(dest => dest.MembershipStatus,
                    opt => opt.Ignore());

            // CreateMemberViewModel -> Member
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => new Address
                    {
                        BuildingNumber = src.BuildingNumber,
                        City = src.City,
                        Street = src.Street
                    }));
        }
        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Specialty,
                    opt => opt.MapFrom(src => src.Specialty.ToString()))
                .ForMember(dest => dest.HireDate,
                    opt => opt.MapFrom(src =>
                        src.HireDate.ToString("dd/MM/yyyy")));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .IncludeBase<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.DateOfBirth,
                    opt => opt.MapFrom(src =>
                        src.DateOfBirth.ToString("dd/MM/yyyy")))
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src =>
                        $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));
        }
    }
}
