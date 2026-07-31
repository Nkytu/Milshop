import { useState, useRef, useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import Header from '../components/Header'
import Footer from '../components/Footer'
import { apiFetchAuth, API } from '../../infrastructure/api/apiClient'
import { getToken } from '../../infrastructure/auth/authStorage'
import { formatPrice, parsePrice } from '../../application/services/priceService'

export default function AnunciarPage() {
  const navigate = useNavigate()
  const timerRef = useRef<ReturnType<typeof setTimeout>>(undefined)
  const fileRef = useRef<HTMLInputElement>(null)

  useEffect(() => {
    return () => clearTimeout(timerRef.current)
  }, [])
  const [form, setForm] = useState({
    nome: '', descricao: '', preco: '', estoque: '',
    categoria: '', cidade: '', tipo: '',
  })
  const [arquivos, setArquivos] = useState<File[]>([])
  const [previews, setPreviews] = useState<string[]>([])
  const [erro, setErro] = useState('')
  const [sucesso, setSucesso] = useState('')
  const [enviando, setEnviando] = useState(false)

  function alterar(e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>) {
    const { name, value } = e.target
    setForm({ ...form, [name]: name === 'preco' ? formatPrice(value) : value })
  }

  function selecionarArquivos(e: React.ChangeEvent<HTMLInputElement>) {
    const files = Array.from(e.target.files || [])
    setArquivos(files)
    setPreviews(files.map(f => URL.createObjectURL(f)))
  }

  function removerImagem(i: number) {
    URL.revokeObjectURL(previews[i])
    const nova = arquivos.filter((_, idx) => idx !== i)
    setArquivos(nova)
    setPreviews(nova.map(f => URL.createObjectURL(f)))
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
      let imagens = ''
      if (arquivos.length > 0) {
        const formData = new FormData()
        arquivos.forEach(f => formData.append('files', f))
        const token = getToken()
        const uploadRes = await fetch(API + '/Upload', {
          method: 'POST',
          headers: token ? { Authorization: 'Bearer ' + token } : {},
          body: formData,
        })
        if (!uploadRes.ok) throw new Error('Erro ao enviar imagens')
        const urls: string[] = await uploadRes.json()
        imagens = urls.join(';')
      }

      await apiFetchAuth('/Produto', {
        method: 'POST',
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
      setSucesso('Anúncio criado com sucesso!')
      setForm({ nome: '', descricao: '', preco: '', estoque: '', categoria: '', cidade: '', tipo: '' })
      setArquivos([])
      setPreviews([])
      timerRef.current = setTimeout(() => navigate('/home'), 2000)
    } catch (err: unknown) {
      let msg = 'Erro ao criar anúncio. Tente novamente.'
      if (err && typeof err === 'object') {
        const obj = err as Record<string, unknown>
        if (typeof obj.message === 'string') msg = obj.message
        else if (typeof obj.title === 'string') msg = obj.title
        else if (typeof obj.detail === 'string') msg = obj.detail
      }
      setErro(msg)
    } finally {
      setEnviando(false)
    }
  }

  return (
    <>
      <Header />
      <main className="container" style={{ justifyContent: 'center' }}>
        <div className="anunciar-card">
          <h2>Criar Anúncio</h2>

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
                {previews.length === 0 ? (
                  <span className="upload-placeholder">Clique para selecionar imagens</span>
                ) : (
                  <div className="upload-previews">
                    {previews.map((url, i) => (
                      <div key={i} className="upload-preview">
                        <img src={url} alt="" />
                        <button type="button" className="upload-remove" onClick={() => removerImagem(i)}>&times;</button>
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
              {enviando ? 'Enviando...' : 'Anunciar'}
            </button>
          </form>
        </div>
      </main>
      <Footer />
    </>
  )
}
