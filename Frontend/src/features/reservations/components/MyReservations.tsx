import { useState } from 'react'
import { cancelReservation } from '../../../api/reservationsApi'
import { errorText } from '../../../i18n/errorText'
import { useTranslation } from 'react-i18next'
import type { Reservation } from '../../../types/reservations'
import { formatTimeRange } from '../../../utils/format'

interface Props {
  reservations: Reservation[] | null
  error: Error | null
  onChanged: () => void
}

export function MyReservations({ reservations, error, onChanged }: Props) {
  const [cancellingId, setCancellingId] = useState<string | null>(null)
  const [cancelError, setCancelError] = useState<Error | null>(null)
  const { t } = useTranslation()

  async function handleCancel(id: string) {
    setCancellingId(id)
    setCancelError(null)
    try {
      await cancelReservation(id)
      onChanged()
    } catch (requestError) {
      setCancelError(requestError as Error)
    } finally {
      setCancellingId(null)
    }
  }

  return (
    <div>
      <h3 className="h6 d-flex align-items-center mb-3">
        {t('booking.myReservations')}
        {reservations && reservations.length > 0 && (
          <span className="badge rounded-pill text-bg-success ms-2">{reservations.length}</span>
        )}
      </h3>

      {error && <div className="alert alert-warning py-2 mb-0">{errorText(t, error)}</div>}
      {cancelError && <div className="alert alert-danger py-2">{errorText(t, cancelError)}</div>}

      {reservations && reservations.length > 0 && (
        <div className="row g-2">
          {reservations.map((reservation) => (
            <div key={reservation.id} className="col-md-6 col-lg-4">
              <div className="reservation-item d-flex align-items-center gap-3">
                <div>
                  <div className="fw-semibold">{formatTimeRange(reservation.startsAt, reservation.endsAt, t('locale'))}</div>
                  <small className="text-secondary">
                    {reservation.chargerName}, {reservation.chargerLocation}
                  </small>
                </div>
                <button
                  type="button"
                  className="btn btn-sm btn-outline-danger ms-auto"
                  disabled={cancellingId === reservation.id}
                  onClick={() => handleCancel(reservation.id)}
                >
                  {cancellingId === reservation.id ? t('booking.cancelling') : t('booking.cancel')}
                </button>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}
