using GreenCharge.Application.DTOs.Reservations;
using GreenCharge.Application.Mappers;
using GreenCharge.Core.Entities;

namespace GreenCharge.Tests.Common;

public class InMemoryDatabase
{
    public InMemoryDatabase()
    {
        Reset();
    }

    public List<Charger> Chargers { get; } = [];
    public List<Reservation> Reservations { get; } = [];

    public void Reset()
    {
        Reservations.Clear();
        Chargers.Clear();
        Chargers.AddRange(TestData.Chargers());
    }

    public Reservation AddReservation(Guid chargerId, string userId, DateTimeOffset startsAt, int hours)
    {
        var slot = new ChargerTimeSlotDto(chargerId, startsAt, startsAt.AddHours(hours));
        var reservation = ReservationMapper.ToEntity(slot, userId, TestData.Now);
        reservation.Charger = Chargers.Single(c => c.Id == chargerId);

        Reservations.Add(reservation);
        return reservation;
    }
}
