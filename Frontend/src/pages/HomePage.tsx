import { useState } from 'react'
import { BestWindowPanel } from '../features/charging-window/components/BestWindowPanel'
import { EnergyMixDays } from '../features/energy-mix/components/EnergyMixDays'
import { ChargerBooking } from '../features/reservations/components/ChargerBooking'
import { useBooking } from '../features/reservations/hooks/useBooking'
import { useTranslation } from 'react-i18next'
import type { ChargingWindow } from '../types/energy'
import type { ReservationDraft } from '../types/reservations'

export function HomePage() {
  const [draft, setDraft] = useState<ReservationDraft>({ startsAt: '', durationHours: 1 })
  const booking = useBooking()
  const { t } = useTranslation()

  function reserveWindow(bestWindow: ChargingWindow, hours: number) {
    setDraft({ startsAt: bestWindow.startsAt, durationHours: hours })
    document.getElementById('reserve')?.scrollIntoView({ behavior: 'smooth' })
  }

  return (
    <main className="container py-4">
      <section className="mb-5">
        <h2 className="h4">{t('forecast.title')}</h2>
        <p className="text-secondary">{t('forecast.text')}</p>
        <div className="card">
          <div className="card-body p-4">
            <EnergyMixDays />
          </div>
          <div className="card-footer card-panel p-4">
            <BestWindowPanel onReserve={reserveWindow} />
          </div>
        </div>
      </section>

      <section id="reserve" className="mb-5">
        <h2 className="h4">{t('booking.title')}</h2>
        <p className="text-secondary">{t('booking.text')}</p>
        <ChargerBooking booking={booking} draft={draft} onDraftChange={setDraft} />
      </section>
    </main>
  )
}
