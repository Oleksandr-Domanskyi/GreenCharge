import type { ApiResult } from '../types/api'
import { getUserId } from '../utils/userId'

const baseUrl = import.meta.env.VITE_API_URL ?? 'http://localhost:5180'

export class ApiError extends Error {
  readonly code: string | undefined

  constructor(message: string, code?: string) {
    super(message)
    this.code = code
  }
}

export async function request<T>(path: string, init: RequestInit = {}): Promise<T> {
  let response: Response
  try {
    response = await fetch(baseUrl + path, {
      ...init,
      headers: { 'Content-Type': 'application/json', 'X-User-Id': getUserId(), ...init.headers },
    })
  } catch {
    throw new ApiError('Could not reach the server. Check that the API is running.', 'Network')
  }

  const result = (await response.json().catch(() => null)) as ApiResult<T> | null
  if (!response.ok || !result?.success) {
    const message = result?.errors.map((error) => error.message).join(' ') || `Request failed (${response.status}).`
    throw new ApiError(message, result?.errors[0]?.code)
  }
  return result.data as T
}
