using Ardalis.Specification;
using GreenCharge.Core.Entities;

namespace GreenCharge.Infrastructure.Database.Specifications;

public sealed class ChargerByIdSpec : SingleResultSpecification<Charger>
{
    public ChargerByIdSpec(Guid chargerId)
    {
        Query.Where(c => c.Id == chargerId);
    }
}
