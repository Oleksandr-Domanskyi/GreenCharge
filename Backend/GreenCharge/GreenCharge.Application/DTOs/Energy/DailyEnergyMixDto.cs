namespace GreenCharge.Application.DTOs.Energy;

public record DailyEnergyMixDto(
    DateOnly Date,
    double? CleanEnergyPercentage,
    List<EnergySourceDto> Sources,
    int IntervalCount,
    int ExpectedIntervalCount,
    bool IsComplete);
