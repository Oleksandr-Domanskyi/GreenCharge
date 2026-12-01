import { useState, type ReactNode } from 'react'
import { RequestStatus } from '../../../components/RequestStatus'
import { errorText } from '../../../i18n/errorText'
import { useTranslation } from 'react-i18next'
import type { ReservationDraft } from '../../../types/reservations'
import { addDays, addHours, hoursBetween, hoursWithin, overlaps, startOfDay } from '../../../utils/dates'
import { formatTimeRange } from '../../../utils/format'
import { ChargerCards } from '../../chargers/components/ChargerCards'
import type { Booking } from '../hooks/useBooking'
import { BookingSummary } from './BookingSummary'
import { DayPicker } from './DayPicker'
import { HourGrid } from './HourGrid'
import { MyReservations } from './MyReservations'

const maxHours = 6
const maxHoursPerDay = 6

function Step({ number, title, children }: { number: number; title: string; children: ReactNode }) {
  return (
    <div className="booking-step">
      <h3 className="h6 d-flex align-items-center mb-3">
        <span className="step-number">{number}</span>
        {title}
      </h3>
      {children}
    </div>
  )
}

interface Props {
  booking: Booking
  draft: ReservationDraft
  onDraftChange: (draft: ReservationDraft) => void
}

export function ChargerBooking({ booking, draft, onDraftChange }: Props) {
  const { chargers, charger, days, bookedSlots, myReservations } = booking
  const [chosenDay, setChosenDay] = useState(days[0])
  const { t } = useTranslation()

  if (!charger) {
    return (
      <div className="card card-body">
        <RequestStatus isLoading={chargers.isLoading} error={chargers.error} loadingText={t('booking.loadingChargers')} />
      </div>
    )
  }

  const reservations = bookedSlots.data ?? []
  const myReservationIds = new Set(myReservations.data?.map((reservation) => reservation.id))
  const start = draft.startsAt ? new Date(draft.startsAt) : null
  const day = start ? startOfDay(start) : chosenDay
  const isTaken = (from: Date, to: Date) =>
    reservations.some((reservation) =>
      overlaps(from, to, new Date(reservation.startsAt), new Date(reservation.endsAt)),
    )
  const hasConflict = start !== null && isTaken(start, addHours(start, draft.durationHours))

  // The backend allows at most 6 booked hours per user a day; show how much of that is left.
  const myHoursOnDay = (myReservations.data ?? []).reduce(
    (sum, reservation) =>
      sum + hoursWithin(new Date(reservation.startsAt), new Date(reservation.endsAt), day, addDays(day, 1)),
    0,
  )
  const hoursLeftOnDay = Math.max(0, Math.floor(maxHoursPerDay - myHoursOnDay))
  const longestBooking = Math.min(maxHours, hoursLeftOnDay)

  function stretchHoursFor(hour: Date): number | null {
    if (!start || hour <= start) {
      return null
    }
    const hours = Math.ceil(hoursBetween(start, addHours(hour, 1)))
    return hours <= longestBooking && !isTaken(start, addHours(start, hours)) ? hours : null
  }

  const bookedHours = Number(myHoursOnDay.toFixed(1))

  function startHint() {
    if (hoursLeftOnDay === 0) {
      return t('booking.dayLimitReached', { booked: bookedHours, max: maxHoursPerDay })
    }
    const left = myHoursOnDay > 0 ? ` ${t('booking.hoursLeft', { booked: bookedHours, left: hoursLeftOnDay, max: maxHoursPerDay })}` : ''
    return `${t('booking.startHint')}${left}`
  }

  function stretchHint() {
    if (draft.durationHours < longestBooking) {
      return t('booking.stretchHint')
    }
    return longestBooking < maxHours
      ? t('booking.dayLimitStretch', { booked: bookedHours, max: maxHoursPerDay })
      : t('booking.longestBooking', { max: maxHours })
  }

  // First click picks the start, a click on a reachable later hour sets the end, any other click starts over.
  function selectHour(hour: Date) {
    const stretchHours = stretchHoursFor(hour)
    if (stretchHours !== null) {
      onDraftChange({ ...draft, durationHours: stretchHours })
    } else {
      onDraftChange({ startsAt: hour.toISOString(), durationHours: 1 })
    }
  }

  function resetTime() {
    onDraftChange({ ...draft, startsAt: '' })
  }

  function selectDay(nextDay: Date) {
    setChosenDay(nextDay)
    onDraftChange({ ...draft, startsAt: '' })
  }

  function handleReserved() {
    booking.reload()
    onDraftChange({ ...draft, startsAt: '' })
  }

  const showMyReservations = myReservations.error !== null || (myReservations.data?.length ?? 0) > 0

  return (
    <div className="card">
      {showMyReservations && (
        <div className="card-header card-panel p-4">
          <MyReservations
            reservations={myReservations.data}
            error={myReservations.error}
            onChanged={booking.reload}
          />
        </div>
      )}
      <div className="card-body p-4">
        <Step number={1} title={t('booking.stepCharger')}>
          <ChargerCards chargers={chargers.data ?? []} selectedId={charger.id} onSelect={booking.selectCharger} />
        </Step>

        <Step number={2} title={t('booking.stepDay')}>
          <DayPicker days={days} selectedDay={day} reservations={reservations} onSelect={selectDay} />
        </Step>

        <Step number={3} title={t('booking.stepTime')}>
          <div className="time-hint d-flex align-items-center gap-3 mb-3">
            <span>
              {!start && startHint()}
              {start && (
                <>
                  {t('booking.charging')}{' '}
                  <strong>
                    {formatTimeRange(draft.startsAt, addHours(start, draft.durationHours).toISOString(), t('locale'))}
                  </strong>{' '}
                  ({draft.durationHours} h).{' '}
                  {stretchHint()}
                </>
              )}
            </span>
            {start && (
              <button type="button" className="btn btn-sm btn-outline-secondary ms-auto" onClick={resetTime}>
                {t('booking.reset')}
              </button>
            )}
          </div>
          {bookedSlots.error && <div className="alert alert-warning py-2">{errorText(t, bookedSlots.error)}</div>}
          <HourGrid
            day={day}
            reservations={reservations}
            myReservationIds={myReservationIds}
            selectedStart={start}
            durationHours={draft.durationHours}
            stretchHoursFor={stretchHoursFor}
            onSelect={selectHour}
          />
          <div className="mt-4">
            <BookingSummary charger={charger} draft={draft} hasConflict={hasConflict} onReserved={handleReserved} />
          </div>
        </Step>
      </div>
    </div>
  )
}
