import { useState, useEffect } from 'react'
import { useParams, useNavigate, Link } from 'react-router-dom'
import Header from '../components/Header'
import Footer from '../components/Footer'
import { API, apiFetch, apiCheckFavorito, apiAddFavorito, apiRemoveFavorito, apiFetchAuthNoContent } from '../../infrastructure/api/apiClient'
import { displayPrice } from '../../application/services/priceService'
import type { Produto } from '../../domain/produto'
import { isAuthenticated } from '../../infrastructure/auth/authStorage'
import { getJwtPayload } from '../../application/services/authService'

export default function ProdutoPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const [produto, setProduto] = useState<Produto | null>(null)
  const [loading, setLoading] = useState(true)
  const [selectedImage, setSelectedImage] = useState(0)
  const [favoritado, setFavoritado] = useState(false)
  const [deleting, setDeleting] = useState(false)

  useEffect(() => {
    if (!id) return
    apiFetch<Produto>('/Produto/' + id)
      .then(setProduto)
      .catch(() => navigate('/home'))
      .finally(() => setLoading(false))
  }, [id, navigate])

  useEffect(() => {
    if (!id || !isAuthenticated()) return
    apiCheckFavorito(id).then(r => setFavoritado(r.favoritado)).catch(() => {})
  }, [id])

  async function toggleFavorite() {
    if (!id || !isAuthenticated()) return
    try {
      if (favoritado) {
        await apiRemoveFavorito(id)
        setFavoritado(false)
      } else {
        await apiAddFavorito(id)
        setFavoritado(true)
      }
    } catch { /* silent */ }
  }

  async function handleDelete() {
    if (!id || !window.confirm('Tem certeza que deseja excluir este anúncio?')) return
    setDeleting(true)
    try {
      await apiFetchAuthNoContent('/Produto/' + id, { method: 'DELETE' })
      navigate('/meus-anuncios')
    } catch {
      alert('Erro ao excluir anúncio')
    } finally {
      setDeleting(false)
    }
  }

  const currentUserId = getJwtPayload()?.nameidentifier
  const isOwner = produto?.usuarioId && currentUserId && produto.usuarioId === currentUserId

  if (loading) return (
    <>
      <Header />
      <main className="container" style={{ justifyContent: 'center' }}>
        <p className="empty-state">Carregando...</p>
      </main>
    </>
  )

  if (!produto) return (
    <>
      <Header />
      <main className="container" style={{ justifyContent: 'center' }}>
        <p className="empty-state">Produto não encontrado.</p>
      </main>
    </>
  )

  const imagens = produto.imagens ? produto.imagens.split(';').filter(Boolean) : []
  const tags = [produto.categoria, produto.cidade, produto.tipo].filter(Boolean) as string[]

  return (
    <>
      <Header />
      <main className="container">
        <div className="produto-detail">
          <div className="produto-gallery">
            {imagens.length > 0 ? (
              <>
                <div className="produto-main-image">
                  <img src={API + '/Upload/' + imagens[selectedImage]} alt={produto.nome} />
                </div>
                {imagens.length > 1 && (
                  <div className="produto-thumbnails">
                    {imagens.map((img, i) => (
                      <button
                        key={img}
                        className={'thumb' + (i === selectedImage ? ' active' : '')}
                        onClick={() => setSelectedImage(i)}
                      >
                        <img src={API + '/Upload/' + img} alt="" />
                      </button>
                    ))}
                  </div>
                )}
              </>
            ) : (
              <div className="produto-main-image empty">
                <span>Sem imagem</span>
              </div>
            )}
          </div>

          <div className="produto-info">
            <h1>{produto.nome}</h1>
            <div className="produto-price">{displayPrice(produto.preco)}</div>

            {tags.length > 0 && (
              <div className="produto-tags">
                {tags.map(t => <span key={t}>{t}</span>)}
              </div>
            )}

            <div className="produto-stock">
              {produto.estoque > 0 ? (
                <span className="in-stock">Em estoque ({produto.estoque} un.)</span>
              ) : (
                <span className="out-of-stock">Fora de estoque</span>
              )}
            </div>

            {produto.usuario && (
              <div className="produto-seller">
                <h3>Vendedor</h3>
                <p className="seller-name">{produto.usuario.nomeUsuario || produto.usuario.email}</p>
                <p className="seller-contact">Email: {produto.usuario.email}</p>
                {produto.usuario.telefone && <p className="seller-contact">Tel: {produto.usuario.telefone}</p>}
              </div>
            )}

            <div className="produto-actions">
              {isAuthenticated() && (
                <button
                  className={'btn-favorite' + (favoritado ? ' favoritado' : '')}
                  onClick={toggleFavorite}
                >
                  {favoritado ? '❤ Favoritado' : '♡ Favoritar'}
                </button>
              )}
              {isOwner && (
                <div className="owner-actions">
                  <Link to={'/editar-anuncio/' + produto.id} className="btn-edit">Editar</Link>
                  <button className="btn-delete" onClick={handleDelete} disabled={deleting}>
                    {deleting ? 'Excluindo...' : 'Excluir'}
                  </button>
                </div>
              )}
            </div>

            <div className="produto-description">
              <h3>Descrição</h3>
              <p>{produto.descricao || 'Sem descrição.'}</p>
            </div>
          </div>
        </div>
      </main>
      <Footer />
    </>
  )
}
