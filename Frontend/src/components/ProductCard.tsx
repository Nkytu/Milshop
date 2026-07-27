import { API } from '../api'
import { displayPrice } from '../price'

export interface Produto {
  id: string
  nome: string
  descricao: string
  preco: number
  estoque: number
  categoria?: string
  cidade?: string
  tipo?: string
  imagens?: string
}

interface Props {
  produto: Produto
}

export default function ProductCard({ produto }: Props) {
  const tags = [produto.categoria, produto.cidade, produto.tipo].filter(Boolean) as string[]
  const imagens = produto.imagens ? produto.imagens.split(';').filter(Boolean) : []
  const primeiraImagem = imagens[0]

  return (
    <div className="product-card">
      {primeiraImagem && (
        <div className="product-image">
          <img src={API + '/Upload/' + primeiraImagem} alt={produto.nome} />
        </div>
      )}
      <h3>{produto.nome}</h3>
      <p className="desc">{produto.descricao || 'Sem descrição'}</p>
      {tags.length > 0 && (
        <div className="meta">
          {tags.map(t => <span key={t}>{t}</span>)}
        </div>
      )}
      <div className="bottom">
        <span className="price">{displayPrice(produto.preco)}</span>
        <span className="stock">Estoque: {produto.estoque}</span>
      </div>
    </div>
  )
}
