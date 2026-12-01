import { HomePage } from '../pages/HomePage'

function App() {
  return (
    <>
      <header className="border-bottom bg-white">
        <div className="container py-3">
          <span className="fs-4 fw-semibold text-success">GreenCharge</span>
          <span className="text-secondary ms-3 d-none d-sm-inline">Charge your EV when the UK grid is cleanest</span>
        </div>
      </header>
      <HomePage />
    </>
  )
}

export default App
