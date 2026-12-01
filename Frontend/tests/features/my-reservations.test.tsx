import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { expect, it, vi } from 'vitest'
import { cancelReservation } from '../../src/api/reservationsApi'
import { MyReservations } from '../../src/features/reservations/components/MyReservations'

vi.mock('../../src/api/reservationsApi')

it('cancels a reservation and asks to reload the list', async () => {
  vi.mocked(cancelReservation).mockResolvedValue(null)
  const onChanged = vi.fn()
  const reservation = {
    id: 'r1',
    chargerId: 'c1',
    chargerName: "King's Cross",
    chargerLocation: 'London',
    startsAt: '2026-12-02T10:00:00Z',
    endsAt: '2026-12-02T12:00:00Z',
  }
  render(<MyReservations reservations={[reservation]} error={null} onChanged={onChanged} />)

  await userEvent.click(screen.getByRole('button', { name: 'Cancel' }))

  expect(cancelReservation).toHaveBeenCalledWith('r1')
  expect(onChanged).toHaveBeenCalled()
})
