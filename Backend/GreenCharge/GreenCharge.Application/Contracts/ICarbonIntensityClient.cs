using GreenCharge.Application.Common;
using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Core.Energy;

namespace GreenCharge.Application.Contracts;

public interface ICarbonIntensityClient
{
    // Returns only the 30-minute slots that start inside the period, ordered by time.
    Task<Result<List<GenerationInterval>>> GetGenerationAsync(ForecastPeriodDto period, CancellationToken cancellationToken = default);
}
