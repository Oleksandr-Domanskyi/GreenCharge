using GreenCharge.Core.Energy;

namespace GreenCharge.Tests.Common;

public static class GenerationIntervals
{
    // One 30-minute slot with the given mix.
    public static GenerationInterval Slot(DateTimeOffset from, params (string Fuel, double Percentage)[] mix) =>
        new(from, from.AddMinutes(30), mix.ToDictionary(source => source.Fuel, source => source.Percentage));

    // Consecutive 30-minute slots starting at "from", all with the same mix.
    public static List<GenerationInterval> SameSlots(DateTimeOffset from, int count, params (string Fuel, double Percentage)[] mix) =>
        Enumerable.Range(0, count).Select(index => Slot(from.AddMinutes(30 * index), mix)).ToList();

    // Consecutive 30-minute slots with the given clean share: wind for the clean part, gas for the rest.
    // null means the slot is missing in the forecast.
    public static List<GenerationInterval> CleanSlots(DateTimeOffset from, params double?[] cleanShares) =>
        cleanShares
            .Select((share, index) => (share, from: from.AddMinutes(30 * index)))
            .Where(slot => slot.share is not null)
            .Select(slot => Slot(slot.from, ("wind", slot.share!.Value), ("gas", 100 - slot.share.Value)))
            .ToList();
}
