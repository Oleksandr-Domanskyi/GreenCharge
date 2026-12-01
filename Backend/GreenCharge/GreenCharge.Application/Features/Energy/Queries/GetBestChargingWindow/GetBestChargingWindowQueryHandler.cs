using GreenCharge.Application.Common;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Application.Errors;
using GreenCharge.Application.Services;
using GreenCharge.Core.Energy;
using MediatR;

namespace GreenCharge.Application.Features.Energy.Queries.GetBestChargingWindow;

public class GetBestChargingWindowQueryHandler(
    ICarbonIntensityClient carbonIntensityClient,
    ChargingWindowService chargingWindowService,
    TimeProvider timeProvider)
    : IRequestHandler<GetBestChargingWindowQuery, Result<BestChargingWindowDto>>
{
    // The task asks for the forecast of the next two days: tomorrow and the day after tomorrow (UK time).
    private const int ForecastDays = 2;

    public async Task<Result<BestChargingWindowDto>> Handle(GetBestChargingWindowQuery query, CancellationToken cancellationToken)
    {
        var tomorrow = UkTime.DateOf(timeProvider.GetUtcNow()).AddDays(1);
        var period = new ForecastPeriodDto(UkTime.StartOfDay(tomorrow), UkTime.StartOfDay(tomorrow.AddDays(ForecastDays)));

        var generation = await carbonIntensityClient.GetGenerationAsync(period, cancellationToken);
        if (!generation.Success)
        {
            return Result<BestChargingWindowDto>.FromErrors(generation.Errors);
        }

        var window = chargingWindowService.FindCleanestWindow(generation.Data!, period, query.Hours);
        if (window is null)
        {
            return EnergyErrors.NoCompleteWindow(query.Hours);
        }

        return window;
    }
}
