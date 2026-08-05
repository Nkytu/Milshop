import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { apiFetch } from '../../infrastructure/api/apiClient'
import { setToken } from '../../infrastructure/auth/authStorage'
import { maskCPF, maskTelefone, maskCEP, onlyDigits, isValidCPF, isValidTelefone, isValidCEP, maskData } from '../../application/services/formatService'

interface AuthResponse {
  token: string
  email: string
  nome: string
}

export default function LoginPage() {
  const navigate = useNavigate()
  const [tab, setTab] = useState<'login' | 'register'>('login')

  const [loginEmail, setLoginEmail] = useState('')
  const [step, setStep] = useState<'email' | 'token'>('email')
  const [loginToken, setLoginToken] = useState('')
  const [remember, setRemember] = useState(false)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const [reg, setReg] = useState({
    email: '', nome: '', cpf: '', dataNascimento: '', sexo: '', telefone: '',
    cep: '', rua: '', numero: '', bairro: '', complemento: '',
  })

  function onAuthSuccess(data: AuthResponse) {
    setToken(data.token, remember)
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

  function validateReg(): string | null {
    if (!isValidCPF(reg.cpf)) return 'Insira um CPF válido'
    if (!isValidTelefone(reg.telefone)) return 'Telefone inválido. Use DDD + número.'
    if (!isValidCEP(reg.cep)) return 'CEP inválido. Use 8 dígitos.'
    return null
  }

  async function handleRegister(e: React.FormEvent) {
    e.preventDefault()
    const validationError = validateReg()
    if (validationError) { setError(validationError); return }
    setLoading(true)
    setError('')
    try {
      const data = await apiFetch<AuthResponse>('/Auth/register', {
        method: 'POST',
        body: JSON.stringify({
          email: reg.email,
          nome: reg.nome,
          cpf: onlyDigits(reg.cpf),
          dataNascimento: onlyDigits(reg.dataNascimento),
          sexo: reg.sexo,
          telefone: onlyDigits(reg.telefone),
          cep: onlyDigits(reg.cep),
          rua: reg.rua,
          numeroResidencia: reg.numero,
          bairro: reg.bairro,
          complemento: reg.complemento,
        }),
      })
      if (data.email) {
        setTab('login')
        setStep('email')
        setLoginEmail(data.email)
        setError('')
      }
    } catch (err: unknown) {
      const msg = (err as { message?: string }).message
      if (msg) setError(msg)
      else if (Array.isArray(err)) setError(err.map((e: { description?: string }) => e.description).join(', ') || 'Erro ao cadastrar')
      else setError('Erro ao cadastrar')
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
        <div className="login-header">
          <div className="header-logo">
            <svg width="32" height="32" viewBox="0 0 32 32" fill="none">
              <rect x="10" y="10" width="12" height="12" rx="2" stroke="#003cff" strokeWidth="1.8" fill="none"/>
              <line x1="16" y1="7" x2="16" y2="10" stroke="#003cff" strokeWidth="1.5"/>
              <line x1="16" y1="22" x2="16" y2="25" stroke="#003cff" strokeWidth="1.5"/>
              <line x1="7" y1="16" x2="10" y2="16" stroke="#003cff" strokeWidth="1.5"/>
              <line x1="22" y1="16" x2="25" y2="16" stroke="#003cff" strokeWidth="1.5"/>
              <circle cx="16" cy="16" r="3" fill="#003cff"/>
            </svg>
            MILSHOP
          </div>
          <p className="subtitle">Painel de autenticação</p>
        </div>

        <div className="login-card">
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
                  <button type="submit" className="btn-primary" disabled={loading}>{loading ? 'Enviando...' : 'Enviar código'}</button>
                </form>
              ) : (
                <>
                  <p className="login-code-info">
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
                    <div className="form-group" style={{ flexDirection: 'row', alignItems: 'center', gap: '0.5rem' }}>
                      <input type="checkbox" id="remember" checked={remember} onChange={e => setRemember(e.target.checked)} style={{ width: 'auto' }} />
                      <label htmlFor="remember" style={{ margin: 0, textTransform: 'none', letterSpacing: 0 }}>Manter login</label>
                    </div>
                    <button type="submit" className="btn-primary" disabled={loading}>{loading ? 'Validando...' : 'Entrar'}</button>
                  </form>
                  <button className="btn-outline" onClick={() => { setStep('email'); setError('') }}>Alterar e-mail</button>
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
                <label htmlFor="regCPF">CPF *</label>
                <input type="text" id="regCPF" required maxLength={14} placeholder="000.000.000-00" value={reg.cpf} onChange={e => setReg({ ...reg, cpf: maskCPF(e.target.value) })} />
              </div>
              <div className="form-group">
                <label htmlFor="regDataNascimento">Data de Nascimento *</label>
                <input type="text" id="regDataNascimento" required maxLength={10} inputMode="numeric" placeholder="dd/mm/aaaa" value={reg.dataNascimento} onChange={e => setReg({ ...reg, dataNascimento: maskData(e.target.value) })} />
              </div>
              <div className="form-group">
                <label htmlFor="regSexo">Sexo *</label>
                <select id="regSexo" required value={reg.sexo} onChange={e => setReg({ ...reg, sexo: e.target.value })}>
                  <option value="">Selecione</option>
                  <option value="Masculino">Masculino</option>
                  <option value="Feminino">Feminino</option>
                  <option value="Outro">Outro</option>
                </select>
              </div>
              <div className="form-group">
                <label htmlFor="regTelefone">Telefone *</label>
                <input type="tel" id="regTelefone" required maxLength={16} placeholder="(11) 99999-0000" value={reg.telefone} onChange={e => setReg({ ...reg, telefone: maskTelefone(e.target.value) })} />
              </div>
              <div className="form-group">
                <label htmlFor="regCEP">CEP *</label>
                <input type="text" id="regCEP" required maxLength={9} placeholder="00000-000" value={reg.cep} onChange={e => setReg({ ...reg, cep: maskCEP(e.target.value) })} />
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
              <div className="form-group" style={{ flexDirection: 'row', alignItems: 'center', gap: '0.5rem', marginTop: '0.5rem' }}>
                <input type="checkbox" id="rememberReg" checked={remember} onChange={e => setRemember(e.target.checked)} style={{ width: 'auto' }} />
                <label htmlFor="rememberReg" style={{ margin: 0, textTransform: 'none', letterSpacing: 0 }}>Manter login</label>
              </div>
              <button type="submit" className="btn-primary" disabled={loading}>{loading ? 'Cadastrando...' : 'Cadastrar'}</button>
            </form>
          )}

          {error && <div className="result error">{error}</div>}
        </div>
      </div>
    </div>
  )
}
