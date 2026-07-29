import { useState, useEffect, useCallback } from 'react'
import Header from '../components/Header'
import Footer from '../components/Footer'
import Sidebar, { type FilterValues } from '../components/Sidebar'
import ProductCard from '../components/ProductCard'
import type { Produto } from '../../domain/produto'
import type { PagedResult } from '../../domain/pagedResult'
import Pagination from '../components/Pagination'
import { API, apiListFavoritos, apiAddFavorito, apiRemoveFavorito } from '../../infrastructure/api/apiClient'
import { isAuthenticated } from '../../infrastructure/auth/authStorage'

export default function HomePage() {
  const [produtos, setProdutos] = useState<Produto[]>([])
  const [destaques, setDestaques] = useState<Produto[]>([])
  const [loading, setLoading] = useState(true)
  const [filters, setFilters] = useState<FilterValues | null>(null)
  const [favoritosIds, setFavoritosIds] = useState<Set<string>>(new Set())
  const [page, setPage] = useState(1)
  const [totalPages, setTotalPages] = useState(1)

  const carregarFavoritos = useCallback(async () => {
    if (!isAuthenticated()) return
    try {
      const favs = await apiListFavoritos()
      setFavoritosIds(new Set(favs.map(f => f.id)))
    } catch {
      setFavoritosIds(new Set())
    }
  }, [])

  const carregarDestaques = useCallback(async () => {
    try {
      const res = await fetch(API + '/Produto/destaques')
      const data: Produto[] = await res.json()
      setDestaques(Array.isArray(data) ? data : [])
    } catch {
      setDestaques([])
    }
  }, [])

  const carregar = useCallback(async (f: FilterValues | null, p: number) => {
    setLoading(true)
    try {
      const params = new URLSearchParams()
      if (f?.pesquisa) params.set('pesquisa', f.pesquisa)
      if (f?.categoria) params.set('categoria', f.categoria)
      if (f?.cidade) params.set('cidade', f.cidade)
      if (f?.tipo) params.set('tipo', f.tipo)
      if (f?.valorMin) params.set('valorMin', f.valorMin)
      if (f?.valorMax) params.set('valorMax', f.valorMax)
      params.set('page', String(p))
      params.set('pageSize', '10')
      const qs = params.toString()
      const res = await fetch(API + '/Produto?' + qs)
      const data: PagedResult<Produto> = await res.json()
      setProdutos(Array.isArray(data.items) ? data.items : [])
      setTotalPages(data.totalPages)
    } catch {
      setProdutos([])
      setTotalPages(1)
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => { carregar(filters, page) }, [filters, page, carregar])
  useEffect(() => { carregarFavoritos() }, [carregarFavoritos])
  useEffect(() => { if (!filters) carregarDestaques() }, [filters, carregarDestaques])

  function handlePageChange(newPage: number) {
    setPage(newPage)
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  async function handleToggleFavorite(produtoId: string, favoritado: boolean) {
    try {
      if (favoritado) {
        await apiRemoveFavorito(produtoId)
        setFavoritosIds(prev => { const next = new Set(prev); next.delete(produtoId); return next })
      } else {
        await apiAddFavorito(produtoId)
        setFavoritosIds(prev => { const next = new Set(prev); next.add(produtoId); return next })
      }
    } catch {
      // silent
    }
  }

  return (
    <>
      <Header />
      <main className="container">
        <Sidebar onFilter={(f) => { setFilters(f); setPage(1) }} />
        <section className="content" id="produtos">
          {!filters && destaques.length > 0 && (
            <section className="destaque-box">
              <h2 className="section-title">Produtos em Destaque</h2>
              <div className="product-grid">
                {destaques.map(p => (
                  <ProductCard
                    key={p.id}
                    produto={p}
                    favoritado={favoritosIds.has(p.id)}
                    onToggleFavorite={handleToggleFavorite}
                  />
                ))}
              </div>
            </section>
          )}
          <h2 className="section-title">{!filters ? 'Todos os Produtos' : 'Produtos'}</h2>
          {loading ? (
            <p className="empty-state">Carregando...</p>
          ) : produtos.length === 0 ? (
            <p className="empty-state">Nenhum produto disponível no momento.</p>
          ) : (
            <div className="product-grid">
              {produtos.map(p => (
                <ProductCard
                  key={p.id}
                  produto={p}
                  favoritado={favoritosIds.has(p.id)}
                  onToggleFavorite={handleToggleFavorite}
                />
              ))}
            </div>
          )}
          <Pagination page={page} totalPages={totalPages} onPageChange={handlePageChange} />
        </section>
      </main>
      <Footer />
    </>
  )
}
