interface ApiError {
  code: string
  message: string
}

export interface ApiResult<T> {
  success: boolean
  errors: ApiError[]
  data: T | null
}
