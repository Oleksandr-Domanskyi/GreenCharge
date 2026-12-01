import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, expect, it } from 'vitest'
import { LanguageToggle } from '../../src/components/LanguageToggle'
import { DayMix } from '../../src/features/energy-mix/components/DayMix'
import i18n from '../../src/i18n'

afterEach(async () => {
  await i18n.changeLanguage('en')
  localStorage.clear()
})

const day = {
  date: '2026-12-02',
  cleanEnergyPercentage: 70,
  sources: [{ fuel: 'wind', percentage: 70 }, { fuel: 'gas', percentage: 30 }],
  intervalCount: 48,
  expectedIntervalCount: 48,
  isComplete: true,
}

it('switches the page to Polish and remembers the choice', async () => {
  render(
    <>
      <LanguageToggle />
      <DayMix title="Today" day={day} isCleanest />
    </>,
  )
  expect(screen.getByText('Wednesday 2 December')).toBeInTheDocument()

  await userEvent.click(screen.getByRole('button', { name: 'Przełącz na polski' }))

  expect(screen.getByText('Najczystszy dzień')).toBeInTheDocument()
  expect(screen.getByText('Wiatr')).toBeInTheDocument()
  expect(screen.getByText('środa, 2 grudnia')).toBeInTheDocument()
  expect(localStorage.getItem('greencharge-language')).toBe('pl')
  expect(document.documentElement.lang).toBe('pl')
})

it('uses the right Polish form of "hour"', () => {
  const t = i18n.getFixedT('pl')
  expect([1, 2, 5].map((count) => t('hours', { count }))).toEqual(['1 godzina', '2 godziny', '5 godzin'])
})
