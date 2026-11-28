using ClaimsModule.Application.Claims.Commands.CreateClaim;
using ClaimsModule.Application.Claims.Mapping;
using ClaimsModule.Application.Claims.Services;
using ClaimsModule.Application.Documents.Services;
using ClaimsModule.Application.Reserves.Services;
using ClaimsModule.Application.Security;
using ClaimsModule.Application.Validation;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ClaimsModule.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddClaimsApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ReserveWriter>();
        services.AddScoped<ReserveReplays>();
        services.AddScoped<ClaimMutationReplays>();
        services.AddScoped<ClaimIntake>();
        services.AddScoped<DocumentLinks>();
        services.AddScoped<BackgroundTenant>();
        services.AddMediatR(options =>
        {
            options.RegisterServicesFromAssemblyContaining<CreateClaimCommand>();
            options.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssemblyContaining<CreateClaimValidator>(includeInternalTypes: true);
        services.AddAutoMapper(_ => { }, typeof(ClaimMappingProfile));
        return services;
    }
}
