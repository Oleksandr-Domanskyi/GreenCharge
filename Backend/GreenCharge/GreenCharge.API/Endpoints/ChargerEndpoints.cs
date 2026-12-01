using GreenCharge.API.Extensions;
using GreenCharge.API.Routes;
using GreenCharge.Application.Common;
using GreenCharge.Application.DTOs.Chargers;
using GreenCharge.Application.Features.Chargers.Queries.GetChargers;
using MediatR;

namespace GreenCharge.API.Endpoints;

public static class ChargerEndpoints
{
    public static IEndpointRouteBuilder MapChargerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(ChargerRoutes.Base).WithTags("Chargers");

        group.MapGet(ChargerRoutes.GetAll, GetAll)
            .WithSummary("Get all chargers")
            .WithDescription("Returns every charger that can be reserved, ordered by name.")
            .Produces<Result<List<ChargerDto>>>();

        return app;
    }

    private static async Task<IResult> GetAll(ISender sender, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetChargersQuery(), cancellationToken);
        return result.ToHttpResult();
    }
}
