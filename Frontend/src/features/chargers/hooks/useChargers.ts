import { getChargers } from '../../../api/chargersApi'
import { useRequest } from '../../../hooks/useRequest'

export const useChargers = () => useRequest(getChargers)
