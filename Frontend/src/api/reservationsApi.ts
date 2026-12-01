import type { NewReservation, Reservation } from '../types/reservations'
import { request } from './client'

export const getMyReservations = () => request<Reservation[]>('/api/reservations/my')

export function getReservationsInPeriod(from: Date, to: Date, chargerId?: string) {
  const query = new URLSearchParams({ from: from.toISOString(), to: to.toISOString() })
  if (chargerId) {
    query.set('chargerId', chargerId)
  }
  return request<Reservation[]>(`/api/reservations?${query}`)
}

export const createReservation = (reservation: NewReservation) =>
  request<Reservation>('/api/reservations', { method: 'POST', body: JSON.stringify(reservation) })

export const cancelReservation = (id: string) => request<null>(`/api/reservations/${id}`, { method: 'DELETE' })
