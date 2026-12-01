interface Props {
  isLoading: boolean
  error: string | null
  loadingText: string
}

export function RequestStatus({ isLoading, error, loadingText }: Props) {
  if (isLoading) {
    return (
      <p className="text-secondary mb-0">
        <span className="spinner-border spinner-border-sm me-2" aria-hidden="true" />
        {loadingText}
      </p>
    )
  }
  if (error) {
    return <div className="alert alert-warning mb-0">{error}</div>
  }
  return null
}
