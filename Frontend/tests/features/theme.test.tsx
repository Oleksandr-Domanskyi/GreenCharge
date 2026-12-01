import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, expect, it } from 'vitest'
import { ThemeToggle } from '../../src/components/ThemeToggle'

afterEach(() => localStorage.clear())

it('switches to dark mode and remembers the choice', async () => {
  localStorage.setItem('greencharge-theme', 'light')
  render(<ThemeToggle />)

  await userEvent.click(screen.getByRole('button', { name: 'Switch to dark mode' }))

  expect(document.documentElement.dataset.bsTheme).toBe('dark')
  expect(localStorage.getItem('greencharge-theme')).toBe('dark')
  expect(screen.getByRole('button', { name: 'Switch to light mode' })).toBeInTheDocument()
})
