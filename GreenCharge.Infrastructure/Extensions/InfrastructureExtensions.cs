using GreenCharge.Application.Contracts;
using GreenCharge.Infrastructure.CarbonIntensity;
using GreenCharge.Infrastructure.Database;
using GreenCharge.Infrastructure.Database.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GreenCharge.Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GreenChargeDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IChargerRepository, ChargerRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();

        services.AddHttpClient<ICarbonIntensityClient, CarbonIntensityClient>(client =>
        {
            client.BaseAddress = new Uri(configuration["CarbonIntensity:BaseUrl"]!);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}
