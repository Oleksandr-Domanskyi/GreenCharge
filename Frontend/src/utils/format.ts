const dayFormat = new Intl.DateTimeFormat('en-GB', { weekday: 'long', day: 'numeric', month: 'long' })
const shortDayFormat = new Intl.DateTimeFormat('en-GB', { weekday: 'short', day: 'numeric', month: 'short' })
const timeFormat = new Intl.DateTimeFormat('en-GB', { hour: '2-digit', minute: '2-digit' })
const weekdayFormat = new Intl.DateTimeFormat('en-GB', { weekday: 'short' })
const dayNumberFormat = new Intl.DateTimeFormat('en-GB', { day: 'numeric', month: 'short' })

export function formatDay(date: string): string {
  return dayFormat.format(new Date(date))
}

export function formatTimeRange(startsAt: string, endsAt: string): string {
  const start = new Date(startsAt)
  const end = new Date(endsAt)
  const startText = `${shortDayFormat.format(start)}, ${timeFormat.format(start)}`
  const endsOnSameDay = start.toDateString() === end.toDateString()
  const endText = endsOnSameDay ? timeFormat.format(end) : `${shortDayFormat.format(end)}, ${timeFormat.format(end)}`
  return `${startText} – ${endText}`
}

export function formatPercent(value: number): string {
  return `${Math.round(value)}%`
}

export function formatWeekday(date: Date): string {
  return weekdayFormat.format(date)
}

export function formatDayNumber(date: Date): string {
  return dayNumberFormat.format(date)
}
