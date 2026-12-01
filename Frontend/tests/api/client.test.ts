import { afterEach, describe, expect, it, vi } from 'vitest'
import { request } from '../../src/api/client'

describe('request', () => {
  afterEach(() => vi.unstubAllGlobals())

  it('throws the message the API sent back', async () => {
    const body = { success: false, data: null, errors: [{ code: 'Reservation.SlotTaken', message: 'Charger is already reserved.' }] }
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(JSON.stringify(body), { status: 409 })))

    await expect(request('/api/reservations')).rejects.toThrow('Charger is already reserved.')
  })

  it('explains when the server cannot be reached', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new TypeError('Failed to fetch')))

    await expect(request('/api/chargers')).rejects.toThrow('Could not reach the server')
  })
})
