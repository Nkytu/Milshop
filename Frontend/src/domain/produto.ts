export interface Produto {
  id: string
  nome: string
  descricao: string
  preco: number
  estoque: number
  categoria?: string
  cidade?: string
  tipo?: string
  destaque?: boolean
  imagens?: string
  usuarioId?: number
  criadoEm?: string
  usuario?: {
    id: number
    nome: string
    email: string
    telefone: string
    cpf: string
  }
}
