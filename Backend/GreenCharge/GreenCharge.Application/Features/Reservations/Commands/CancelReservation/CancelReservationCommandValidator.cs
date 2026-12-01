using FluentValidation;

namespace GreenCharge.Application.Features.Reservations.Commands.CancelReservation;

public class CancelReservationCommandValidator : AbstractValidator<CancelReservationCommand>
{
    public CancelReservationCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().MaximumLength(64);
    }
}
