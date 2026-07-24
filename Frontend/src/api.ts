export const API = '/api';

export async function apiFetch<T>(path: string, options?: RequestInit): Promise<T> {
  const res = await fetch(API + path, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...options?.headers,
    },
  });
  const data = await res.json();
  if (!res.ok) throw data;
  return data as T;
}

export async function apiFetchAuth<T>(path: string, options?: RequestInit): Promise<T> {
  const token = localStorage.getItem('jwt');
  const res = await fetch(API + path, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: 'Bearer ' + token } : {}),
      ...options?.headers,
    },
  });
  const data = await res.json();
  if (!res.ok) throw data;
  return data as T;
}
