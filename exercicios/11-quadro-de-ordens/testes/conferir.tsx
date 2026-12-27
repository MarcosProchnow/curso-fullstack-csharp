// Confere o seu QuadroDeOrdens. Você não precisa ler nem mudar este arquivo.
// Ele desenha o quadro fora da tela, clica nos botões e olha o que apareceu.
import { createElement } from 'react'
import type { ComponentType } from 'react'
import { createRoot } from 'react-dom/client'
import { ordensDeExemplo } from './src/ordensDeExemplo.ts'

const COLUNAS = ['Aberta', 'Aprovada', 'Concluída', 'Cancelada']
const FRASE = 'Nenhuma ordem aqui.'
const original = JSON.stringify(ordensDeExemplo)
const area = document.querySelector('#area')!
const dormir = (ms: number) => new Promise((r) => setTimeout(r, ms))
const iguais = (a: unknown, b: unknown) => JSON.stringify(a) === JSON.stringify(b)
const texto = (e: Element | null | undefined) => e?.textContent?.replace(/\s+/g, ' ').trim() ?? ''

async function abrir(Quadro: ComponentType) {
  const caixa = document.createElement('div')
  area.append(caixa)
  const raiz = createRoot(caixa)
  raiz.render(createElement(Quadro))
  await dormir(30)
  const coluna = (nome: string) => caixa.querySelector(`section[aria-label="${nome}"]`)
  const cartao = (cliente: string) => [...caixa.querySelectorAll('article')].filter((a) => texto(a).includes(cliente))
  // sobe do cartão até o bloco que ainda tem só esse cartão: os botões podem estar dentro ou ao lado dele
  const bloco = (cliente: string) => {
    let e: Element | undefined = cartao(cliente)[0]
    while (e?.parentElement && e.parentElement.tagName !== 'SECTION' && e.parentElement.querySelectorAll('article').length === 1) e = e.parentElement
    return e
  }
  const botoes = (cliente: string) => [...(bloco(cliente)?.querySelectorAll('button') ?? [])].filter((b) => texto(b).startsWith('Mover para '))
  return {
    colunas: () => [...caixa.querySelectorAll('section[aria-label]')].map((s) => s.getAttribute('aria-label')),
    titulos: () => COLUNAS.map((c) => texto(coluna(c)?.querySelector('h2'))),
    vazias: () => COLUNAS.filter((c) => texto(coluna(c)).includes(FRASE)),
    onde: (cliente: string) => cartao(cliente).map((a) => a.closest('section')?.getAttribute('aria-label')),
    etiqueta: (cliente: string) => texto(cartao(cliente)[0]?.querySelector('.etiqueta')),
    destinos: (cliente: string) => botoes(cliente).map((b) => texto(b).replace('Mover para ', '')),
    async mover(cliente: string, destino: string) {
      const botao = botoes(cliente).find((b) => texto(b) === `Mover para ${destino}`)
      if (!botao) throw new Error('botão não encontrado')
      botao.click()
      await dormir(30)
    },
    fechar: () => { raiz.unmount(); caixa.remove() },
  }
}

type Tela = Awaited<ReturnType<typeof abrir>>
const JOSE = 'José Modelo', ANA = 'Ana Exemplo', CLARA = 'Clara Teste'
const casos: [string, string, (t: Tela) => boolean | Promise<boolean>][] = [
  ['Quatro colunas, na ordem certa', 'Aberta, Aprovada, Concluída e Cancelada', (t) => iguais(t.colunas(), COLUNAS)],
  ['Quantidade no título', 'Aberta (2), Aprovada (1), Concluída (0) e Cancelada (0)', (t) => iguais(t.titulos(), ['Aberta (2)', 'Aprovada (1)', 'Concluída (0)', 'Cancelada (0)'])],
  ['Frase só nas colunas vazias', `"${FRASE}" em Concluída e em Cancelada`, (t) => iguais(t.vazias(), ['Concluída', 'Cancelada'])],
  ['Botões de uma ordem aberta', 'Mover para Aprovada e Mover para Cancelada', (t) => iguais(t.destinos(JOSE), ['Aprovada', 'Cancelada'])],
  ['Botões de uma ordem aprovada', 'Mover para Concluída e Mover para Cancelada', (t) => iguais(t.destinos(ANA), ['Concluída', 'Cancelada'])],
  ['Mover o José para Aprovada', 'ele aparece uma vez só, em Aprovada', async (t) => { await t.mover(JOSE, 'Aprovada'); return iguais(t.onde(JOSE), ['Aprovada']) }],
  ['Os números acompanham', 'Aberta (1) e Aprovada (2)', async (t) => { await t.mover(JOSE, 'Aprovada'); return iguais(t.titulos().slice(0, 2), ['Aberta (1)', 'Aprovada (2)']) }],
  ['O cartão acompanha', 'etiqueta Aprovada e os botões de uma ordem aprovada',
    async (t) => { await t.mover(JOSE, 'Aprovada'); return t.etiqueta(JOSE) === 'Aprovada' && iguais(t.destinos(JOSE), ['Concluída', 'Cancelada']) }],
  ['Concluir a Ana', 'ela fica em Concluída, sem botão de mover', async (t) => { await t.mover(ANA, 'Concluída'); return iguais(t.onde(ANA), ['Concluída']) && t.destinos(ANA).length === 0 }],
  ['Cancelar as duas abertas', 'Aberta (0), com a frase da coluna vazia',
    async (t) => { await t.mover(JOSE, 'Cancelada'); await t.mover(CLARA, 'Cancelada'); return t.titulos()[0] === 'Aberta (0)' && t.vazias().includes('Aberta') }],
  ['Duas mudanças seguidas', 'as duas valem, e nenhuma ordem some',
    async (t) => { await t.mover(JOSE, 'Aprovada'); await t.mover(ANA, 'Concluída'); return iguais([JOSE, ANA, CLARA].map(t.onde), [['Aprovada'], ['Concluída'], ['Aberta']]) }],
  ['A lista de exemplo não muda', 'ordensDeExemplo igual ao começo', async (t) => { await t.mover(JOSE, 'Aprovada'); return iguais(t.onde(JOSE), ['Aprovada']) && JSON.stringify(ordensDeExemplo) === original }],
]

const total = document.querySelector('#total')!
const arquivos = import.meta.glob<Record<string, ComponentType>>('./src/componentes/QuadroDeOrdens.tsx')
const Quadro = (await Object.values(arquivos)[0]?.())?.QuadroDeOrdens
if (!Quadro) total.textContent = `0 de ${casos.length}. Crie src/componentes/QuadroDeOrdens.tsx e exporte a função QuadroDeOrdens.`
else {
  let certos = 0
  for (const [nome, esperado, conferir] of casos) {
    const tela = await abrir(Quadro)
    const ok = await Promise.resolve().then(() => conferir(tela)).catch(() => false)
    tela.fechar()
    if (ok) certos += 1
    const item = document.createElement('li')
    const marca = document.createElement('b')
    marca.className = ok ? 'ok' : 'falta'
    marca.textContent = ok ? 'ok ' : 'FALTA '
    const detalhe = document.createElement('small')
    detalhe.textContent = ok ? '' : `Esperado: ${esperado}`
    item.append(marca, nome, detalhe)
    document.querySelector('#casos')!.append(item)
  }
  total.textContent = `${certos} de ${casos.length}`
}

export {}
