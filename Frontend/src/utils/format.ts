const time = { hour: '2-digit', minute: '2-digit' } as const
const shortDay = { weekday: 'short', day: 'numeric', month: 'short' } as const

export function formatDay(date: string, locale = 'en-GB'): string {
  return new Intl.DateTimeFormat(locale, { weekday: 'long', day: 'numeric', month: 'long' }).format(new Date(date))
}

export function formatTimeRange(startsAt: string, endsAt: string, locale = 'en-GB'): string {
  const dayFormat = new Intl.DateTimeFormat(locale, shortDay)
  const timeFormat = new Intl.DateTimeFormat(locale, time)
  const start = new Date(startsAt)
  const end = new Date(endsAt)
  const startText = `${dayFormat.format(start)}, ${timeFormat.format(start)}`
  const endsOnSameDay = start.toDateString() === end.toDateString()
  const endText = endsOnSameDay ? timeFormat.format(end) : `${dayFormat.format(end)}, ${timeFormat.format(end)}`
  return `${startText} – ${endText}`
}

export function formatPercent(value: number): string {
  return `${Math.round(value)}%`
}

export function formatWeekday(date: Date, locale = 'en-GB'): string {
  return new Intl.DateTimeFormat(locale, { weekday: 'short' }).format(date)
}

export function formatDayNumber(date: Date, locale = 'en-GB'): string {
  return new Intl.DateTimeFormat(locale, { day: 'numeric', month: 'short' }).format(date)
}
