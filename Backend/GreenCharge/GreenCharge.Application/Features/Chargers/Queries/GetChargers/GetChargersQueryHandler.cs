using GreenCharge.Application.Common;
using GreenCharge.Application.Contracts;
using GreenCharge.Application.DTOs.Chargers;
using MediatR;

namespace GreenCharge.Application.Features.Chargers.Queries.GetChargers;

public class GetChargersQueryHandler(IChargerRepository chargerRepository)
    : IRequestHandler<GetChargersQuery, Result<List<ChargerDto>>>
{
    public async Task<Result<List<ChargerDto>>> Handle(GetChargersQuery query, CancellationToken cancellationToken)
    {
        return await chargerRepository.GetAllAsync(cancellationToken);
    }
}
