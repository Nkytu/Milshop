import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import Header from '../components/Header'
import Footer from '../components/Footer'
import {
  apiFetchAuth,
  apiAtualizarPerfil,
  apiExcluirConta,
  type UsuarioUpdateRequest,
} from '../../infrastructure/api/apiClient'
import { clearToken, isAuthenticated } from '../../infrastructure/auth/authStorage'
import type { Usuario } from '../../domain/usuario'
import { formatDate } from '../../application/services/formatService'

const editFields: { key: keyof Omit<Usuario, 'id' | 'email'>; label: string }[] = [
  { key: 'nomeUsuario', label: 'Nome' },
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

export default function ProfilePage() {
  const navigate = useNavigate()
  const [usuario, setUsuario] = useState<Usuario | null>(null)
  const [loading, setLoading] = useState(true)
  const [editing, setEditing] = useState(false)
  const [saving, setSaving] = useState(false)
  const [form, setForm] = useState<UsuarioUpdateRequest | null>(null)
  const [error, setError] = useState('')

  useEffect(() => {
    if (!isAuthenticated()) { navigate('/'); return }
    apiFetchAuth<Usuario>('/Usuario/me')
      .then(setUsuario)
      .catch(() => navigate('/'))
      .finally(() => setLoading(false))
  }, [navigate])

  function startEditing() {
    if (!usuario) return
    setForm({
      nomeUsuario: usuario.nomeUsuario,
      cpf: usuario.cpf,
      dataNascimento: usuario.dataNascimento,
      sexo: usuario.sexo,
      telefone: usuario.telefone,
      cep: usuario.cep,
      rua: usuario.rua,
      numeroResidencia: usuario.numeroResidencia,
      bairro: usuario.bairro,
      complemento: usuario.complemento,
    })
    setError('')
    setEditing(true)
  }

  function cancelEdit() {
    setEditing(false)
    setForm(null)
    setError('')
  }

  async function handleSave() {
    if (!form) return
    setSaving(true)
    setError('')
    try {
      const atualizado = await apiAtualizarPerfil(form)
      setUsuario(atualizado)
      setEditing(false)
      setForm(null)
    } catch {
      setError('Não foi possível salvar os dados. Tente novamente.')
    } finally {
      setSaving(false)
    }
  }

  async function handleExcluirConta() {
    const confirmado = window.confirm('Tem certeza que deseja excluir sua conta? Essa ação não pode ser desfeita.')
    if (!confirmado) return

    try {
      await apiExcluirConta()
      clearToken()
      navigate('/')
    } catch {
      window.alert('Não foi possível excluir a conta. Tente novamente.')
    }
  }

  function displayValue(key: string): string {
    if (!usuario) return '-'
    const value = (usuario[key as keyof Usuario] as string) || '-'
    if (value === '-') return value
    return key === 'dataNascimento' ? formatDate(value) : value
  }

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
          ) : !editing ? (
            <>
              <div className="profile-fields">
                <div className="profile-field">
                  <span className="profile-label">E-mail</span>
                  <span className="profile-value">{usuario.email || '-'}</span>
                </div>
                {editFields.map(f => (
                  <div key={f.key} className="profile-field">
                    <span className="profile-label">{f.label}</span>
                    <span className="profile-value">{displayValue(f.key)}</span>
                  </div>
                ))}
              </div>
              <div className="profile-actions">
                <button className="btn-primary-profile" onClick={startEditing}>Editar</button>
                <button className="btn-danger" onClick={handleExcluirConta}>Excluir Conta</button>
              </div>
            </>
          ) : (
            <>
              <div className="profile-form">
                {editFields.map(f => (
                  <div key={f.key} className="form-group">
                    <label>{f.label}</label>
                    <input
                      type="text"
                      value={form?.[f.key] ?? ''}
                      onChange={e => setForm(prev => prev ? { ...prev, [f.key]: e.target.value } : prev)}
                    />
                  </div>
                ))}
              </div>
              {error && <p className="form-error">{error}</p>}
              <div className="profile-actions">
                <button className="btn-primary-profile" onClick={handleSave} disabled={saving}>
                  {saving ? 'Salvando...' : 'Salvar'}
                </button>
                <button className="btn-outline-profile" onClick={cancelEdit} disabled={saving}>Cancelar</button>
              </div>
            </>
          )}
        </div>
      </main>
      <Footer />
    </>
  )
}
