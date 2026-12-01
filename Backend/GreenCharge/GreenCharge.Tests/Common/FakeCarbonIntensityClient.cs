using GreenCharge.Application.Common;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Core.Energy;

namespace GreenCharge.Tests.Common;

public class FakeCarbonIntensityClient : ICarbonIntensityClient
{
    public Result<List<GenerationInterval>> NextResult { get; set; } = Result<List<GenerationInterval>>.Ok([]);

    public ForecastPeriodDto? RequestedPeriod { get; private set; }

    public Task<Result<List<GenerationInterval>>> GetGenerationAsync(ForecastPeriodDto period, CancellationToken cancellationToken = default)
    {
        RequestedPeriod = period;
        return Task.FromResult(NextResult);
    }
}
