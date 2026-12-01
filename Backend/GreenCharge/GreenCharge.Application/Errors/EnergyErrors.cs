using GreenCharge.Application.Common;

namespace GreenCharge.Application.Errors;

public static class EnergyErrors
{
    public static Error ExternalApiUnavailable() =>
        Error.Unavailable("CarbonIntensity.Unavailable", "UK energy data is temporarily unavailable. Please try again later.");

    public static Error NoCompleteWindow(int hours) =>
        Error.NotFound("Energy.NoCompleteWindow", $"The forecast does not have {hours} hours of data without gaps yet.");
}
