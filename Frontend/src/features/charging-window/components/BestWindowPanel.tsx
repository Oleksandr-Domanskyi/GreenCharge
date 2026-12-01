import { useState } from 'react'
import { RequestStatus } from '../../../components/RequestStatus'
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

  return (
    <div className="d-flex flex-wrap align-items-center gap-3">
      <div className="me-lg-3">
        <h3 className="h6 mb-0">Best time to charge</h3>
        <span className="small text-secondary">Cleanest hours tomorrow and the day after</span>
      </div>

      <select
        className="form-select"
        style={{ width: 'auto' }}
        aria-label="Charging time"
        value={hours}
        onChange={(event) => setHours(Number(event.target.value))}
      >
        {hourOptions.map((option) => (
          <option key={option} value={option}>
            {option} {option === 1 ? 'hour' : 'hours'}
          </option>
        ))}
      </select>

      <div className="me-auto">
        {bestWindow && !isLoading ? (
          <>
            <div className="fw-semibold">{formatTimeRange(bestWindow.startsAt, bestWindow.endsAt)}</div>
            <div className="small text-success">{formatPercent(bestWindow.cleanEnergyPercentage)} clean energy on average</div>
          </>
        ) : (
          <RequestStatus isLoading={isLoading} error={error} loadingText="Looking for the cleanest hours…" />
        )}
      </div>

      <button
        type="button"
        className="btn btn-success"
        disabled={!bestWindow || isLoading}
        onClick={() => bestWindow && onReserve(bestWindow, hours)}
      >
        Reserve this time
      </button>
    </div>
  )
}
