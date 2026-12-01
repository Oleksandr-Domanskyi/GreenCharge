import { getMyReservations } from '../../../api/reservationsApi'
import { useRequest } from '../../../hooks/useRequest'

export const useMyReservations = () => useRequest(getMyReservations)
