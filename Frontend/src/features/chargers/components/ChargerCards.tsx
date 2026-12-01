import type { Charger } from '../../../types/chargers'

interface Props {
  chargers: Charger[]
  selectedId: string
  onSelect: (id: string) => void
}

export function ChargerCards({ chargers, selectedId, onSelect }: Props) {
  return (
    <div className="row g-2">
      {chargers.map((charger) => {
        const isSelected = charger.id === selectedId
        return (
          <div key={charger.id} className="col-sm-4">
            <button
              type="button"
              className={`choice-card w-100 text-start ${isSelected ? 'is-selected' : ''}`}
              aria-pressed={isSelected}
              onClick={() => onSelect(charger.id)}
            >
              <span className="d-block fw-semibold">{charger.name}</span>
              <span className="small text-secondary">{charger.location}</span>
            </button>
          </div>
        )
      })}
    </div>
  )
}
