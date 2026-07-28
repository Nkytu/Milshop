import { useState, useEffect } from 'react'
import Header from '../components/Header'
import Footer from '../components/Footer'
import ProductCard from '../components/ProductCard'
import type { Produto } from '../../domain/produto'
import { apiListFavoritos, apiRemoveFavorito } from '../../infrastructure/api/apiClient'

export default function FavoritosPage() {
  const [produtos, setProdutos] = useState<Produto[]>([])
  const [loading, setLoading] = useState(true)

  async function carregar() {
    setLoading(true)
    try {
      const data = await apiListFavoritos()
      setProdutos(Array.isArray(data) ? data : [])
    } catch {
      setProdutos([])
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { carregar() }, [])

  async function handleToggleFavorite(produtoId: string) {
    try {
      await apiRemoveFavorito(produtoId)
      setProdutos(prev => prev.filter(p => p.id !== produtoId))
    } catch {
      // silent
    }
  }

  return (
    <>
      <Header />
      <main className="container" style={{ justifyContent: 'center' }}>
        <div className="profile-card">
          <h2>Meus Favoritos</h2>
          {loading ? (
            <p className="empty-state">Carregando...</p>
          ) : produtos.length === 0 ? (
            <p className="empty-state">Você ainda não tem produtos favoritos.</p>
          ) : (
            <div className="product-grid">
              {produtos.map(p => (
                <ProductCard
                  key={p.id}
                  produto={p}
                  favoritado={true}
                  onToggleFavorite={(id) => handleToggleFavorite(id)}
                />
              ))}
            </div>
          )}
        </div>
      </main>
      <Footer />
    </>
  )
}
