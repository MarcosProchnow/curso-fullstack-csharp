import type { Estado } from './tipos.ts'

const reais = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' })

export const dinheiro = (valor: number) => reais.format(valor)

/** "2027-03-10" vira "10/03/2027". Não usa Date, para o fuso não trocar o dia. */
export const data = (texto: string) => texto.split('-').reverse().join('/')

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

export const nomeDoEstado: Record<Estado, string> = {
  Aberta: 'Aberta',
  Aprovada: 'Aprovada',
  Concluida: 'Concluída',
  Cancelada: 'Cancelada',
}
