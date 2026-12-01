using System.Linq.Expressions;
using GreenCharge.Application.DTOs.Chargers;
using GreenCharge.Core.Entities;

namespace GreenCharge.Application.Mappers;

public static class ChargerMapper
{
    public static Expression<Func<Charger, ChargerDto>> Projection { get; } = charger => new ChargerDto(
        charger.Id,
        charger.Name,
        charger.Location);
}
