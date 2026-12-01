export interface Reservation {
  id: string
  chargerId: string
  chargerName: string
  chargerLocation: string
  startsAt: string
  endsAt: string
}

export interface NewReservation {
  chargerId: string
  startsAt: string
  durationHours: number
}

// What the user is about to book. startsAt is an ISO string, empty until a start hour is picked.
export interface ReservationDraft {
  startsAt: string
  durationHours: number
}
