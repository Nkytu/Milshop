const JWT_KEY = 'jwt'

export function getToken(): string | null {
  return localStorage.getItem(JWT_KEY)
}

export function setToken(token: string): void {
  localStorage.setItem(JWT_KEY, token)
}

export function clearToken(): void {
  localStorage.removeItem(JWT_KEY)
}

export function isAuthenticated(): boolean {
  return !!getToken()
}
