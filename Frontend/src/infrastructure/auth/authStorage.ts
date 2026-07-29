const JWT_KEY = 'jwt'

function storage() {
  return sessionStorage.getItem(JWT_KEY + '_remember') === 'true' ? localStorage : sessionStorage
}

export function getToken(): string | null {
  return localStorage.getItem(JWT_KEY) || sessionStorage.getItem(JWT_KEY)
}

export function setToken(token: string, remember: boolean = false): void {
  sessionStorage.setItem(JWT_KEY + '_remember', String(remember))
  if (remember) {
    localStorage.setItem(JWT_KEY, token)
    sessionStorage.removeItem(JWT_KEY)
  } else {
    sessionStorage.setItem(JWT_KEY, token)
    localStorage.removeItem(JWT_KEY)
  }
}

export function clearToken(): void {
  localStorage.removeItem(JWT_KEY)
  sessionStorage.removeItem(JWT_KEY)
  sessionStorage.removeItem(JWT_KEY + '_remember')
}

export function isAuthenticated(): boolean {
  return !!getToken()
}
