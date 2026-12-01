import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import type { Reservation } from '../../../types/reservations'
import { addHours, overlaps } from '../../../utils/dates'

const hours = Array.from({ length: 24 }, (_, hour) => hour)

interface Props {
  day: Date
  reservations: Reservation[]
  myReservationIds: Set<string>
  selectedStart: Date | null
  durationHours: number
  // How long the booking becomes if it is stretched to this hour, or null if it cannot be.
  stretchHoursFor: (hour: Date) => number | null
  onSelect: (hour: Date) => void
}

export function HourGrid({
  day,
  reservations,
  myReservationIds,
  selectedStart,
  durationHours,
  stretchHoursFor,
  onSelect,
}: Props) {
  const [now] = useState(() => new Date())
  const { t } = useTranslation()
  const selectedEnd = selectedStart && addHours(selectedStart, durationHours)

  return (
    <div className="hour-grid">
      {hours.map((hour) => {
        const start = new Date(day)
        start.setHours(hour)
        const end = addHours(start, 1)

        const booking = reservations.find((reservation) =>
          overlaps(start, end, new Date(reservation.startsAt), new Date(reservation.endsAt)),
        )
        const isSelected = selectedStart !== null && selectedEnd !== null && overlaps(start, end, selectedStart, selectedEnd)
        const isStart = selectedStart !== null && selectedStart >= start && selectedStart < end
        const stretchHours = isSelected ? null : stretchHoursFor(start)

        let state = ''
        let label = ''
        if (booking) {
          const isMine = myReservationIds.has(booking.id)
          state = isMine ? 'is-mine' : 'is-taken'
          label = isMine ? t('booking.yours') : t('booking.taken')
        } else if (isSelected) {
          state = 'is-selected'
          label = isStart ? t('booking.start') : ''
        } else if (stretchHours !== null) {
          state = 'is-reachable'
          label = `${stretchHours} h`
        }

        return (
          <button
            key={hour}
            type="button"
            className={`hour-slot ${state}`}
            disabled={booking !== undefined || start < now}
            aria-pressed={isSelected}
            onClick={() => onSelect(start)}
          >
            {String(hour).padStart(2, '0')}:00
            <small>{label}</small>
          </button>
        )
      })}
    </div>
  )
}
