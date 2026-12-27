import { render } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router'
import { vi } from 'vitest'
import App from './App.tsx'

type Resposta = { codigo?: number; corpo?: unknown } | 'sem rede'
type Pedido = { rota: string; corpo: unknown }

/** Troca o fetch por respostas prontas. A chave é "GET /clientes", sem os parâmetros. */
export function simularApi(respostas: Record<string, Resposta | ((corpo: unknown, busca: string) => Resposta)>) {
  const pedidos: Pedido[] = []
  vi.stubGlobal('fetch', async (url: string, opcoes: RequestInit) => {
    const endereco = new URL(url, 'http://teste')
    const rota = `${opcoes.method} ${endereco.pathname.replace('/api', '')}`
    const corpo = opcoes.body ? JSON.parse(String(opcoes.body)) : undefined
    pedidos.push({ rota: rota + endereco.search, corpo })
    const definida = respostas[rota]
    if (!definida) throw new Error(`Rota não simulada: ${rota}`)
    const resposta = typeof definida === 'function' ? definida(corpo, endereco.search) : definida
    if (resposta === 'sem rede') throw new TypeError('Failed to fetch')
    const codigo = resposta.codigo ?? 200
    return new Response(codigo === 204 ? null : JSON.stringify(resposta.corpo ?? null), { status: codigo })
  })
  return pedidos
}

export const pagina = <T,>(itens: T[], total = itens.length, numero = 1) => ({ itens, total, numero, tamanho: 20 })

export function abrir(caminho: string) {
  render(<MemoryRouter initialEntries={[caminho]}><App /></MemoryRouter>)
  return userEvent.setup()
}
