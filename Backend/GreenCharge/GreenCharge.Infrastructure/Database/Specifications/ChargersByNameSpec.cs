using Ardalis.Specification;
using GreenCharge.Core.Entities;

namespace GreenCharge.Infrastructure.Database.Specifications;

public sealed class ChargersByNameSpec : Specification<Charger>
{
    public ChargersByNameSpec()
    {
        Query.OrderBy(c => c.Name);
    }
}
