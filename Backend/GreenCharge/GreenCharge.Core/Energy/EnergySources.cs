namespace GreenCharge.Core.Energy;

public static class EnergySources
{
    // Clean energy as defined by the task.
    public static readonly IReadOnlySet<string> Clean = new HashSet<string>
    {
        "biomass",
        "nuclear",
        "hydro",
        "wind",
        "solar",
    };

    public static double CleanShare(IReadOnlyDictionary<string, double> mix) =>
        mix.Where(source => Clean.Contains(source.Key)).Sum(source => source.Value);
}
