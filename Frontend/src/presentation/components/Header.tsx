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
        <Link to="/home" className="header-logo">Milshop</Link>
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
                  <Link to="/anunciar">Anunciar</Link>
                  <Link to="/favoritos">Favoritos</Link>
                  <Link to="/meus-anuncios">Meus Anúncios</Link>
                  <a href="/perfil">Perfil</a>
                  <div className="dropdown-divider"></div>
                  <a href="#" onClick={logout} style={{ color: '#e74c3c' }}>Sair</a>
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
