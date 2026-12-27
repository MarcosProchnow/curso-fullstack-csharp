// Os 6 casos do exercício 12. Copie este arquivo para oficina-web/src e execute npm test.
import { screen, within } from '@testing-library/react'
import { expect, test } from 'vitest'
import { abrir, pagina, simularApi } from './testes.apoio.tsx'

const filtro = { id: 1, codigo: 'F100', nome: 'Filtro de óleo', preco: 38.5, estoque: 8, estoqueMinimo: 3 }
const pastilha = { id: 2, codigo: 'P300', nome: 'Pastilha de freio', preco: 1189, estoque: 2, estoqueMinimo: 4 }
const semEspacoEspecial = (texto: string | null) => texto?.replace(/\u00a0/g, ' ')

test('1. o menu leva para a tela de peças', async () => {
  simularApi({ 'GET /servicos': { corpo: pagina([]) }, 'GET /pecas': { corpo: pagina([]) } })
  const usuario = abrir('/servicos')
  await usuario.click(screen.getByRole('link', { name: 'Peças' }))
  expect(await screen.findByRole('heading', { name: 'Peças' })).toBeInTheDocument()
})

test('2. a lista mostra as cinco colunas, com o preço em reais', async () => {
  simularApi({ 'GET /pecas': { corpo: pagina([filtro, pastilha]) } })
  abrir('/pecas')
  const tabela = await screen.findByRole('table')
  expect(within(tabela).getAllByRole('columnheader').map((c) => c.textContent)).toEqual(['Código', 'Peça', 'Preço', 'Estoque', 'Mínimo'])
  const linhas = within(tabela).getAllByRole('row').slice(1)
  expect(linhas.map((l) => within(l).getAllByRole('cell').map((c) => semEspacoEspecial(c.textContent)))).toEqual([
    ['F100', 'Filtro de óleo', 'R$ 38,50', '8', '3'],
    ['P300', 'Pastilha de freio', 'R$ 1.189,00', '2', '4'],
  ])
})

test('3. mostra carregando e, depois, a lista vazia', async () => {
  simularApi({ 'GET /pecas': { corpo: pagina([]) } })
  abrir('/pecas')
  expect(screen.getByRole('status')).toHaveTextContent('Carregando')
  expect(await screen.findByText('Nenhum registro por aqui ainda.')).toBeInTheDocument()
})

test('4. sem rede, avisa e deixa tentar de novo', async () => {
  let rede = false
  simularApi({ 'GET /pecas': () => (rede ? { corpo: pagina([filtro]) } : 'sem rede') })
  const usuario = abrir('/pecas')
  expect(await screen.findByRole('alert')).toHaveTextContent('O servidor não respondeu')
  rede = true
  await usuario.click(screen.getByRole('button', { name: 'Tentar de novo' }))
  expect(await screen.findByText('Filtro de óleo')).toBeInTheDocument()
})

test('5. cadastra só com o teclado, e o preço aceita vírgula', async () => {
  let cadastrada = false
  const pedidos = simularApi({
    'GET /pecas': () => ({ corpo: pagina(cadastrada ? [filtro] : []) }),
    'POST /pecas': () => { cadastrada = true; return { codigo: 201, corpo: filtro } },
  })
  const usuario = abrir('/pecas')
  await usuario.click(await screen.findByRole('button', { name: 'Nova peça' }))
  expect(screen.getByLabelText('Código')).toHaveFocus()
  await usuario.keyboard('F100{Tab}Filtro de óleo{Tab}45,90{Tab}8{Tab}3{Enter}')
  expect(await screen.findByText('Cadastro salvo.')).toBeInTheDocument()
  expect(await screen.findByText('Filtro de óleo')).toBeInTheDocument()
  expect(screen.queryByLabelText('Código')).not.toBeInTheDocument()
  expect(pedidos.find((p) => p.rota === 'POST /pecas')!.corpo).toEqual({ codigo: 'F100', nome: 'Filtro de óleo', preco: 45.9, estoque: 8, estoqueMinimo: 3 })
})

test('6. cada recusa aparece ao lado do seu campo, e número em branco não vira zero', async () => {
  const errors = { codigo: ['Use de 1 a 20 caracteres.'], preco: ['Informe um preço.'], estoque: ['Informe um número inteiro.'] }
  const pedidos = simularApi({ 'GET /pecas': { corpo: pagina([]) }, 'POST /pecas': { codigo: 400, corpo: { title: 'Confira os campos.', errors } } })
  const usuario = abrir('/pecas')
  await usuario.click(await screen.findByRole('button', { name: 'Nova peça' }))
  await usuario.click(screen.getByRole('button', { name: 'Salvar' }))
  expect(await screen.findByRole('alert')).toHaveTextContent('Confira os campos.')
  expect(screen.getByLabelText('Código')).toHaveAccessibleDescription('Use de 1 a 20 caracteres.')
  expect(screen.getByLabelText('Preço')).toHaveAccessibleDescription('Informe um preço.')
  expect(screen.getByLabelText('Estoque')).toHaveAccessibleDescription('Informe um número inteiro.')
  expect(pedidos.at(-1)!.corpo).toMatchObject({ preco: null, estoque: null, estoqueMinimo: null })
})
