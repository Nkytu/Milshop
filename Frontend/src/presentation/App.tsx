import { Routes, Route, Navigate } from 'react-router-dom'
import LoginPage from './pages/LoginPage'
import HomePage from './pages/HomePage'
import ProfilePage from './pages/ProfilePage'
import AnunciarPage from './pages/AnunciarPage'
import MeusAnunciosPage from './pages/MeusAnunciosPage'
import EditarAnuncioPage from './pages/EditarAnuncioPage'
import FavoritosPage from './pages/FavoritosPage'
import ProdutoPage from './pages/ProdutoPage'
import { isAuthenticated } from '../infrastructure/auth/authStorage'

function ProtectedRoute({ children }: { children: React.ReactNode }) {
  if (!isAuthenticated()) return <Navigate to="/" replace />
  return <>{children}</>
}

function PublicRoute({ children }: { children: React.ReactNode }) {
  if (isAuthenticated()) return <Navigate to="/home" replace />
  return <>{children}</>
}

export default function App() {
  return (
    <Routes>
      <Route path="/" element={<PublicRoute><LoginPage /></PublicRoute>} />
      <Route path="/home" element={<ProtectedRoute><HomePage /></ProtectedRoute>} />
      <Route path="/anunciar" element={<ProtectedRoute><AnunciarPage /></ProtectedRoute>} />
      <Route path="/perfil" element={<ProtectedRoute><ProfilePage /></ProtectedRoute>} />
      <Route path="/meus-anuncios" element={<ProtectedRoute><MeusAnunciosPage /></ProtectedRoute>} />
      <Route path="/favoritos" element={<ProtectedRoute><FavoritosPage /></ProtectedRoute>} />
      <Route path="/produto/:id" element={<ProtectedRoute><ProdutoPage /></ProtectedRoute>} />
      <Route path="/editar-anuncio/:id" element={<ProtectedRoute><EditarAnuncioPage /></ProtectedRoute>} />
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}
