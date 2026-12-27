export type Estado = 'Aberta' | 'Aprovada' | 'Concluida' | 'Cancelada'

export type OrdemDeExemplo = { id: number; cliente: string; veiculo: string; estado: Estado; problema: string }

export const ordensDeExemplo: OrdemDeExemplo[] = [
  { id: 1, cliente: 'Ana Exemplo', veiculo: 'Uno', estado: 'Aprovada', problema: 'Troca de óleo' },
  { id: 2, cliente: 'José Modelo', veiculo: 'Gol', estado: 'Aberta', problema: 'Barulho ao frear' },
  { id: 3, cliente: 'Clara Teste', veiculo: 'Onix', estado: 'Aberta', problema: 'Carro puxando para a direita' },
]
