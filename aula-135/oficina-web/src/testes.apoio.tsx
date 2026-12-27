import { render } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { MemoryRouter } from 'react-router'
import { vi } from 'vitest'
import App from './App.tsx'
import type { Ordem, Sessao } from './tipos.ts'

type Resposta = { codigo?: number; corpo?: unknown } | 'sem rede'
type Pedido = { rota: string; corpo: unknown }

/** Troca o fetch por respostas prontas. A chave é "GET /clientes", sem os parâmetros. */
export function simularApi(respostas: Record<string, Resposta | ((corpo: unknown, busca: string) => Resposta)>) {
  const pedidos: Pedido[] = []
  vi.stubGlobal('fetch', async (url: string, opcoes: RequestInit) => {
    const endereco = new URL(url, 'http://teste')
    const rota = `${opcoes.method} ${endereco.pathname.replace('/api', '')}`
    const corpo = opcoes.body instanceof Blob ? opcoes.body : opcoes.body ? JSON.parse(String(opcoes.body)) : undefined
    pedidos.push({ rota: rota + endereco.search, corpo })
    // a tela da ordem sempre busca as fotos: só os testes de fotos precisam dizer quais são
    const definida = respostas[rota] ?? (/^GET \/ordens\/\d+\/fotos$/.test(rota) ? { corpo: [] } : undefined)
    if (!definida) throw new Error(`Rota não simulada: ${rota}`)
    const resposta = typeof definida === 'function' ? definida(corpo, endereco.search) : definida
    if (resposta === 'sem rede') throw new TypeError('Failed to fetch')
    const codigo = resposta.codigo ?? 200
    return new Response(codigo === 204 ? null : JSON.stringify(resposta.corpo ?? null), { status: codigo })
  })
  return pedidos
}

export const atendente: Sessao = { nome: 'Atendente Teste', perfil: 'Atendente' }
export const gerente: Sessao = { nome: 'Gerente Teste', perfil: 'Gerente' }

export const pagina = <T,>(itens: T[], total = itens.length, numero = 1) => ({ itens, total, numero, tamanho: 20 })

export function abrir(caminho: string) {
  render(<MemoryRouter initialEntries={[caminho]}><App /></MemoryRouter>)
  return userEvent.setup()
}

export const ordem = (mudancas: Partial<Ordem> = {}): Ordem => ({
  id: 7,
  estado: 'Aberta',
  problema: 'Barulho ao frear',
  veiculo: { id: 1, clienteId: 1, cliente: 'José Modelo', placa: 'DEF4567', marca: 'Volkswagen', modelo: 'Gol', ano: 2010 },
  abertaEm: '2027-03-11T01:30:00+00:00',
  previsaoEntrega: '2027-03-12',
  atrasada: false,
  itens: [{ id: 3, servicoId: null, pecaId: 9, descricao: 'Pastilha', quantidade: 2, precoUnitario: 165, total: 330, estoque: 5, falta: false }],
  subtotal: 330,
  desconto: 0,
  total: 330,
  autorizadaPor: null,
  meioAprovacao: null,
  aprovadaEm: null,
  aprovadaPorUsuario: null,
  concluidaEm: null,
  garantiaAte: null,
  canceladaEm: null,
  motivoCancelamento: null,
  ...mudancas,
})
