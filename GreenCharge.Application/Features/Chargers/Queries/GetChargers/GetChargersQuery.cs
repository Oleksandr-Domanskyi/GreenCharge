using GreenCharge.Application.Common;
using GreenCharge.Application.DTOs.Chargers;
using MediatR;

namespace GreenCharge.Application.Features.Chargers.Queries.GetChargers;

public record GetChargersQuery : IRequest<Result<List<ChargerDto>>>;
