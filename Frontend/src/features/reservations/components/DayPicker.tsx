import { useTranslation } from 'react-i18next'
import type { Reservation } from '../../../types/reservations'
import { addDays, overlaps } from '../../../utils/dates'
import { formatDayNumber, formatWeekday } from '../../../utils/format'

interface Props {
  days: Date[]
  selectedDay: Date
  reservations: Reservation[]
  onSelect: (day: Date) => void
}

export function DayPicker({ days, selectedDay, reservations, onSelect }: Props) {
  const { t } = useTranslation()

  return (
    <div className="day-grid">
      {days.map((day) => {
        const isSelected = day.getTime() === selectedDay.getTime()
        const bookedCount = reservations.filter((reservation) =>
          overlaps(day, addDays(day, 1), new Date(reservation.startsAt), new Date(reservation.endsAt)),
        ).length

        return (
          <button
            key={day.getTime()}
            type="button"
            className={`choice-card day-option text-center ${isSelected ? 'is-selected' : ''}`}
            aria-pressed={isSelected}
            onClick={() => onSelect(day)}
          >
            <span className="d-block small text-secondary">{formatWeekday(day, t('locale'))}</span>
            <span className="d-block fs-5 fw-semibold">{formatDayNumber(day, t('locale'))}</span>
            <span className="d-block booked-count">{bookedCount > 0 ? t('booking.booked', { count: bookedCount }) : t('booking.free')}</span>
          </button>
        )
      })}
    </div>
  )
}
