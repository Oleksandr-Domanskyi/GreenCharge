using GreenCharge.Application.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GreenCharge.Tests.Common;

// Runs the real API pipeline (routing, MediatR, validation, Result mapping) on in-memory data.
public class GreenChargeApiFactory : WebApplicationFactory<Program>
{
    public InMemoryDatabase Database { get; } = new();
    public FakeCarbonIntensityClient CarbonIntensity { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IChargerRepository>();
            services.RemoveAll<IReservationRepository>();
            services.RemoveAll<TimeProvider>();
            services.RemoveAll<ICarbonIntensityClient>();

            services.AddSingleton(Database);
            services.AddScoped<IChargerRepository, InMemoryChargerRepository>();
            services.AddScoped<IReservationRepository, InMemoryReservationRepository>();
            services.AddSingleton<TimeProvider>(new FixedTimeProvider(TestData.Now));
            services.AddSingleton<ICarbonIntensityClient>(CarbonIntensity);
        });
    }
}
