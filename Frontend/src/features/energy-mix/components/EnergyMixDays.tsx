import { RequestStatus } from '../../../components/RequestStatus'
import { useEnergyMix } from '../hooks/useEnergyMix'
import { DayMix } from './DayMix'

const dayTitles = ['Today', 'Tomorrow', 'Day after tomorrow']

export function EnergyMixDays() {
  const { data: days, error, isLoading } = useEnergyMix()
  const cleanestPercentage = Math.max(...(days ?? []).map((day) => day.cleanEnergyPercentage ?? 0))

  if (!days) {
    return <RequestStatus isLoading={isLoading} error={error} loadingText="Loading the forecast…" />
  }

  return (
    <div className="row g-3">
      {days.map((day, index) => (
        <div key={day.date} className="col-md-4">
          <DayMix
            title={dayTitles[index] ?? day.date}
            day={day}
            isCleanest={day.cleanEnergyPercentage !== null && day.cleanEnergyPercentage === cleanestPercentage}
          />
        </div>
      ))}
    </div>
  )
}
