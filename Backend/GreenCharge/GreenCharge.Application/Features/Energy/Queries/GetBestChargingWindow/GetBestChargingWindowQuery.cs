using GreenCharge.Application.Common;
using GreenCharge.Application.DTOs.Energy;
using MediatR;

namespace GreenCharge.Application.Features.Energy.Queries.GetBestChargingWindow;

public record GetBestChargingWindowQuery(int Hours) : IRequest<Result<BestChargingWindowDto>>;
