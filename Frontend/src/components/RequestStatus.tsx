import { errorText } from '../i18n/errorText'
import { useTranslation } from 'react-i18next'

interface Props {
  isLoading: boolean
  error: Error | null
  loadingText: string
}

export function RequestStatus({ isLoading, error, loadingText }: Props) {
  const { t } = useTranslation()

  if (isLoading) {
    return (
      <p className="text-secondary mb-0">
        <span className="spinner-border spinner-border-sm me-2" aria-hidden="true" />
        {loadingText}
      </p>
    )
  }
  if (error) {
    return <div className="alert alert-warning mb-0">{errorText(t, error)}</div>
  }
  return null
}
