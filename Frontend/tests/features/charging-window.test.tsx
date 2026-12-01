import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { expect, it, vi } from 'vitest'
import { getBestWindow } from '../../src/api/energyApi'
import { BestWindowPanel } from '../../src/features/charging-window/components/BestWindowPanel'

vi.mock('../../src/api/energyApi')

it('finds the window for the chosen hours and passes it on to booking', async () => {
  const bestWindow = { startsAt: '2026-12-02T02:00:00Z', endsAt: '2026-12-02T04:00:00Z', cleanEnergyPercentage: 85 }
  vi.mocked(getBestWindow).mockResolvedValue(bestWindow)
  const onReserve = vi.fn()
  render(<BestWindowPanel onReserve={onReserve} />)

  await userEvent.selectOptions(screen.getByLabelText('Charging time'), '2')

  expect(await screen.findByText('Wed 2 Dec, 02:00 – 04:00')).toBeInTheDocument()
  expect(screen.getByText('85% clean energy on average')).toBeInTheDocument()
  expect(getBestWindow).toHaveBeenLastCalledWith(2)

  await userEvent.click(screen.getByRole('button', { name: 'Reserve this time' }))
  expect(onReserve).toHaveBeenCalledWith(bestWindow, 2)
})
