using BancoFamiliar.Commons.Models;
using AutoMapper;
using BancoFamiliar.Commons.Request;

namespace BancoFamiliar.Core.Mapping;


public class OnboardingServiceMapping : Profile
{
    public OnboardingServiceMapping()
    {

        // ==== Tus mapeos existentes ====
        CreateMap<UserInRequest, User>()
            .ForMember(d => d.Id,           o => o.MapFrom(_ => Ulid.NewUlid()))
            .ForMember(d => d.IsActive,     o => o.MapFrom(_ => false))
            .ForMember(d => d.UserName,     o => o.MapFrom(s => s.UserName))
            .ForMember(d => d.PasswordHash, o => o.Ignore());

        CreateMap<PersonInRequest, Person>()
            .ForMember(d => d.Id,        o => o.MapFrom(_ => Ulid.NewUlid()))
            .ForMember(d => d.FullName,  o => o.MapFrom(s => $"{s.FirstName} {s.LastName}".Trim()))
            .ForMember(d => d.Dni,       o => o.MapFrom(s => s.DocumentNumber))
            .ForMember(d => d.BirthDate, o => o.MapFrom(s => s.BirthDate)); // DateOnly? -> DateOnly?

        CreateMap<FamilyGroupInRequest, FamilyGroup>()
            .ForMember(d => d.Id,        o => o.MapFrom(src => string.IsNullOrEmpty(src.Id) ? Ulid.NewUlid() : Ulid.Parse(src.Id!)))
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow));
    }
}