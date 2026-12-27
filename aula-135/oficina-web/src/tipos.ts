// O contrato da API. Se um campo mudar no C#, muda aqui também.

export type Pagina<T> = { itens: T[]; total: number; numero: number; tamanho: number }

export type Sessao = { nome: string; perfil: 'Atendente' | 'Gerente' }

export type Usuario = { id: number; nome: string; login: string; perfil: Sessao['perfil']; ativo: boolean }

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

export type Peca = {
  id: number
  codigo: string
  nome: string
  preco: number
  estoque: number
  estoqueMinimo: number
  repor: boolean
}

export type TipoDeMovimento = 'SaldoInicial' | 'Entrada' | 'Aprovacao' | 'Cancelamento'

export type Movimento = {
  id: number
  tipo: TipoDeMovimento
  quantidade: number
  saldoDepois: number
  ordemId: number | null
  usuario: string | null
  quando: string
}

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
  total: number
}

export type ItemDaOrdem = {
  id: number
  servicoId: number | null
  pecaId: number | null
  descricao: string
  quantidade: number
  precoUnitario: number
  total: number
  estoque: number | null
  falta: boolean
}

export type Ordem = {
  id: number
  estado: Estado
  problema: string
  veiculo: Veiculo
  abertaEm: string
  previsaoEntrega: string
  atrasada: boolean
  itens: ItemDaOrdem[]
  subtotal: number
  desconto: number
  total: number
  autorizadaPor: string | null
  meioAprovacao: 'Presencial' | 'Telefone' | 'Mensagem' | null
  aprovadaEm: string | null
  aprovadaPorUsuario: string | null
  concluidaEm: string | null
  garantiaAte: string | null
  canceladaEm: string | null
  motivoCancelamento: string | null
}

export type Foto = { id: number; enviadaEm: string; enviadaPor: string }

export type Agendamento = {
  id: number
  dia: string
  hora: number
  motivo: string
  estado: 'Marcado' | 'Atendido' | 'Cancelado'
  ordemId: number | null
  cliente: string
  placa: string
  modelo: string
}

export type DiaDaAgenda = { dia: string; horarios: { hora: number; livres: number; agendamentos: Agendamento[] }[] }

export type Resumo = {
  ano: number
  mes: number
  faturamento: number
  concluidas: number
  valorMedio: number
  aguardandoAprovacao: number
  atrasadas: number
  pecasARepor: number
  servicos: { servico: string; quantidade: number; valor: number }[]
}
