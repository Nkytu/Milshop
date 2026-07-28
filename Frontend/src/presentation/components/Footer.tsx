import { getContatoEmpresa } from '../../application/services/footerService'

export default function Footer() {
  const contato = getContatoEmpresa()

  return (
    <footer className="footer">
      <div className="footer-inner">
        <div className="footer-brand">
          <div className="footer-logo">
            <svg width="24" height="24" viewBox="0 0 32 32" fill="none">
              <rect x="10" y="10" width="12" height="12" rx="2" stroke="#ffe600" strokeWidth="1.8" fill="none"/>
              <line x1="16" y1="7" x2="16" y2="10" stroke="#ffe600" strokeWidth="1.5"/>
              <line x1="16" y1="22" x2="16" y2="25" stroke="#ffe600" strokeWidth="1.5"/>
              <line x1="7" y1="16" x2="10" y2="16" stroke="#ffe600" strokeWidth="1.5"/>
              <line x1="22" y1="16" x2="25" y2="16" stroke="#ffe600" strokeWidth="1.5"/>
              <circle cx="16" cy="16" r="3" fill="#ffe600"/>
            </svg>
            MILSHOP
          </div>
          <p className="footer-tagline">Marketplace de confiança</p>
        </div>
        <div className="footer-section">
          <h4>Contato</h4>
          <p>{contato.email}</p>
          <p>{contato.telefone}</p>
          <p>{contato.endereco}</p>
          <p>CNPJ: {contato.cnpj}</p>
        </div>
        <div className="footer-section">
          <h4>Redes Sociais</h4>
          <p>Instagram: {contato.redesSociais.instagram}</p>
          <p>Facebook: {contato.redesSociais.facebook}</p>
          <p>WhatsApp: {contato.redesSociais.whatsapp}</p>
        </div>
      </div>
      <div className="footer-bottom">
        <p>&copy; {new Date().getFullYear()} Milshop. Todos os direitos reservados.</p>
      </div>
    </footer>
  )
}
