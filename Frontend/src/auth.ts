const JWT_KEY = 'jwt';

export function getToken(): string | null {
  return localStorage.getItem(JWT_KEY);
}

export function setToken(token: string): void {
  localStorage.setItem(JWT_KEY, token);
}

export function clearToken(): void {
  localStorage.removeItem(JWT_KEY);
}

export function isAuthenticated(): boolean {
  return !!getToken();
}

export interface JwtPayload {
  name?: string;
  email?: string;
  nameidentifier?: string;
  [key: string]: unknown;
}

export function getJwtPayload(): JwtPayload | null {
  const token = getToken();
  if (!token) return null;
  try {
    return JSON.parse(atob(token.split('.')[1]));
  } catch {
    return null;
  }
}

export function getUserName(): string {
  const payload = getJwtPayload();
  if (!payload) return 'Usuário';
  return (
    (payload.name as string) ||
    (payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] as string) ||
    (payload['unique_name'] as string) ||
    'Usuário'
  );
}

export function getUserInitials(): string {
  return getUserName()
    .split(' ')
    .map(w => w[0])
    .filter(Boolean)
    .slice(0, 2)
    .join('')
    .toUpperCase();
}
