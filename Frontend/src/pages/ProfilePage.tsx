import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import Header from '../components/Header'
import { apiFetchAuth } from '../api'
import { isAuthenticated } from '../auth'

interface Usuario {
  id: string
  email: string
  user: string
  nomeUsuario: string
  cpf: string
  dataNascimento: string
  sexo: string
  telefone: string
  contatoOpcional: string
  cep: string
  rua: string
  numeroResidencia: string
  bairro: string
  complemento: string
}

const fields: { key: keyof Usuario; label: string }[] = [
  { key: 'nomeUsuario', label: 'Nome' },
  { key: 'email', label: 'E-mail' },
  { key: 'user', label: 'Usuário' },
  { key: 'cpf', label: 'CPF' },
  { key: 'dataNascimento', label: 'Data de Nascimento' },
  { key: 'sexo', label: 'Sexo' },
  { key: 'telefone', label: 'Telefone' },
  { key: 'contatoOpcional', label: 'Contato Opcional' },
  { key: 'cep', label: 'CEP' },
  { key: 'rua', label: 'Rua' },
  { key: 'numeroResidencia', label: 'Número' },
  { key: 'bairro', label: 'Bairro' },
  { key: 'complemento', label: 'Complemento' },
]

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
                  <span className="profile-value">{(usuario[f.key] as string) || '-'}</span>
                </div>
              ))}
            </div>
          )}
        </div>
      </main>
    </>
  )
}
