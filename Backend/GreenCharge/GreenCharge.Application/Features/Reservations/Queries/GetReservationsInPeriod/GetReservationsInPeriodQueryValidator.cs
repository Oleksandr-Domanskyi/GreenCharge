using FluentValidation;

namespace GreenCharge.Application.Features.Reservations.Queries.GetReservationsInPeriod;

public class GetReservationsInPeriodQueryValidator : AbstractValidator<GetReservationsInPeriodQuery>
{
    private const int MaxPeriodDays = 31;

    public GetReservationsInPeriodQueryValidator()
    {
        RuleFor(x => x.To)
            .GreaterThan(x => x.From)
            .WithMessage("'To' must be later than 'From'.");

        RuleFor(x => x)
            .Must(x => x.To - x.From <= TimeSpan.FromDays(MaxPeriodDays))
            .WithName("Period")
            .WithMessage($"Period cannot be longer than {MaxPeriodDays} days.");
    }
}
