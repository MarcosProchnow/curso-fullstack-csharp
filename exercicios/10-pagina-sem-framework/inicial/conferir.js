// Confere o script.js deste exercício. Você não precisa ler nem mudar este arquivo.
// Ele abre a sua página escondida, digita no campo, simula falhas e olha o que apareceu.
const pasta = new URL('.', location.href).href
const pagina = await (await fetch('index.html')).text()
const dormir = (ms) => new Promise((r) => setTimeout(r, ms))
const INVENTADOS = [
  { id: 1, nome: '<b>Rita</b> Inventada', telefone: '(11) 90000-0098' },
  { id: 2, nome: 'Caio Imaginado', telefone: '(11) 90000-0099' },
]

/** abre a página do exercício; "pedido" responde no lugar do fetch */
async function abrir(pedido) {
  const quadro = document.createElement('iframe')
  window.pedidoDaConferencia = pedido
  const preparo = `<base href="${pasta}"><script>window.fetch = (...a) => parent.pedidoDaConferencia(...a)<\/script>`
  quadro.srcdoc = pagina.replace('<head>', '<head>' + preparo)
  document.body.append(quadro)
  await new Promise((r) => { quadro.onload = r })
  const d = quadro.contentDocument
  const situacao = () => d.querySelector('#situacao').textContent.trim()
  for (let i = 0; i < 20 && situacao().startsWith('Carregando'); i++) await dormir(50)
  await dormir(50)
  return {
    situacao,
    coluna: (n) => [...d.querySelectorAll('#linhas tr')].map((l) => l.children[n]?.textContent.trim()),
    etiquetas: () => d.querySelectorAll('#linhas b').length,
    async digitar(texto) {
      const campo = d.querySelector('#filtro')
      campo.value = texto
      campo.dispatchEvent(new Event('input', { bubbles: true }))
      await dormir(30)
    },
    fechar: () => quadro.remove(),
  }
}

const doArquivo = (endereco, ...resto) => fetch(new URL(endereco, pasta), ...resto)
const comLista = (lista, status = 200) => () => Promise.resolve(Response.json(lista, { status }))
const semRede = () => Promise.reject(new TypeError('Failed to fetch'))
const nomes = (p, ...esperados) => JSON.stringify(p.coluna(0)) === JSON.stringify(esperados)
const TODOS = ['Ana Exemplo', 'José Modelo', 'Clara Teste', 'Bruno Fictício']
const falhou = (p) => p.coluna(0).length === 0 && p.situacao() !== '' && !p.situacao().startsWith('Carregando')
  && !p.situacao().startsWith('Nenhum cliente encontrado') && !/^\d/.test(p.situacao())

const casos = [
  ['Mostra os quatro clientes', 'os quatro nomes na primeira coluna', doArquivo, (p) => nomes(p, ...TODOS)],
  ['Mostra os telefones', 'o telefone na segunda coluna', doArquivo, (p) => p.coluna(1)[0] === '(11) 90000-0001' && p.coluna(1)[2] === '(11) 3000-0003'],
  ['Termina de carregar', 'a situação não diz mais Carregando', doArquivo, (p) => p.coluna(0).length > 0 && !p.situacao().startsWith('Carregando')],
  ['Digitar ana', 'só Ana Exemplo', doArquivo, async (p) => { await p.digitar('ana'); return nomes(p, 'Ana Exemplo') }],
  ['Digitar JOSÉ, em maiúsculas', 'só José Modelo', doArquivo, async (p) => { await p.digitar('JOSÉ'); return nomes(p, 'José Modelo') }],
  ['Digitar fict, que está no meio do nome', 'só Bruno Fictício', doArquivo, async (p) => { await p.digitar('fict'); return nomes(p, 'Bruno Fictício') }],
  ['Digitar clara com espaços nas pontas', 'só Clara Teste', doArquivo, async (p) => { await p.digitar('  clara '); return nomes(p, 'Clara Teste') }],
  ['Digitar zeca, que ninguém tem', 'tabela vazia e a frase: Nenhum cliente encontrado.', doArquivo,
    async (p) => { await p.digitar('zeca'); return nomes(p) && p.situacao() === 'Nenhum cliente encontrado.' }],
  ['Digitar zeca e apagar', 'os quatro voltam', doArquivo,
    async (p) => { const antes = p.coluna(0).length; await p.digitar('zeca'); const vazia = nomes(p); await p.digitar(''); return antes === 4 && vazia && nomes(p, ...TODOS) }],
  ['Receber outra lista', 'aparecem os dois clientes que chegaram', comLista(INVENTADOS), (p) => p.coluna(0).length === 2 && p.coluna(0)[1] === 'Caio Imaginado'],
  ['Receber um nome com sinais de HTML', 'os sinais aparecem como texto', comLista(INVENTADOS), (p) => p.coluna(0)[0] === INVENTADOS[0].nome && p.etiquetas() === 0],
  ['O servidor responde 404', 'uma mensagem de falha na página', comLista([], 404), falhou],
  ['O servidor não responde', 'uma mensagem de falha na página', semRede, falhou],
]

let certos = 0
for (const [nome, esperado, pedido, conferir] of casos) {
  const p = await abrir(pedido)
  const ok = await Promise.resolve().then(() => conferir(p)).catch(() => false)
  p.fechar()
  if (ok) certos += 1
  const item = document.createElement('li')
  const marca = document.createElement('b')
  marca.className = ok ? 'ok' : 'falta'
  marca.textContent = ok ? 'ok ' : 'FALTA '
  const detalhe = document.createElement('small')
  detalhe.textContent = ok ? '' : `Esperado: ${esperado}`
  item.append(marca, nome, detalhe)
  document.querySelector('#casos').append(item)
}
document.querySelector('#total').textContent = `${certos} de ${casos.length}`
