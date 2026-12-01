using FluentValidation;

namespace GreenCharge.Application.Features.Reservations.Queries.GetMyReservations;

public class GetMyReservationsQueryValidator : AbstractValidator<GetMyReservationsQuery>
{
    public GetMyReservationsQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().MaximumLength(64);
    }
}
