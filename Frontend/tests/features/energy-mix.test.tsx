import { render, screen } from '@testing-library/react'
import { expect, it, vi } from 'vitest'
import { getEnergyMix } from '../../src/api/energyApi'
import { EnergyMixDays } from '../../src/features/energy-mix/components/EnergyMixDays'
import type { DailyEnergyMix } from '../../src/types/energy'

vi.mock('../../src/api/energyApi')

const day = (date: string, clean: number): DailyEnergyMix => ({
  date,
  cleanEnergyPercentage: clean,
  sources: [
    { fuel: 'wind', percentage: clean },
    { fuel: 'gas', percentage: 100 - clean },
  ],
  intervalCount: 48,
  expectedIntervalCount: 48,
  isComplete: true,
})

it('marks the day with the most clean energy', async () => {
  vi.mocked(getEnergyMix).mockResolvedValue([day('2026-12-01', 50), day('2026-12-02', 80), day('2026-12-03', 60)])

  render(<EnergyMixDays />)

  const badge = await screen.findByText('Cleanest day')
  expect(badge.closest('.day-mix')).toHaveTextContent('Tomorrow')
  expect(screen.getAllByText('Cleanest day')).toHaveLength(1)
})
