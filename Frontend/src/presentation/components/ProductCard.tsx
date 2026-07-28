import { useNavigate } from 'react-router-dom'
import { API } from '../../infrastructure/api/apiClient'
import { displayPrice } from '../../application/services/priceService'
import type { Produto } from '../../domain/produto'

interface Props {
  produto: Produto
  favoritado?: boolean
  onToggleFavorite?: (produtoId: string, favoritado: boolean) => void
}

export default function ProductCard({ produto, favoritado, onToggleFavorite }: Props) {
  const navigate = useNavigate()
  const tags = [produto.categoria, produto.cidade, produto.tipo].filter(Boolean) as string[]
  const imagens = produto.imagens ? produto.imagens.split(';').filter(Boolean) : []
  const primeiraImagem = imagens[0]

  return (
    <div className="product-card" onClick={(e) => {
      if ((e.target as HTMLElement).closest('.favorite-btn')) return
      navigate('/produto/' + produto.id)
    }}>
      {primeiraImagem && (
        <div className="product-image">
          <img src={API + '/Upload/' + primeiraImagem} alt={produto.nome} />
        </div>
      )}
      <div className="product-card-header">
        <h3>{produto.nome}</h3>
        {onToggleFavorite && (
          <button
            className={'favorite-btn' + (favoritado ? ' favoritado' : '')}
            onClick={() => onToggleFavorite(produto.id, !!favoritado)}
            title={favoritado ? 'Remover dos favoritos' : 'Adicionar aos favoritos'}
          >
            {favoritado ? '❤' : '♡'}
          </button>
        )}
      </div>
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
