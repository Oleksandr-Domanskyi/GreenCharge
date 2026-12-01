import { useState } from 'react'
import { createReservation } from '../../../api/reservationsApi'
import { errorText } from '../../../i18n/errorText'
import { useTranslation } from 'react-i18next'
import type { Charger } from '../../../types/chargers'
import type { ReservationDraft } from '../../../types/reservations'
import { addHours } from '../../../utils/dates'
import { formatTimeRange } from '../../../utils/format'

interface Props {
  charger: Charger
  draft: ReservationDraft
  hasConflict: boolean
  onReserved: () => void
}

export function BookingSummary({ charger, draft, hasConflict, onReserved }: Props) {
  const [message, setMessage] = useState<{ type: 'success' | 'danger'; text: string } | null>(null)
  const { t } = useTranslation()
  const [isSaving, setIsSaving] = useState(false)

  async function reserve() {
    setMessage(null)
    setIsSaving(true)
    try {
      await createReservation({ chargerId: charger.id, startsAt: draft.startsAt, durationHours: draft.durationHours })
      setMessage({ type: 'success', text: t('booking.reserved', { charger: charger.name }) })
      onReserved()
    } catch (requestError) {
      setMessage({ type: 'danger', text: errorText(t, requestError as Error) })
    } finally {
      setIsSaving(false)
    }
  }

  const endsAt = draft.startsAt ? addHours(new Date(draft.startsAt), draft.durationHours).toISOString() : ''

  return (
    <div>
      <div className="d-flex flex-wrap align-items-center gap-3">
        <div className="me-auto">
          {draft.startsAt ? (
            <>
              <div className="fw-semibold">{charger.name}</div>
              <div className="text-secondary">
                {formatTimeRange(draft.startsAt, endsAt, t('locale'))} · {t('hours', { count: draft.durationHours })}
              </div>
            </>
          ) : (
            <span className="text-secondary">{t('booking.pickTime')}</span>
          )}
        </div>
        <button
          type="button"
          className="btn btn-success px-4"
          disabled={!draft.startsAt || hasConflict || isSaving}
          onClick={reserve}
        >
          {isSaving ? t('booking.reserving') : t('booking.reserve')}
        </button>
      </div>

      {hasConflict && (
        <div className="alert alert-warning py-2 mt-3 mb-0">
          {t('booking.overlapWarning')}
        </div>
      )}
      {message && <div className={`alert alert-${message.type} py-2 mt-3 mb-0`}>{message.text}</div>}
    </div>
  )
}
