using GreenCharge.API.Extensions;
using GreenCharge.API.Routes;
using GreenCharge.Application.Common;
using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Application.Features.Reservations.Commands.CancelReservation;
using GreenCharge.Application.Features.Reservations.Commands.CreateReservation;
using GreenCharge.Application.Features.Reservations.Queries.GetMyReservations;
using GreenCharge.Application.Features.Reservations.Queries.GetReservationsInPeriod;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GreenCharge.API.Endpoints;

public static class ReservationEndpoints
{
    private const string UserIdHeader = "X-User-Id";

    public static IEndpointRouteBuilder MapReservationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(ReservationRoutes.Base).WithTags("Reservations");

        group.MapGet(ReservationRoutes.GetInPeriod, GetInPeriod)
            .WithSummary("Get reserved slots in a period")
            .WithDescription(
                "Returns all reservations that overlap the period from 'from' to 'to' (at most 31 days). " +
                "Pass 'chargerId' to see only one charger. Used by the calendar view.")
            .Produces<Result<List<ReservationDto>>>()
            .Produces<Result>(StatusCodes.Status400BadRequest);

        group.MapGet(ReservationRoutes.GetMine, GetMine)
            .WithSummary("Get my reservations")
            .WithDescription($"Returns reservations of the user from the '{UserIdHeader}' header, ordered by start time.")
            .Produces<Result<List<ReservationDto>>>()
            .Produces<Result>(StatusCodes.Status400BadRequest);

        group.MapPost(ReservationRoutes.Create, Create)
            .WithSummary("Reserve a charger")
            .WithDescription(
                "Reserves the charger for 'durationHours' full hours (1-6) starting at 'startsAt', which cannot be in the past. " +
                "Returns 404 if the charger does not exist and 409 if it is already reserved at this time.")
            .Produces<Result<ReservationDto>>(StatusCodes.Status201Created)
            .Produces<Result>(StatusCodes.Status400BadRequest)
            .Produces<Result>(StatusCodes.Status404NotFound)
            .Produces<Result>(StatusCodes.Status409Conflict);

        group.MapDelete(ReservationRoutes.Cancel, Cancel)
            .WithSummary("Cancel my reservation")
            .WithDescription($"Cancels the reservation if it belongs to the user from the '{UserIdHeader}' header. Otherwise returns 404.")
            .Produces<Result>()
            .Produces<Result>(StatusCodes.Status400BadRequest)
            .Produces<Result>(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> GetInPeriod(
        [AsParameters] GetReservationsInPeriodQuery query,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(query, cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetMine(
        [FromHeader(Name = UserIdHeader)] string userId,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetMyReservationsQuery(userId), cancellationToken);
        return result.ToHttpResult();
    }

    private static async Task<IResult> Create(
        CreateReservationDto request,
        [FromHeader(Name = UserIdHeader)] string userId,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new CreateReservationCommand(userId, request.ChargerId, request.StartsAt, request.DurationHours);

        var result = await sender.Send(command, cancellationToken);
        return result.ToHttpResult(StatusCodes.Status201Created);
    }

    private static async Task<IResult> Cancel(
        Guid id,
        [FromHeader(Name = UserIdHeader)] string userId,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new CancelReservationCommand(id, userId), cancellationToken);
        return result.ToHttpResult();
    }
}
