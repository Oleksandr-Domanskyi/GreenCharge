interface EnergySource {
  fuel: string
  percentage: number
}

export interface DailyEnergyMix {
  date: string
  cleanEnergyPercentage: number | null
  sources: EnergySource[]
  intervalCount: number
  expectedIntervalCount: number
  isComplete: boolean
}

export interface ChargingWindow {
  startsAt: string
  endsAt: string
  cleanEnergyPercentage: number
}
