using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels;

namespace GymManagementSystem.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Entity -> ViewModels (Index / Details)
        CreateMap<Member, MemberViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()));

        CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
            .ForMember(d => d.Address, o => o.MapFrom(s => s.Address.BuildingNumber + " - " + s.Address.Street + " - " + s.Address.City))
            // membership fields are filled by MemberService
            .ForMember(d => d.MembershipStatus, o => o.Ignore())
            .ForMember(d => d.PlanName, o => o.Ignore())
            .ForMember(d => d.MembershipStartDate, o => o.Ignore())
            .ForMember(d => d.MembershipEndDate, o => o.Ignore());

        // Create: flat form -> entity with an owned Address
        CreateMap<CreateMemberViewModel, Member>()
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber!.Value,
                Street = s.Street,
                City = s.City
            }));

        // Edit form: entity -> form
        CreateMap<Member, UpdateMemberViewModel>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

        // Update: copy ONTO the loaded entity (Map(source, destination))
        CreateMap<UpdateMemberViewModel, Member>()
            .ForMember(d => d.Name, o => o.Ignore())
            .ForMember(d => d.Address, o => o.Ignore())
            .AfterMap((s, d) =>
            {
                d.Address.BuildingNumber = s.BuildingNumber!.Value;
                d.Address.Street = s.Street;
                d.Address.City = s.City;
            });
    }
}
