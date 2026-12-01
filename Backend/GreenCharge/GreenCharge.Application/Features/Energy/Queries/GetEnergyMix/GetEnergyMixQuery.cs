using GreenCharge.Application.Common;
using GreenCharge.Application.DTOs.Energy;
using MediatR;

namespace GreenCharge.Application.Features.Energy.Queries.GetEnergyMix;

public record GetEnergyMixQuery : IRequest<Result<List<DailyEnergyMixDto>>>;
