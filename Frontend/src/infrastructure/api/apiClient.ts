import { getToken } from '../auth/authStorage'
import type { Produto } from '../../domain/produto'
import type { Usuario } from '../../domain/usuario'

export const API = '/api'

async function apiFetchBody(res: Response) {
  const text = await res.text()
  return text ? JSON.parse(text) : null
}

export async function apiFetch<T>(path: string, options?: RequestInit): Promise<T> {
  const res = await fetch(API + path, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...options?.headers,
    },
  })
  const data = await apiFetchBody(res)
  if (!res.ok) throw data ?? new Error(String(res.status))
  return data as T
}

export async function apiFetchAuth<T>(path: string, options?: RequestInit): Promise<T> {
  const token = getToken()
  const res = await fetch(API + path, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: 'Bearer ' + token } : {}),
      ...options?.headers,
    },
  })
  const data = await apiFetchBody(res)
  if (!res.ok) throw data ?? new Error(String(res.status))
  return data as T
}

export async function apiFetchAuthNoContent(path: string, options?: RequestInit): Promise<void> {
  const token = getToken()
  const res = await fetch(API + path, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: 'Bearer ' + token } : {}),
      ...options?.headers,
    },
  })
  if (!res.ok) {
    const data = await res.json()
    throw data
  }
}

export async function apiCheckFavorito(produtoId: string): Promise<{ favoritado: boolean }> {
  return apiFetchAuth<{ favoritado: boolean }>('/Favorito/' + produtoId)
}

export async function apiAddFavorito(produtoId: string): Promise<void> {
  return apiFetchAuthNoContent('/Favorito/' + produtoId, { method: 'POST' })
}

export async function apiRemoveFavorito(produtoId: string): Promise<void> {
  return apiFetchAuthNoContent('/Favorito/' + produtoId, { method: 'DELETE' })
}

export async function apiListFavoritos(): Promise<Produto[]> {
  return apiFetchAuth<Produto[]>('/Favorito')
}

export async function apiExcluirConta(): Promise<void> {
  return apiFetchAuthNoContent('/Usuario/me', { method: 'DELETE' })
}

export interface UsuarioUpdateRequest {
  nomeUsuario: string
  cpf: string
  dataNascimento: string
  sexo: string
  telefone: string
  cep: string
  rua: string
  numeroResidencia: string
  bairro: string
  complemento: string
}

export async function apiAtualizarPerfil(data: UsuarioUpdateRequest): Promise<Usuario> {
  return apiFetchAuth<Usuario>('/Usuario/me', { method: 'PUT', body: JSON.stringify(data) })
}
