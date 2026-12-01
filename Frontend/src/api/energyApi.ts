import type { ChargingWindow, DailyEnergyMix } from '../types/energy'
import { request } from './client'

export const getEnergyMix = () => request<DailyEnergyMix[]>('/api/energy/mix')

export const getBestWindow = (hours: number) => request<ChargingWindow>(`/api/energy/best-window?hours=${hours}`)
