import { useTranslation } from 'react-i18next'
import type { DailyEnergyMix } from '../../../types/energy'
import { formatDay, formatPercent } from '../../../utils/format'
import { cleanFuels, fuelColors } from '../fuels'

interface Props {
  title: string
  day: DailyEnergyMix
  isCleanest: boolean
}

export function DayMix({ title, day, isCleanest }: Props) {
  const { t } = useTranslation()
  const visibleSources = day.sources.filter((source) => source.percentage > 0)
  const fuelName = (fuel: string) => t(`fuels.${fuel}`, { defaultValue: fuel })

  return (
    <div className={`day-mix h-100 ${isCleanest ? 'is-cleanest' : ''}`}>
      <div className="d-flex align-items-start">
        <h3 className="h5 mb-0">{title}</h3>
        {isCleanest && <span className="badge text-bg-success ms-auto">{t('forecast.cleanestDay')}</span>}
      </div>
      <p className="text-secondary small">{formatDay(day.date, t('locale'))}</p>

      {day.cleanEnergyPercentage === null ? (
        <p className="text-secondary">{t('forecast.noData')}</p>
      ) : (
        <>
          <p className="mb-2">
            <span className="display-6 fw-semibold text-success">{formatPercent(day.cleanEnergyPercentage)}</span>
            <span className="text-secondary ms-2">{t('forecast.cleanEnergy')}</span>
          </p>

          <div className="progress-stacked mb-3" style={{ height: 12 }}>
            {visibleSources.map((source) => (
              <div
                key={source.fuel}
                className="progress"
                role="progressbar"
                aria-label={fuelName(source.fuel)}
                aria-valuenow={source.percentage}
                aria-valuemin={0}
                aria-valuemax={100}
                style={{ width: `${source.percentage}%` }}
              >
                <div className="progress-bar" style={{ backgroundColor: fuelColors[source.fuel] }} />
              </div>
            ))}
          </div>

          <ul className="list-unstyled small mb-0">
            {visibleSources.map((source) => (
              <li key={source.fuel} className="d-flex align-items-center py-1">
                <span className="fuel-dot me-2" style={{ backgroundColor: fuelColors[source.fuel] }} />
                <span>{fuelName(source.fuel)}</span>
                {cleanFuels.includes(source.fuel) && <span className="badge bg-body-tertiary text-body ms-2">{t('forecast.clean')}</span>}
                <span className="ms-auto">{formatPercent(source.percentage)}</span>
              </li>
            ))}
          </ul>
        </>
      )}

      {!day.isComplete && day.intervalCount > 0 && (
        <p className="text-secondary small mt-3 mb-0">
          {t('forecast.partial', { count: day.intervalCount, expected: day.expectedIntervalCount })}
        </p>
      )}
    </div>
  )
}
