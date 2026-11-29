using FluentValidation;

namespace GreenCharge.Application.Features.Reservations.Commands.CreateReservation;

public class CreateReservationCommandValidator : AbstractValidator<CreateReservationCommand>
{
    public CreateReservationCommandValidator(TimeProvider timeProvider)
    {
        RuleFor(x => x.UserId).NotEmpty().MaximumLength(64);

        RuleFor(x => x.ChargerId).NotEmpty();

        RuleFor(x => x.DurationHours)
            .InclusiveBetween(1, 6)
            .WithMessage("Reservation must last from 1 to 6 full hours.");

        RuleFor(x => x.StartsAt)
            .Must(startsAt => startsAt >= timeProvider.GetUtcNow())
            .WithMessage("Reservation cannot start in the past.");
    }
}
