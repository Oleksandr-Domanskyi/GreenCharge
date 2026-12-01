import type { Charger } from '../types/chargers'
import { request } from './client'

export const getChargers = () => request<Charger[]>('/api/chargers')
