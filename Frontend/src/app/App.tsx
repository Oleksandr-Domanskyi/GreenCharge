import { LanguageToggle } from '../components/LanguageToggle'
import { ThemeToggle } from '../components/ThemeToggle'
import { useTranslation } from 'react-i18next'
import { HomePage } from '../pages/HomePage'

function App() {
  const { t } = useTranslation()

  return (
    <>
      <header className="border-bottom bg-body">
        <div className="container py-3 d-flex align-items-center gap-3">
          <span className="fs-4 fw-semibold text-success">GreenCharge</span>
          <span className="text-secondary d-none d-sm-inline">{t('tagline')}</span>
          <span className="ms-auto d-flex align-items-center gap-2">
            <LanguageToggle />
            <ThemeToggle />
          </span>
        </div>
      </header>
      <HomePage />
    </>
  )
}

export default App
