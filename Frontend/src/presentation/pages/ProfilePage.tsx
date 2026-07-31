import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import Header from '../components/Header'
import Footer from '../components/Footer'
import { apiFetchAuth } from '../../infrastructure/api/apiClient'
import { isAuthenticated } from '../../infrastructure/auth/authStorage'
import type { Usuario } from '../../domain/usuario'
import { formatDate } from '../../application/services/formatService'

const fields: { key: keyof Usuario; label: string }[] = [
  { key: 'nomeUsuario', label: 'Nome' },
  { key: 'email', label: 'E-mail' },
  { key: 'cpf', label: 'CPF' },
  { key: 'dataNascimento', label: 'Data de Nascimento' },
  { key: 'sexo', label: 'Sexo' },
  { key: 'telefone', label: 'Telefone' },
  { key: 'cep', label: 'CEP' },
  { key: 'rua', label: 'Rua' },
  { key: 'numeroResidencia', label: 'Número' },
  { key: 'bairro', label: 'Bairro' },
  { key: 'complemento', label: 'Complemento' },
]

function displayValue(usuario: Usuario, key: keyof Usuario): string {
  const value = (usuario[key] as string) || '-'
  if (value === '-') return value
  return key === 'dataNascimento' ? formatDate(value) : value
}

export default function ProfilePage() {
  const navigate = useNavigate()
  const [usuario, setUsuario] = useState<Usuario | null>(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    if (!isAuthenticated()) { navigate('/'); return }
    apiFetchAuth<Usuario>('/Usuario/me')
      .then(setUsuario)
      .catch(() => navigate('/'))
      .finally(() => setLoading(false))
  }, [navigate])

  return (
    <>
      <Header />
      <main className="container" style={{ justifyContent: 'center' }}>
        <div className="profile-card">
          <h2>Meu Perfil</h2>
          {loading ? (
            <p className="empty-state">Carregando...</p>
          ) : !usuario ? (
            <p className="empty-state">Erro ao carregar perfil.</p>
          ) : (
            <div className="profile-fields">
              {fields.map(f => (
                <div key={f.key} className="profile-field">
                  <span className="profile-label">{f.label}</span>
                  <span className="profile-value">{displayValue(usuario, f.key)}</span>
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
