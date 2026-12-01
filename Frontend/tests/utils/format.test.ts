import { describe, expect, it } from 'vitest'
import { formatTimeRange } from '../../src/utils/format'

describe('formatTimeRange', () => {
  it('shows the end date only when the range crosses midnight', () => {
    expect(formatTimeRange('2026-12-02T10:00:00Z', '2026-12-02T14:00:00Z')).toBe('Wed 2 Dec, 10:00 – 14:00')
    expect(formatTimeRange('2026-12-02T22:00:00Z', '2026-12-03T01:00:00Z')).toBe('Wed 2 Dec, 22:00 – Thu 3 Dec, 01:00')
  })
})
