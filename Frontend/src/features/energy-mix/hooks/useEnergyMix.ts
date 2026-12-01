import { getEnergyMix } from '../../../api/energyApi'
import { useRequest } from '../../../hooks/useRequest'

export const useEnergyMix = () => useRequest(getEnergyMix)
