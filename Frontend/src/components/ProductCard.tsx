export interface Produto {
  id: string
  nome: string
  descricao: string
  preco: number
  estoque: number
  categoria?: string
  cidade?: string
  tipo?: string
}

interface Props {
  produto: Produto
}

export default function ProductCard({ produto }: Props) {
  const tags = [produto.categoria, produto.cidade, produto.tipo].filter(Boolean) as string[]

  return (
    <div className="product-card">
      <h3>{produto.nome}</h3>
      <p className="desc">{produto.descricao || 'Sem descrição'}</p>
      {tags.length > 0 && (
        <div className="meta">
          {tags.map(t => <span key={t}>{t}</span>)}
        </div>
      )}
      <div className="bottom">
        <span className="price">R$ {Number(produto.preco).toFixed(2)}</span>
        <span className="stock">Estoque: {produto.estoque}</span>
      </div>
    </div>
  )
}
