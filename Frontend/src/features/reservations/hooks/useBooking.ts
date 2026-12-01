import { useState } from 'react'
import { addDays, startOfDay } from '../../../utils/dates'
import { useChargers } from '../../chargers/hooks/useChargers'
import { type Period, useBookedSlots } from './useBookedSlots'
import { useMyReservations } from './useMyReservations'

const bookingDays = 7

export function useBooking() {
  const chargers = useChargers()
  const [chosenChargerId, setChosenChargerId] = useState('')
  const [period] = useState<Period>(() => {
    const from = startOfDay(new Date())
    return { from, to: addDays(from, bookingDays) }
  })

  const charger = chargers.data?.find((item) => item.id === chosenChargerId) ?? chargers.data?.[0] ?? null
  const bookedSlots = useBookedSlots(period, charger?.id ?? '')
  const myReservations = useMyReservations()
  const days = Array.from({ length: bookingDays }, (_, index) => addDays(period.from, index))

  function reload() {
    bookedSlots.reload()
    myReservations.reload()
  }

  return { chargers, charger, selectCharger: setChosenChargerId, days, bookedSlots, myReservations, reload }
}

export type Booking = ReturnType<typeof useBooking>
