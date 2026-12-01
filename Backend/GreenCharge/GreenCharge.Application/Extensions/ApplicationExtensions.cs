using FluentValidation;
using GreenCharge.Application.Behaviors;
using GreenCharge.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GreenCharge.Application.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(ApplicationExtensions).Assembly;

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<EnergyMixService>();
        services.AddSingleton<ChargingWindowService>();
        services.AddSingleton<DailyBookingLimitService>();

        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(assembly);
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}
