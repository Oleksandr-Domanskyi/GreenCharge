using Ardalis.Specification;
using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Core.Energy;

namespace GreenCharge.Infrastructure.CarbonIntensity.Specifications;

public sealed class GenerationIntervalsInPeriodSpec : Specification<GenerationInterval>
{
    public GenerationIntervalsInPeriodSpec(ForecastPeriodDto period)
    {
        // The API also returns the slot that ends at "from", so filter by the slot start.
        Query.Where(interval => interval.From >= period.From && interval.From < period.To)
            .OrderBy(interval => interval.From);
    }
}
