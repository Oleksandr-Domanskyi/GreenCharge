using GreenCharge.Application.DTOs.Energy;
using GreenCharge.Core.Energy;

namespace GreenCharge.Application.Services;

public class EnergyMixService
{
    private static readonly TimeSpan SlotLength = TimeSpan.FromMinutes(30);

    public List<DailyEnergyMixDto> GetDailyMix(IReadOnlyList<GenerationInterval> intervals, DateOnly firstDay, int dayCount)
    {
        var intervalsByDay = intervals.ToLookup(interval => UkTime.DateOf(interval.From));

        return Enumerable.Range(0, dayCount)
            .Select(firstDay.AddDays)
            .Select(day => GetDayMix(day, intervalsByDay[day].ToList()))
            .ToList();
    }

    private static DailyEnergyMixDto GetDayMix(DateOnly day, List<GenerationInterval> intervals)
    {
        var expectedSlotCount = GetExpectedSlotCount(day);

        if (intervals.Count == 0)
        {
            return new DailyEnergyMixDto(day, null, [], 0, expectedSlotCount, IsComplete: false);
        }

        // Every slot is 30 minutes long, so a plain average is the share over the whole day.
        var averageMix = intervals
            .SelectMany(interval => interval.Mix)
            .GroupBy(source => source.Key)
            .ToDictionary(group => group.Key, group => group.Sum(source => source.Value) / intervals.Count);

        var sources = averageMix
            .OrderByDescending(source => source.Value)
            .Select(source => new EnergySourceDto(source.Key, Round(source.Value)))
            .ToList();

        return new DailyEnergyMixDto(
            day,
            Round(EnergySources.CleanShare(averageMix)),
            sources,
            intervals.Count,
            expectedSlotCount,
            IsComplete: intervals.Count == expectedSlotCount);
    }

    // A day has 48 slots, but 46 or 50 on the days UK clocks change.
    private static int GetExpectedSlotCount(DateOnly day)
    {
        var dayLength = UkTime.StartOfDay(day.AddDays(1)) - UkTime.StartOfDay(day);
        return (int)(dayLength / SlotLength);
    }

    private static double Round(double percentage) => Math.Round(percentage, 1);
}
