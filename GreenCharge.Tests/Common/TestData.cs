using System.Globalization;
using GreenCharge.Core.Entities;

namespace GreenCharge.Tests.Common;

public static class TestData
{
    // "Now" for every test, so rules like "cannot start in the past" are deterministic.
    public static readonly DateTimeOffset Now = Utc("2026-12-01 08:00");

    public static readonly Guid KingsCrossId = Guid.Parse("8f1c2a6e-1b5d-4c3a-9a1e-0d6f3b2c4a01");
    public static readonly Guid PiccadillyId = Guid.Parse("8f1c2a6e-1b5d-4c3a-9a1e-0d6f3b2c4a02");
    public static readonly Guid WaverleyId = Guid.Parse("8f1c2a6e-1b5d-4c3a-9a1e-0d6f3b2c4a03");

    public static List<Charger> Chargers() =>
    [
        new() { Id = KingsCrossId, Name = "King's Cross", Location = "London" },
        new() { Id = PiccadillyId, Name = "Piccadilly", Location = "Manchester" },
        new() { Id = WaverleyId, Name = "Waverley", Location = "Edinburgh" },
    ];

    // Utc("2026-12-02 10:00") reads better in a test than new DateTimeOffset(2026, 12, 2, 10, 0, 0, TimeSpan.Zero).
    public static DateTimeOffset Utc(string dateTime) =>
        DateTimeOffset.ParseExact(dateTime, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);

    // Tomorrow relative to Now, at the given UTC hour.
    public static DateTimeOffset Tomorrow(int hour) => Utc("2026-12-02 00:00").AddHours(hour);
}
