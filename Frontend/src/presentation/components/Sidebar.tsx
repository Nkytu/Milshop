import { useEffect, useState } from 'react'
import { API } from '../../infrastructure/api/apiClient'

interface SidebarProps {
  onFilter: (filters: FilterValues) => void
}

export interface FilterValues {
  pesquisa: string
  categoria: string
  cidade: string
  tipo: string
  valorMin: string
  valorMax: string
}

interface Produto {
  categoria?: string
  tipo?: string
}

export default function Sidebar({ onFilter }: SidebarProps) {
  const [categorias, setCategorias] = useState<string[]>([])
  const [tipos, setTipos] = useState<string[]>([])
  const [filters, setFilters] = useState<FilterValues>({
    pesquisa: '', categoria: '', cidade: '', tipo: '', valorMin: '', valorMax: '',
  })

  useEffect(() => {
    fetch(API + '/Produto')
      .then(res => res.json())
      .then((produtos: Produto[]) => {
        if (!Array.isArray(produtos)) return
        const cats = [...new Set(produtos.map(p => p.categoria).filter(Boolean) as string[])].sort()
        const ts = [...new Set(produtos.map(p => p.tipo).filter(Boolean) as string[])].sort()
        setCategorias(cats)
        setTipos(ts)
      })
      .catch(() => {})
  }, [])

  function update(key: keyof FilterValues, value: string) {
    setFilters(prev => ({ ...prev, [key]: value }))
  }

  function clear() {
    const cleared = { pesquisa: '', categoria: '', cidade: '', tipo: '', valorMin: '', valorMax: '' }
    setFilters(cleared)
    onFilter(cleared)
  }

  function submit() {
    onFilter(filters)
  }

  return (
    <aside className="sidebar">
      <h3>Filtros</h3>
      <div className="filter-group">
        <label htmlFor="fPesquisa">Pesquisar</label>
        <input type="text" id="fPesquisa" placeholder="Buscar produto..." value={filters.pesquisa} onChange={e => update('pesquisa', e.target.value)} />
      </div>
      <div className="filter-group">
        <label htmlFor="fCategoria">Categoria</label>
        <select id="fCategoria" value={filters.categoria} onChange={e => update('categoria', e.target.value)}>
          <option value="">Todas</option>
          {categorias.map(c => <option key={c} value={c}>{c}</option>)}
        </select>
      </div>
      <div className="filter-group">
        <label htmlFor="fCidade">Cidade</label>
        <input type="text" id="fCidade" placeholder="Ex: São Paulo" value={filters.cidade} onChange={e => update('cidade', e.target.value)} />
      </div>
      <div className="filter-group">
        <label htmlFor="fTipo">Tipo</label>
        <select id="fTipo" value={filters.tipo} onChange={e => update('tipo', e.target.value)}>
          <option value="">Todos</option>
          {tipos.map(t => <option key={t} value={t}>{t}</option>)}
        </select>
      </div>
      <div className="filter-group">
        <label htmlFor="fValorMin">Valor mínimo</label>
        <input type="number" id="fValorMin" placeholder="R$ 0,00" min="0" step="0.01" value={filters.valorMin} onChange={e => update('valorMin', e.target.value)} />
      </div>
      <div className="filter-group">
        <label htmlFor="fValorMax">Valor máximo</label>
        <input type="number" id="fValorMax" placeholder="R$ 9999,99" min="0" step="0.01" value={filters.valorMax} onChange={e => update('valorMax', e.target.value)} />
      </div>
      <div className="filter-actions">
        <button className="btn-clear" onClick={clear}>Limpar</button>
        <button className="btn-filter" onClick={submit}>Filtrar</button>
      </div>
    </aside>
  )
}
