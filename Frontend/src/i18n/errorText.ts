import type { TFunction } from 'i18next'
import { ApiError } from '../api/client'

export function errorText(t: TFunction, error: Error): string {
  if (error instanceof ApiError && error.code) {
    return t(`errors.${error.code}`, { defaultValue: error.message })
  }
  return error.message
}
