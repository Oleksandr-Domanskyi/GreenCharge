import { useCallback } from 'react'
import { getReservationsInPeriod } from '../../../api/reservationsApi'
import { useRequest } from '../../../hooks/useRequest'
import type { Reservation } from '../../../types/reservations'

export interface Period {
  from: Date
  to: Date
}

export function useBookedSlots(period: Period, chargerId: string) {
  const load = useCallback(
    () => (chargerId ? getReservationsInPeriod(period.from, period.to, chargerId) : Promise.resolve<Reservation[]>([])),
    [period, chargerId],
  )

  return useRequest(load)
}
