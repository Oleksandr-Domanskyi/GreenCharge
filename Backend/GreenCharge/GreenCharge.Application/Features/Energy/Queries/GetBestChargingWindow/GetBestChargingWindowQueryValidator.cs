using FluentValidation;

namespace GreenCharge.Application.Features.Energy.Queries.GetBestChargingWindow;

public class GetBestChargingWindowQueryValidator : AbstractValidator<GetBestChargingWindowQuery>
{
    public GetBestChargingWindowQueryValidator()
    {
        RuleFor(x => x.Hours)
            .InclusiveBetween(1, 6)
            .WithMessage("Charging time must be from 1 to 6 full hours.");
    }
}
