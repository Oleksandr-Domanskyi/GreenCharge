namespace GreenCharge.API.Extensions;

public static class CorsExtensions
{
    private const string FrontendPolicy = "Frontend";

    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options =>
            options.AddPolicy(FrontendPolicy, policy => policy
                .WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()));

        return services;
    }

    public static IApplicationBuilder UseFrontendCors(this IApplicationBuilder app) => app.UseCors(FrontendPolicy);
}
