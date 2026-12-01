using System.Net;
using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Tests.Common;
using static GreenCharge.Tests.Common.TestData;

namespace GreenCharge.Tests.Integration;

public class ReservationEndpointsTests(GreenChargeApiFactory factory) : ApiTest(factory)
{
    private const string Me = "user-a";
    private const string OtherUser = "user-b";

    [Fact]
    public async Task Create_FreeSlot_Returns201()
    {
        var response = await Reserve(KingsCrossId, Tomorrow(10), hours: 2);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var reservation = await ReadData<ReservationDto>(response);
        reservation.ChargerName.Should().Be("King's Cross");
        reservation.StartsAt.Should().Be(Tomorrow(10));
        reservation.EndsAt.Should().Be(Tomorrow(12));
    }

    [Theory]
    [InlineData(9, 2)]  // 09:00-11:00 overlaps 10:00-12:00
    [InlineData(10, 1)] // 10:00-11:00 is inside 10:00-12:00
    public async Task Create_OverlappingSlot_Returns409(int startHour, int hours)
    {
        Database.AddReservation(KingsCrossId, OtherUser, Tomorrow(10), hours: 2);

        var response = await Reserve(KingsCrossId, Tomorrow(startHour), hours);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Create_SameSlotTwiceAtOnce_OnlyOneSucceeds()
    {
        var responses = await Task.WhenAll(
            Reserve(KingsCrossId, Tomorrow(10), hours: 2),
            Reserve(KingsCrossId, Tomorrow(10), hours: 2));

        responses.Select(r => r.StatusCode).Should().BeEquivalentTo([HttpStatusCode.Created, HttpStatusCode.Conflict]);
    }

    [Fact]
    public async Task Create_RightAfterAnotherReservation_Returns201()
    {
        Database.AddReservation(KingsCrossId, OtherUser, Tomorrow(10), hours: 2);

        var response = await Reserve(KingsCrossId, Tomorrow(12), hours: 2);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Create_SameTimeOnOtherCharger_Returns201()
    {
        Database.AddReservation(KingsCrossId, OtherUser, Tomorrow(10), hours: 2);

        var response = await Reserve(PiccadillyId, Tomorrow(10), hours: 2);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Create_MoreThanSixHoursOnOneDay_Returns409()
    {
        Database.AddReservation(KingsCrossId, Me, Tomorrow(8), hours: 4);

        var response = await Reserve(PiccadillyId, Tomorrow(14), hours: 3);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await ReadErrorCodes(response)).Should().Equal("Reservation.DailyLimit");
    }

    [Fact]
    public async Task Create_SixHoursOnOneDay_Returns201_OtherUsersDoNotCount()
    {
        Database.AddReservation(KingsCrossId, Me, Tomorrow(8), hours: 4);
        Database.AddReservation(WaverleyId, OtherUser, Tomorrow(8), hours: 6);

        var response = await Reserve(PiccadillyId, Tomorrow(14), hours: 2);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Create_UnknownCharger_Returns404()
    {
        var response = await Reserve(Guid.NewGuid(), Tomorrow(10), hours: 1);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public async Task Create_NotOneToSixHours_Returns400(int hours)
    {
        var response = await Reserve(KingsCrossId, Tomorrow(10), hours);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await ReadErrorCodes(response)).Should().Equal("DurationHours");
    }

    [Fact]
    public async Task Create_InThePast_Returns400()
    {
        var response = await Reserve(KingsCrossId, Now.AddHours(-1), hours: 1);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await ReadErrorCodes(response)).Should().Equal("StartsAt");
    }

    [Fact]
    public async Task GetMine_ReturnsOnlyMyReservations_SortedByStart()
    {
        Database.AddReservation(PiccadillyId, Me, Tomorrow(15), hours: 1);
        Database.AddReservation(KingsCrossId, Me, Tomorrow(9), hours: 1);
        Database.AddReservation(KingsCrossId, OtherUser, Tomorrow(12), hours: 1);

        var response = await Get("/api/reservations/my", Me);

        var reservations = await ReadData<List<ReservationDto>>(response);
        reservations.Select(r => r.StartsAt).Should().Equal(Tomorrow(9), Tomorrow(15));
    }

    [Fact]
    public async Task Cancel_MyReservation_RemovesIt()
    {
        var reservation = Database.AddReservation(KingsCrossId, Me, Tomorrow(10), hours: 1);

        var response = await Delete($"/api/reservations/{reservation.Id}", Me);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        Database.Reservations.Should().BeEmpty();
    }

    [Fact]
    public async Task Cancel_SomeoneElsesReservation_Returns404()
    {
        var reservation = Database.AddReservation(KingsCrossId, OtherUser, Tomorrow(10), hours: 1);

        var response = await Delete($"/api/reservations/{reservation.Id}", Me);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        Database.Reservations.Should().ContainSingle();
    }

    private Task<HttpResponseMessage> Reserve(Guid chargerId, DateTimeOffset startsAt, int hours) =>
        Post("/api/reservations", new CreateReservationDto(chargerId, startsAt, hours), Me);
}
