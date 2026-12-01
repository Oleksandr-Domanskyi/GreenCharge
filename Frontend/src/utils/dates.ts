const hourMs = 60 * 60 * 1000

export function addHours(date: Date, hours: number): Date {
  return new Date(date.getTime() + hours * hourMs)
}

export function addDays(date: Date, days: number): Date {
  const result = new Date(date)
  result.setDate(result.getDate() + days)
  return result
}

export function startOfDay(date: Date): Date {
  const result = new Date(date)
  result.setHours(0, 0, 0, 0)
  return result
}

export function overlaps(start: Date, end: Date, otherStart: Date, otherEnd: Date): boolean {
  return start < otherEnd && otherStart < end
}

export function hoursBetween(start: Date, end: Date): number {
  return (end.getTime() - start.getTime()) / hourMs
}

// How many hours of [start, end) fall inside [from, to).
export function hoursWithin(start: Date, end: Date, from: Date, to: Date): number {
  const overlapStart = start > from ? start : from
  const overlapEnd = end < to ? end : to
  return overlapEnd > overlapStart ? hoursBetween(overlapStart, overlapEnd) : 0
}
