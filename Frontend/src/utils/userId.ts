const storageKey = 'greencharge-user-id'

// There are no accounts: each browser gets its own id, which the API reads from the X-User-Id header.
export function getUserId(): string {
  let id = localStorage.getItem(storageKey)
  if (!id) {
    id = crypto.randomUUID()
    localStorage.setItem(storageKey, id)
  }
  return id
}
