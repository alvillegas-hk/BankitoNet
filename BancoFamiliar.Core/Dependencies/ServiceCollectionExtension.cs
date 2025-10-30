using BancoFamiliar.Commons.Interfaces.IRepository;
using BancoFamiliar.Commons.Interfaces.IServices;
using BancoFamiliar.Core.Repository;
using BancoFamiliar.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BancoFamiliar.Core.Dependencies;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCoreServices(this IServiceCollection services)
    {
        services.AddScoped<IOnboardingService, OnboardingService>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPersonRepository, PersonRepository>();
        services.AddScoped<IFamilyGroupRepository, FamilyGroupRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
