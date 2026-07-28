import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { apiFetch } from '../../infrastructure/api/apiClient'
import { setToken } from '../../infrastructure/auth/authStorage'

interface AuthResponse {
  token: string
  email: string
  nomeUsuario: string
}

export default function LoginPage() {
  const navigate = useNavigate()
  const [tab, setTab] = useState<'login' | 'register'>('login')

  const [loginEmail, setLoginEmail] = useState('')
  const [step, setStep] = useState<'email' | 'token'>('email')
  const [loginToken, setLoginToken] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const [reg, setReg] = useState({
    email: '', nome: '', user: '', cpf: '', telefone: '',
    cep: '', rua: '', numero: '', bairro: '', complemento: '',
  })

  function onAuthSuccess(data: AuthResponse) {
    setToken(data.token)
    navigate('/home')
  }

  async function sendToken(e: React.FormEvent) {
    e.preventDefault()
    setLoading(true)
    setError('')
    try {
      await apiFetch('/Auth/send-token', {
        method: 'POST',
        body: JSON.stringify({ email: loginEmail }),
      })
      setStep('token')
    } catch (err: unknown) {
      setError((err as { message?: string }).message || 'Erro ao enviar código')
    } finally {
      setLoading(false)
    }
  }

  async function loginWithToken(e: React.FormEvent) {
    e.preventDefault()
    setLoading(true)
    setError('')
    try {
      const data = await apiFetch<AuthResponse>('/Auth/login-with-token', {
        method: 'POST',
        body: JSON.stringify({ email: loginEmail, token: loginToken }),
      })
      onAuthSuccess(data)
    } catch (err: unknown) {
      setError((err as { message?: string }).message || 'Erro ao validar código')
    } finally {
      setLoading(false)
    }
  }

  async function handleRegister(e: React.FormEvent) {
    e.preventDefault()
    setLoading(true)
    setError('')
    try {
      const data = await apiFetch<AuthResponse>('/Auth/register', {
        method: 'POST',
        body: JSON.stringify({
          email: reg.email,
          userName: reg.user,
          nomeUsuario: reg.nome,
          cpf: reg.cpf,
          telefone: reg.telefone,
          cep: reg.cep,
          rua: reg.rua,
          numeroResidencia: reg.numero,
          bairro: reg.bairro,
          complemento: reg.complemento,
        }),
      })
      onAuthSuccess(data)
    } catch (err: unknown) {
      setError((err as { message?: string }).message || 'Erro ao cadastrar')
    } finally {
      setLoading(false)
    }
  }

  function switchTab(t: 'login' | 'register') {
    setTab(t)
    setError('')
    setStep('email')
  }

  return (
    <div className="login-page">
      <div className="container">
        <h1>Milshop</h1>
        <p className="subtitle">Painel de autenticação</p>
        <a href="/home" className="top-link">&larr; Voltar para home</a>

        <div className="card">
          <div className="tabs">
            <button className={`tab${tab === 'login' ? ' active' : ''}`} onClick={() => switchTab('login')}>Login</button>
            <button className={`tab${tab === 'register' ? ' active' : ''}`} onClick={() => switchTab('register')}>Cadastrar</button>
          </div>

          {tab === 'login' && (
            <>
              {step === 'email' ? (
                <form onSubmit={sendToken}>
                  <div className="form-group">
                    <label htmlFor="loginEmail">E-mail</label>
                    <input type="email" id="loginEmail" required placeholder="seu@email.com" value={loginEmail} onChange={e => setLoginEmail(e.target.value)} />
                  </div>
                  <button type="submit" className="btn" disabled={loading}>{loading ? 'Enviando...' : 'Enviar código'}</button>
                </form>
              ) : (
                <>
                  <p style={{ marginBottom: '0.75rem', color: 'var(--muted)', fontSize: '0.85rem' }}>
                    Código enviado para <strong>{loginEmail}</strong>.
                  </p>
                  <form onSubmit={loginWithToken}>
                    <div className="form-group">
                      <label htmlFor="loginToken">Código</label>
                      <input
                        type="text" id="loginToken" className="token-input" required maxLength={6}
                        pattern="\d{6}" inputMode="numeric" placeholder="000000"
                        value={loginToken} onChange={e => setLoginToken(e.target.value)}
                      />
                    </div>
                    <button type="submit" className="btn" disabled={loading}>{loading ? 'Validando...' : 'Entrar'}</button>
                  </form>
                  <button className="btn btn-outline" onClick={() => { setStep('email'); setError('') }} style={{ marginTop: '0.75rem' }}>Alterar e-mail</button>
                </>
              )}
            </>
          )}

          {tab === 'register' && (
            <form onSubmit={handleRegister}>
              <div className="form-group">
                <label htmlFor="regEmail">E-mail *</label>
                <input type="email" id="regEmail" required placeholder="seu@email.com" value={reg.email} onChange={e => setReg({ ...reg, email: e.target.value })} />
              </div>
              <div className="form-group">
                <label htmlFor="regNome">Nome *</label>
                <input type="text" id="regNome" required placeholder="Seu nome" value={reg.nome} onChange={e => setReg({ ...reg, nome: e.target.value })} />
              </div>
              <div className="form-group">
                <label htmlFor="regUser">Usuário *</label>
                <input type="text" id="regUser" required placeholder="Nome de usuário" value={reg.user} onChange={e => setReg({ ...reg, user: e.target.value })} />
              </div>
              <div className="form-group">
                <label htmlFor="regCPF">CPF *</label>
                <input type="text" id="regCPF" required placeholder="000.000.000-00" value={reg.cpf} onChange={e => setReg({ ...reg, cpf: e.target.value })} />
              </div>
              <div className="form-group">
                <label htmlFor="regTelefone">Telefone *</label>
                <input type="tel" id="regTelefone" required placeholder="(11) 99999-0000" value={reg.telefone} onChange={e => setReg({ ...reg, telefone: e.target.value })} />
              </div>
              <div className="form-group">
                <label htmlFor="regCEP">CEP *</label>
                <input type="text" id="regCEP" required placeholder="00000-000" value={reg.cep} onChange={e => setReg({ ...reg, cep: e.target.value })} />
              </div>
              <div className="form-group">
                <label htmlFor="regRua">Rua *</label>
                <input type="text" id="regRua" required placeholder="Nome da rua" value={reg.rua} onChange={e => setReg({ ...reg, rua: e.target.value })} />
              </div>
              <div className="form-group">
                <label htmlFor="regNumero">Número *</label>
                <input type="text" id="regNumero" required placeholder="123" value={reg.numero} onChange={e => setReg({ ...reg, numero: e.target.value })} />
              </div>
              <div className="form-group">
                <label htmlFor="regBairro">Bairro *</label>
                <input type="text" id="regBairro" required placeholder="Bairro" value={reg.bairro} onChange={e => setReg({ ...reg, bairro: e.target.value })} />
              </div>
              <div className="form-group">
                <label htmlFor="regComplemento">Complemento</label>
                <input type="text" id="regComplemento" placeholder="Apto, bloco, etc." value={reg.complemento} onChange={e => setReg({ ...reg, complemento: e.target.value })} />
              </div>
              <button type="submit" className="btn" disabled={loading}>{loading ? 'Cadastrando...' : 'Cadastrar'}</button>
            </form>
          )}

          {error && <div className="result error">{error}</div>}
        </div>
      </div>
    </div>
  )
}
