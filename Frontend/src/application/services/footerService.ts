import type { ContatoEmpresa } from '../../domain/contato'

const contato: ContatoEmpresa = {
  email: 'contato@milshop.com.br',
  telefone: '(11) 99999-9999',
  endereco: 'Rua Exemplo, 123 - São Paulo, SP',
  cnpj: '00.000.000/0001-00',
  redesSociais: {
    instagram: '@milshop',
    facebook: '/milshop',
    whatsapp: '(11) 99999-9999',
  },
}

export function getContatoEmpresa(): ContatoEmpresa {
  return contato
}
