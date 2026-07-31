import { useState, useEffect } from 'react'
import { Link } from 'react-router-dom'
import Header from '../components/Header'
import Footer from '../components/Footer'
import ProductCard from '../components/ProductCard'
import type { Produto } from '../../domain/produto'
import { apiFetchAuth, API } from '../../infrastructure/api/apiClient'
import { getToken } from '../../infrastructure/auth/authStorage'

export default function MeusAnunciosPage() {
  const [produtos, setProdutos] = useState<Produto[]>([])
  const [loading, setLoading] = useState(true)
  const [excluindo, setExcluindo] = useState<string | null>(null)

  async function carregar() {
    setLoading(true)
    try {
      const data = await apiFetchAuth<Produto[]>('/Produto/meus')
      setProdutos(Array.isArray(data) ? data : [])
    } catch {
      setProdutos([])
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { carregar() }, [])

  async function excluir(id: string) {
    if (!confirm('Tem certeza que deseja excluir este anúncio?')) return
    setExcluindo(id)
    try {
      const token = getToken()
      const res = await fetch(API + '/Produto/' + id, {
        method: 'DELETE',
        headers: {
          'Content-Type': 'application/json',
          ...(token ? { Authorization: 'Bearer ' + token } : {}),
        },
      })
      if (!res.ok) throw new Error('Erro ao excluir')
      setProdutos(prev => prev.filter(p => p.id !== id))
    } catch {
      alert('Erro ao excluir anúncio.')
    } finally {
      setExcluindo(null)
    }
  }

  return (
    <>
      <Header />
      <main className="container" style={{ justifyContent: 'center' }}>
        <div className="profile-card">
          <h2>Meus Anúncios</h2>
          {loading ? (
            <p className="empty-state">Carregando...</p>
          ) : produtos.length === 0 ? (
            <p className="empty-state">Você ainda não criou nenhum anúncio.</p>
          ) : (
            <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
              {produtos.map(p => (
                <div key={p.id} className="product-card" style={{ position: 'relative' }}>
                  <ProductCard produto={p} />
                  <div style={{ position: 'absolute', top: '0.5rem', right: '0.5rem', display: 'flex', gap: '0.3rem' }}>
                    <Link
                      to={'/editar-anuncio/' + p.id}
                      style={{
                        background: '#1d237c',
                        color: '#fff',
                        border: 'none',
                        borderRadius: '6px',
                        padding: '0.3rem 0.7rem',
                        fontSize: '0.8rem',
                        cursor: 'pointer',
                        textDecoration: 'none',
                      }}
                    >
                      Editar
                    </Link>
                    <button
                      className="btn-delete"
                      onClick={() => excluir(p.id)}
                      disabled={excluindo === p.id}
                      style={{
                        background: '#ef4444',
                        color: '#fff',
                        border: 'none',
                        borderRadius: '6px',
                        padding: '0.3rem 0.7rem',
                        fontSize: '0.8rem',
                        cursor: 'pointer',
                      }}
                    >
                      {excluindo === p.id ? 'Excluindo...' : 'Excluir'}
                    </button>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </main>
      <Footer />
    </>
  )
}
