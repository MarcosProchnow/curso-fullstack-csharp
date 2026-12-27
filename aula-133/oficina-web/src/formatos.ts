import type { Estado, TipoDeMovimento } from './tipos.ts'

const FUSO = 'America/Sao_Paulo'
const reais = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' })
const instante = new Intl.DateTimeFormat('pt-BR', { timeZone: FUSO, dateStyle: 'short', timeStyle: 'short' })
const diaIso = new Intl.DateTimeFormat('en-CA', { timeZone: FUSO, year: 'numeric', month: '2-digit', day: '2-digit' })

export const dinheiro = (valor: number) => reais.format(valor)

export const dataHora = (texto: string) => instante.format(new Date(texto))

/** "2027-03-10" vira "10/03/2027". Não usa Date, para o fuso não trocar o dia. */
export const data = (texto: string) => texto.split('-').reverse().join('/')

/** O dia de hoje em Brasília, como "2027-03-10". */
export const hoje = () => diaIso.format(new Date())

const porExtenso = new Intl.DateTimeFormat('pt-BR', { timeZone: 'UTC', weekday: 'long', day: 'numeric', month: 'long' })

/** "2027-03-10" vira "quarta-feira, 10 de março". */
export const diaPorExtenso = (dia: string) => porExtenso.format(new Date(`${dia}T00:00:00Z`))

/** O dia útil anterior (-1) ou seguinte (1). A conta é feita em UTC, onde todo dia tem 24 horas. */
export function diaUtil(dia: string, passo: 1 | -1): string {
  const d = new Date(`${dia}T00:00:00Z`)
  do d.setUTCDate(d.getUTCDate() + passo)
  while (d.getUTCDay() === 0 || d.getUTCDay() === 6)
  return d.toISOString().slice(0, 10)
}

export const numeroDaOrdem = (id: number) => `OS ${String(id).padStart(6, '0')}`

export const telefone = (t: string) => t.replace(/^(\d{2})(\d{4,5})(\d{4})$/, '($1) $2-$3')

/** Lê "1.234,56" ou "1234,56". Devolve null quando não é um valor, e a API explica o erro. */
export function lerDinheiro(texto: string): number | null {
  const limpo = texto.trim().replace(/^R\$\s*/, '')
  if (!/^(\d+|\d{1,3}(\.\d{3})+)(,\d+)?$/.test(limpo)) return null
  return Number(limpo.replaceAll('.', '').replace(',', '.'))
}

export const escreverDinheiro = (valor: number) => valor.toFixed(2).replace('.', ',')

/** Só aceita número inteiro. "2,5" e "" viram null. */
export const lerInteiro = (texto: string): number | null => (/^\d{1,9}$/.test(texto.trim()) ? Number(texto) : null)

const inteiroComSinal = new Intl.NumberFormat('pt-BR', { signDisplay: 'exceptZero' })

/** 4 vira "+4". O que sai já vem negativo da API. */
export const comSinal = (quantidade: number) => inteiroComSinal.format(quantidade)

export const nomeDoMovimento: Record<TipoDeMovimento, string> = {
  SaldoInicial: 'Saldo inicial',
  Entrada: 'Entrada',
  Aprovacao: 'Saída pela aprovação',
  Cancelamento: 'Volta pelo cancelamento',
}

export const nomeDoEstado: Record<Estado, string> = {
  Aberta: 'Aberta',
  Aprovada: 'Aprovada',
  Concluida: 'Concluída',
  Cancelada: 'Cancelada',
}
