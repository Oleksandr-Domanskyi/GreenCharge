import { useTranslation } from 'react-i18next'

export function LanguageToggle() {
  const { t, i18n } = useTranslation()
  const toggleLanguage = () => i18n.changeLanguage(i18n.resolvedLanguage === 'pl' ? 'en' : 'pl')

  return (
    <button
      type="button"
      className="btn btn-sm btn-outline-secondary fw-semibold"
      aria-label={t('language.switch')}
      title={t('language.switch')}
      onClick={toggleLanguage}
    >
      {t('language.button')}
    </button>
  )
}
