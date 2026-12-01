import '@testing-library/jest-dom/vitest'
import { cleanup } from '@testing-library/react'
import { afterEach, vi } from 'vitest'
import '../src/i18n'

afterEach(() => {
  cleanup()
  vi.clearAllMocks()
  vi.useRealTimers()
})
