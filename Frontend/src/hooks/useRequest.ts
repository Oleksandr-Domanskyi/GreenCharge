import { useCallback, useEffect, useState } from 'react'

interface Response<T> {
  load: () => Promise<T>
  version: number
  data: T | null
  error: Error | null
}


export function useRequest<T>(load: () => Promise<T>) {
  const [version, setVersion] = useState(0)
  const [response, setResponse] = useState<Response<T> | null>(null)

  useEffect(() => {
    let isCurrent = true
    load()
      .then((data) => isCurrent && setResponse({ load, version, data, error: null }))
      .catch((error: Error) => isCurrent && setResponse({ load, version, data: null, error }))
    return () => {
      isCurrent = false
    }
  }, [load, version])

  const reload = useCallback(() => setVersion((current) => current + 1), [])

  return {
    data: response?.data ?? null,
    error: response?.error ?? null,
    isLoading: response?.load !== load || response.version !== version,
    reload,
  }
}
