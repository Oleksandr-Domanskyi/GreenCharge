using GreenCharge.Application.Common;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Application.Services;
using GreenCharge.Core.Energy;
using MediatR;

namespace GreenCharge.Application.Features.Energy.Queries.GetEnergyMix;

public class GetEnergyMixQueryHandler(
    ICarbonIntensityClient carbonIntensityClient,
    EnergyMixService energyMixService,
    TimeProvider timeProvider)
    : IRequestHandler<GetEnergyMixQuery, Result<List<DailyEnergyMixDto>>>
{
    // Today, tomorrow and the day after tomorrow.
    private const int DayCount = 3;

    public async Task<Result<List<DailyEnergyMixDto>>> Handle(GetEnergyMixQuery query, CancellationToken cancellationToken)
    {
        var today = UkTime.DateOf(timeProvider.GetUtcNow());
        var period = new ForecastPeriodDto(UkTime.StartOfDay(today), UkTime.StartOfDay(today.AddDays(DayCount)));

        var generation = await carbonIntensityClient.GetGenerationAsync(period, cancellationToken);
        if (!generation.Success)
        {
            return Result<List<DailyEnergyMixDto>>.FromErrors(generation.Errors);
        }

        return energyMixService.GetDailyMix(generation.Data!, today, DayCount);
    }
}
