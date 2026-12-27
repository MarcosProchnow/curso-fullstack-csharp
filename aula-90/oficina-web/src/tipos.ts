// O contrato da API. Se um campo mudar no C#, muda aqui também.

export type Pagina<T> = { itens: T[]; total: number; numero: number; tamanho: number }

export type Cliente = { id: number; nome: string; telefone: string; email: string | null }

export type Veiculo = {
  id: number
  clienteId: number
  cliente: string
  placa: string
  marca: string
  modelo: string
  ano: number
}

export type Servico = { id: number; nome: string; preco: number }

export type Estado = 'Aberta' | 'Aprovada' | 'Concluida' | 'Cancelada'

export type OrdemNaLista = {
  id: number
  estado: Estado
  cliente: string
  placa: string
  modelo: string
  abertaEm: string
  previsaoEntrega: string
  atrasada: boolean
}
