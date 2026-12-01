using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Core.Energy;

namespace GreenCharge.Application.Services;

public class ChargingWindowService
{
    private static readonly TimeSpan SlotLength = TimeSpan.FromMinutes(30);

    // Moves a window of "hours" full hours through the period in 30-minute steps and returns the window
    // with the highest average share of clean energy. Windows with a missing slot are skipped,
    // and on a tie the earliest window wins. Returns null when no window has complete data.
    public BestChargingWindowDto? FindCleanestWindow(IReadOnlyList<GenerationInterval> intervals, ForecastPeriodDto period, int hours)
    {
        var cleanShareBySlot = intervals.ToDictionary(
            interval => interval.From,
            interval => EnergySources.CleanShare(interval.Mix));

        var windowLength = TimeSpan.FromHours(hours);
        var slotCount = hours * 2;

        DateTimeOffset? bestStart = null;
        var bestCleanShare = 0.0;

        for (var start = period.From; start + windowLength <= period.To; start += SlotLength)
        {
            var cleanShare = GetAverageCleanShare(cleanShareBySlot, start, slotCount);
            if (cleanShare is null)
            {
                continue;
            }

            if (bestStart is null || cleanShare > bestCleanShare)
            {
                bestStart = start;
                bestCleanShare = cleanShare.Value;
            }
        }

        if (bestStart is null)
        {
            return null;
        }

        return new BestChargingWindowDto(bestStart.Value, bestStart.Value + windowLength, Math.Round(bestCleanShare, 1));
    }

    // Returns null when any slot of the window has no data.
    private static double? GetAverageCleanShare(Dictionary<DateTimeOffset, double> cleanShareBySlot, DateTimeOffset windowStart, int slotCount)
    {
        var total = 0.0;

        for (var slot = 0; slot < slotCount; slot++)
        {
            if (!cleanShareBySlot.TryGetValue(windowStart + SlotLength * slot, out var cleanShare))
            {
                return null;
            }

            total += cleanShare;
        }

        return total / slotCount;
    }
}
