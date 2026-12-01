import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { useState } from 'react'
import { beforeEach, expect, it, vi } from 'vitest'
import { getChargers } from '../../src/api/chargersApi'
import {
  createReservation,
  getMyReservations,
  getReservationsInPeriod,
} from '../../src/api/reservationsApi'
import { ChargerBooking } from '../../src/features/reservations/components/ChargerBooking'
import { useBooking } from '../../src/features/reservations/hooks/useBooking'
import type { Reservation, ReservationDraft } from '../../src/types/reservations'

vi.mock('../../src/api/chargersApi')
vi.mock('../../src/api/reservationsApi')

const kingsCross = { id: 'kc', name: "King's Cross", location: 'London' }

// A reservation on Wednesday 2 December, e.g. booked('15:00', '16:00').
const booked = (id: string, from: string, to: string): Reservation => ({
  id,
  chargerId: kingsCross.id,
  chargerName: kingsCross.name,
  chargerLocation: kingsCross.location,
  startsAt: `2026-12-02T${from}:00Z`,
  endsAt: `2026-12-02T${to}:00Z`,
})

function BookingSection() {
  const booking = useBooking()
  const [draft, setDraft] = useState<ReservationDraft>({ startsAt: '', durationHours: 1 })
  return <ChargerBooking booking={booking} draft={draft} onDraftChange={setDraft} />
}

const hour = (time: string) => screen.getByRole('button', { name: new RegExp(`^${time}`) })

async function openWednesday() {
  render(<BookingSection />)
  await userEvent.click(await screen.findByRole('button', { name: /^Wed/ }))
}

beforeEach(() => {
  vi.useFakeTimers({ toFake: ['Date'] })
  vi.setSystemTime(new Date('2026-12-01T08:30:00Z'))

  vi.mocked(getChargers).mockResolvedValue([kingsCross])
  vi.mocked(getMyReservations).mockResolvedValue([])
  vi.mocked(getReservationsInPeriod).mockResolvedValue([booked('other', '15:00', '16:00')])
  vi.mocked(createReservation).mockResolvedValue(booked('new', '10:00', '14:00'))
})

it('books the hours from the first to the last click', async () => {
  await openWednesday()
  await waitFor(() => expect(hour('15:00')).toBeDisabled())

  await userEvent.click(hour('10:00'))
  await userEvent.click(hour('13:00'))
  expect(screen.getByText(/10:00 – 14:00 · 4 hours/)).toBeInTheDocument()

  await userEvent.click(screen.getByRole('button', { name: 'Reserve' }))
  expect(createReservation).toHaveBeenCalledWith({
    chargerId: 'kc',
    startsAt: '2026-12-02T10:00:00.000Z',
    durationHours: 4,
  })
})

it('does not stretch a booking over a taken hour', async () => {
  await openWednesday()
  await waitFor(() => expect(hour('15:00')).toHaveTextContent('taken'))

  await userEvent.click(hour('13:00'))
  expect(hour('14:00')).toHaveTextContent('2 h')
  expect(hour('16:00')).not.toHaveTextContent('4 h')

  await userEvent.click(hour('16:00'))
  expect(screen.getByText(/16:00 – 17:00 · 1 hour/)).toBeInTheDocument()
})

it('offers only the hours left of the daily limit', async () => {
  vi.mocked(getMyReservations).mockResolvedValue([booked('mine', '06:00', '10:00')])
  await openWednesday()

  expect(await screen.findByText(/4 h booked on this day, so 2 of 6 h are left/)).toBeInTheDocument()

  await userEvent.click(hour('12:00'))
  expect(hour('13:00')).toHaveTextContent('2 h')
  expect(hour('14:00')).not.toHaveTextContent('3 h')
})

it('shows why the API refused the booking', async () => {
  vi.mocked(createReservation).mockRejectedValue(new Error("Charger 'King's Cross' is already reserved at this time."))
  await openWednesday()

  await userEvent.click(hour('10:00'))
  await userEvent.click(screen.getByRole('button', { name: 'Reserve' }))

  expect(await screen.findByText("Charger 'King's Cross' is already reserved at this time.")).toBeInTheDocument()
})
