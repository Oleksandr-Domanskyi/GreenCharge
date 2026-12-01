using GreenCharge.API.Extensions;
using GreenCharge.API.Routes;
using GreenCharge.Application.Common;
using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Application.Features.Energy.Queries.GetBestChargingWindow;
using GreenCharge.Application.Features.Energy.Queries.GetEnergyMix;
using MediatR;

namespace GreenCharge.API.Endpoints;

public static class EnergyEndpoints
{
    public static IEndpointRouteBuilder MapEnergyEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(EnergyRoutes.Base).WithTags("Energy");

        group.MapGet(EnergyRoutes.GetMix, GetMix)
            .WithSummary("Get the UK energy mix for three days")
            .WithDescription(
                "Returns today, tomorrow and the day after tomorrow (UK time). For each day: the average share of every " +
                "energy source and the total share of clean energy (biomass, nuclear, hydro, wind, solar). " +
                "'isComplete' is false when the forecast does not cover the whole day yet. " +
                "Returns 503 when the Carbon Intensity API is unavailable.")
            .Produces<Result<List<DailyEnergyMixDto>>>()
            .Produces<Result>(StatusCodes.Status503ServiceUnavailable);

        group.MapGet(EnergyRoutes.GetBestWindow, GetBestWindow)
            .WithSummary("Find the cleanest time to charge")
            .WithDescription(
                "Finds the window of 'hours' full hours (1-6) with the highest average share of clean energy " +
                "in the forecast for tomorrow and the day after tomorrow (UK time). The window can cross midnight. " +
                "Windows with missing forecast slots are skipped. Returns 404 if no window has complete data " +
                "and 503 when the Carbon Intensity API is unavailable.")
            .Produces<Result<BestChargingWindowDto>>()
            .Produces<Result>(StatusCodes.Status400BadRequest)
            .Produces<Result>(StatusCodes.Status404NotFound)
            .Produces<Result>(StatusCodes.Status503ServiceUnavailable);

        return app;
    }

    private static async Task<IResult> GetMix(ISender sender, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetEnergyMixQuery(), cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetBestWindow(
        [AsParameters] GetBestChargingWindowQuery query,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(query, cancellationToken);
        return result.ToHttpResult();
    }
}
