import { useCallback } from 'react'
import { getBestWindow } from '../../../api/energyApi'
import { useRequest } from '../../../hooks/useRequest'

export function useBestWindow(hours: number) {
  const load = useCallback(() => getBestWindow(hours), [hours])
  return useRequest(load)
}
