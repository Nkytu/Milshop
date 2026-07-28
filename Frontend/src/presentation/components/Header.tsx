import { useState, useEffect } from 'react'
import { Link } from 'react-router-dom'
import { isAuthenticated, clearToken } from '../../infrastructure/auth/authStorage'
import { getUserName, getUserInitials } from '../../application/services/authService'

export default function Header() {
  const [open, setOpen] = useState(false)

  useEffect(() => {
    const close = () => setOpen(false)
    document.addEventListener('click', close)
    return () => document.removeEventListener('click', close)
  }, [])

  function logout() {
    clearToken()
    window.location.href = '/'
  }

  return (
    <header className="header">
      <div className="header-inner">
        <Link to="/home" className="header-logo">
          <svg width="28" height="28" viewBox="0 0 32 32" fill="none">
            <rect x="10" y="10" width="12" height="12" rx="2" stroke="#003cff" strokeWidth="1.8" fill="none"/>
            <line x1="16" y1="7" x2="16" y2="10" stroke="#003cff" strokeWidth="1.5"/>
            <line x1="16" y1="22" x2="16" y2="25" stroke="#003cff" strokeWidth="1.5"/>
            <line x1="7" y1="16" x2="10" y2="16" stroke="#003cff" strokeWidth="1.5"/>
            <line x1="22" y1="16" x2="25" y2="16" stroke="#003cff" strokeWidth="1.5"/>
            <circle cx="16" cy="16" r="3" fill="#003cff"/>
          </svg>
          MILSHOP
        </Link>
        <nav className="header-nav">
          {isAuthenticated() ? (
            <div className="user-menu">
              <div
                className="user-avatar"
                title={getUserName()}
                onClick={e => { e.stopPropagation(); setOpen(!open) }}
              >
                {getUserInitials()}
                <div className={`dropdown-menu${open ? ' open' : ''}`} id="userDropdown">
                  <Link to="/home">Home</Link>
                  <Link to="/anunciar">Anunciar</Link>
                  <Link to="/meus-anuncios">Meus Anúncios</Link>
                  <Link to="/favoritos">Favoritos</Link>
                  <Link to="/perfil">Meu Perfil</Link>
                  <div className="dropdown-divider"></div>
                  <a href="#" onClick={logout} style={{ color: '#ef4444' }}>Sair</a>
                </div>
              </div>
            </div>
          ) : (
            <Link to="/" className="btn btn-outline">Entrar</Link>
          )}
        </nav>
      </div>
    </header>
  )
}
