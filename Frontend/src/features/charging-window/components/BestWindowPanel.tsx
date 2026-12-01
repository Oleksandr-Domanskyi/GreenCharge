import { useState } from 'react'
import { RequestStatus } from '../../../components/RequestStatus'
import { useTranslation } from 'react-i18next'
import type { ChargingWindow } from '../../../types/energy'
import { formatPercent, formatTimeRange } from '../../../utils/format'
import { useBestWindow } from '../hooks/useBestWindow'

const hourOptions = [1, 2, 3, 4, 5, 6]

interface Props {
  onReserve: (bestWindow: ChargingWindow, hours: number) => void
}

export function BestWindowPanel({ onReserve }: Props) {
  const [hours, setHours] = useState(3)
  const { data: bestWindow, error, isLoading } = useBestWindow(hours)
  const { t } = useTranslation()

  return (
    <div className="d-flex flex-wrap align-items-center gap-3">
      <div className="me-lg-3">
        <h3 className="h6 mb-0">{t('bestWindow.title')}</h3>
        <span className="small text-secondary">{t('bestWindow.text')}</span>
      </div>

      <select
        className="form-select"
        style={{ width: 'auto' }}
        aria-label={t('bestWindow.chargingTime')}
        value={hours}
        onChange={(event) => setHours(Number(event.target.value))}
      >
        {hourOptions.map((option) => (
          <option key={option} value={option}>
            {t('hours', { count: option })}
          </option>
        ))}
      </select>

      <div className="me-auto">
        {bestWindow && !isLoading ? (
          <>
            <div className="fw-semibold">{formatTimeRange(bestWindow.startsAt, bestWindow.endsAt, t('locale'))}</div>
            <div className="small text-success">{t('bestWindow.cleanOnAverage', { percent: formatPercent(bestWindow.cleanEnergyPercentage) })}</div>
          </>
        ) : (
          <RequestStatus isLoading={isLoading} error={error} loadingText={t('bestWindow.loading')} />
        )}
      </div>

      <button
        type="button"
        className="btn btn-success"
        disabled={!bestWindow || isLoading}
        onClick={() => bestWindow && onReserve(bestWindow, hours)}
      >
        {t('bestWindow.reserve')}
      </button>
    </div>
  )
}
