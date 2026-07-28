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
  usuarioId?: string
  criadoEm?: string
  usuario?: {
    id: string
    nomeUsuario: string
    email: string
    telefone: string
    cpf: string
  }
}
