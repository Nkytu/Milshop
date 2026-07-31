import { useState, useEffect, useRef } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import Header from '../components/Header'
import Footer from '../components/Footer'
import { apiFetchAuth, API } from '../../infrastructure/api/apiClient'
import { getToken } from '../../infrastructure/auth/authStorage'
import { formatPrice, parsePrice } from '../../application/services/priceService'

interface ProdutoForm {
  nome: string
  descricao: string
  preco: string
  estoque: string
  categoria: string
  cidade: string
  tipo: string
}

export default function EditarAnuncioPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const fileRef = useRef<HTMLInputElement>(null)
  const [form, setForm] = useState<ProdutoForm>({
    nome: '', descricao: '', preco: '', estoque: '',
    categoria: '', cidade: '', tipo: '',
  })
  const [imagensExistentes, setImagensExistentes] = useState<string[]>([])
  const [novosArquivos, setNovosArquivos] = useState<File[]>([])
  const [novosPreviews, setNovosPreviews] = useState<string[]>([])
  const [carregando, setCarregando] = useState(true)
  const [erro, setErro] = useState('')
  const [sucesso, setSucesso] = useState('')
  const [enviando, setEnviando] = useState(false)

  useEffect(() => {
    if (!id) return
    apiFetchAuth<{
      id: string, nome: string, descricao: string, preco: number,
      estoque: number, categoria?: string, cidade?: string, tipo?: string, imagens?: string
    }>('/Produto/' + id)
      .then(data => {
        const precoStr = data.preco.toFixed(2).replace('.', ',')
        setForm({
          nome: data.nome,
          descricao: data.descricao,
          preco: precoStr,
          estoque: String(data.estoque),
          categoria: data.categoria || '',
          cidade: data.cidade || '',
          tipo: data.tipo || '',
        })
        setImagensExistentes(data.imagens ? data.imagens.split(';').filter(Boolean) : [])
      })
      .catch(() => { setErro('Anúncio não encontrado.'); setTimeout(() => navigate('/meus-anuncios'), 2000) })
      .finally(() => setCarregando(false))
  }, [id, navigate])

  function alterar(e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>) {
    const { name, value } = e.target
    setForm({ ...form, [name]: name === 'preco' ? formatPrice(value) : value })
  }

  function selecionarArquivos(e: React.ChangeEvent<HTMLInputElement>) {
    const files = Array.from(e.target.files || [])
    setNovosArquivos(files)
    setNovosPreviews(files.map(f => URL.createObjectURL(f)))
  }

  function removerExistente(i: number) {
    setImagensExistentes(prev => prev.filter((_, idx) => idx !== i))
  }

  async function submit(e: React.FormEvent) {
    e.preventDefault()
    setErro('')
    setSucesso('')

    if (!form.nome.trim() || !form.descricao.trim() || !form.preco || !form.estoque) {
      setErro('Preencha todos os campos obrigatórios.')
      return
    }

    const preco = parsePrice(form.preco)
    const estoque = parseInt(form.estoque, 10)
    if (isNaN(preco) || preco <= 0) { setErro('Preço inválido.'); return }
    if (isNaN(estoque) || estoque < 0) { setErro('Estoque inválido.'); return }

    setEnviando(true)
    try {
      let imagens = imagensExistentes.join(';')
      if (novosArquivos.length > 0) {
        const formData = new FormData()
        novosArquivos.forEach(f => formData.append('files', f))
        const token = getToken()
        const uploadRes = await fetch(API + '/Upload', {
          method: 'POST',
          headers: token ? { Authorization: 'Bearer ' + token } : {},
          body: formData,
        })
        if (!uploadRes.ok) throw new Error('Erro ao enviar imagens')
        const urls: string[] = await uploadRes.json()
        imagens = imagens ? imagens + ';' + urls.join(';') : urls.join(';')
      }

      const res = await fetch(API + '/Produto/' + id, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          ...(getToken() ? { Authorization: 'Bearer ' + getToken() } : {}),
        },
        body: JSON.stringify({
          nome: form.nome.trim(),
          descricao: form.descricao.trim(),
          preco,
          estoque,
          categoria: form.categoria.trim() || null,
          cidade: form.cidade.trim() || null,
          tipo: form.tipo.trim() || null,
          imagens: imagens || null,
        }),
      })
      if (!res.ok) throw new Error('Erro ao atualizar')
      setSucesso('Anúncio atualizado com sucesso!')
      setTimeout(() => navigate('/meus-anuncios'), 1500)
    } catch {
      setErro('Erro ao atualizar anúncio.')
    } finally {
      setEnviando(false)
    }
  }

  if (carregando) {
    return (
      <>
        <Header />
        <main className="container" style={{ justifyContent: 'center' }}>
          <p className="empty-state">Carregando...</p>
        </main>
      </>
    )
  }

  return (
    <>
      <Header />
      <main className="container" style={{ justifyContent: 'center' }}>
        <div className="anunciar-card">
          <h2>Editar Anúncio</h2>

          {erro && <div className="result error">{erro}</div>}
          {sucesso && <div className="result success">{sucesso}</div>}

          <form onSubmit={submit}>
            <div className="form-group">
              <label>Fotos (máx. 5)</label>
              <input
                ref={fileRef}
                type="file"
                accept="image/jpeg,image/png,image/webp"
                multiple
                onChange={selecionarArquivos}
                style={{ display: 'none' }}
              />
              <div className="upload-area" onClick={() => fileRef.current?.click()}>
                {imagensExistentes.length === 0 && novosPreviews.length === 0 ? (
                  <span className="upload-placeholder">Clique para selecionar imagens</span>
                ) : (
                  <div className="upload-previews">
                    {imagensExistentes.map((id, i) => (
                      <div key={`e-${i}`} className="upload-preview">
                        <img src={API + '/Upload/' + id} alt="" />
                        <button type="button" className="upload-remove" onClick={() => removerExistente(i)}>&times;</button>
                      </div>
                    ))}
                    {novosPreviews.map((url, i) => (
                      <div key={`n-${i}`} className="upload-preview">
                        <img src={url} alt="" />
                      </div>
                    ))}
                  </div>
                )}
              </div>
            </div>

            <div className="form-group">
              <label>Nome *</label>
              <input name="nome" value={form.nome} onChange={alterar} placeholder="Nome do produto" />
            </div>

            <div className="form-group">
              <label>Descrição *</label>
              <textarea name="descricao" value={form.descricao} onChange={alterar} placeholder="Descrição do produto" rows={4} />
            </div>

            <div style={{ display: 'flex', gap: '1rem' }}>
              <div className="form-group" style={{ flex: 1 }}>
                <label>Preço *</label>
                <input name="preco" type="text" inputMode="decimal" value={form.preco} onChange={alterar} placeholder="0,00" />
              </div>
              <div className="form-group" style={{ flex: 1 }}>
                <label>Estoque *</label>
                <input name="estoque" type="number" min="0" value={form.estoque} onChange={alterar} placeholder="0" />
              </div>
            </div>

            <div className="form-group">
              <label>Categoria</label>
              <select name="categoria" value={form.categoria} onChange={alterar}>
                <option value="">Selecione...</option>
                <option value="Eletrônicos">Eletrônicos</option>
                <option value="Moda">Moda</option>
                <option value="Casa e Jardim">Casa e Jardim</option>
                <option value="Esportes">Esportes</option>
                <option value="Veículos">Veículos</option>
                <option value="Serviços">Serviços</option>
                <option value="Outro">Outro</option>
              </select>
            </div>

            <div style={{ display: 'flex', gap: '1rem' }}>
              <div className="form-group" style={{ flex: 1 }}>
                <label>Cidade</label>
                <input name="cidade" value={form.cidade} onChange={alterar} placeholder="Cidade" />
              </div>
              <div className="form-group" style={{ flex: 1 }}>
                <label>Tipo</label>
                <select name="tipo" value={form.tipo} onChange={alterar}>
                  <option value="">Selecione...</option>
                  <option value="Novo">Novo</option>
                  <option value="Usado">Usado</option>
                </select>
              </div>
            </div>

            <button className="btn btn-submit" type="submit" disabled={enviando}>
              {enviando ? 'Salvando...' : 'Salvar Alterações'}
            </button>
          </form>
        </div>
      </main>
      <Footer />
    </>
  )
}
