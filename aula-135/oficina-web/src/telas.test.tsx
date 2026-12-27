import { cleanup, screen, waitFor, within } from '@testing-library/react'
import { expect, test, vi } from 'vitest'
import { medidas } from './reduzirFoto.ts'
import { abrir, atendente, gerente, ordem, pagina, simularApi } from './testes.apoio.tsx'

// o jsdom não desenha imagens: aqui a redução devolve sempre a mesma foto pequena
vi.mock('./reduzirFoto.ts', async (original) => ({
  ...(await original<typeof import('./reduzirFoto.ts')>()),
  reduzirFoto: async () => new Blob(['pequena'], { type: 'image/jpeg' }),
}))

const ana = { id: 1, nome: 'Ana Exemplo', telefone: '11900000001', email: null }
const filtro = { id: 9, codigo: 'F1', nome: 'Filtro', preco: 38.5, estoque: 2, estoqueMinimo: 4, repor: true }

test('sem sessão mostra o login, e a senha errada mostra a mensagem da API', async () => {
  let entrou = false
  simularApi({
    'GET /sessao': { codigo: 401, corpo: { title: 'Entre no sistema para continuar.' } },
    'POST /sessao': (corpo) => {
      entrou = (corpo as { senha: string }).senha === 'certa'
      return entrou ? { corpo: atendente } : { codigo: 401, corpo: { title: 'Usuário ou senha inválidos.' } }
    },
    'GET /ordens': { corpo: pagina([]) },
  })
  const usuario = abrir('/')
  await usuario.type(await screen.findByLabelText('Usuário'), 'maria')
  await usuario.type(screen.getByLabelText('Senha'), 'errada{Enter}')
  expect(await screen.findByRole('alert')).toHaveTextContent('Usuário ou senha inválidos.')
  expect(screen.getByLabelText('Senha')).toHaveValue('')
  await usuario.type(screen.getByLabelText('Senha'), 'certa{Enter}')
  expect(await screen.findByRole('heading', { name: 'Ordens de serviço' })).toBeInTheDocument()
})

test('sessão vencida no meio do uso volta ao login e explica', async () => {
  simularApi({ 'GET /sessao': { corpo: atendente }, 'GET /clientes': { codigo: 401, corpo: { title: 'Entre no sistema para continuar.' } } })
  abrir('/clientes')
  expect(await screen.findByText(/Sua sessão terminou/)).toBeInTheDocument()
  expect(screen.getByLabelText('Usuário')).toBeInTheDocument()
})

test('sair encerra a sessão', async () => {
  const pedidos = simularApi({ 'GET /sessao': { corpo: atendente }, 'GET /ordens': { corpo: pagina([]) }, 'DELETE /sessao': { codigo: 204 } })
  const usuario = abrir('/ordens')
  await usuario.click(await screen.findByRole('button', { name: 'Sair' }))
  expect(await screen.findByLabelText('Usuário')).toBeInTheDocument()
  expect(pedidos.map((p) => p.rota)).toContain('DELETE /sessao')
})

test('lista passa por carregando, erro, tentar de novo e vazia', async () => {
  let falhar = true
  simularApi({ 'GET /sessao': { corpo: atendente }, 'GET /clientes': () => (falhar ? 'sem rede' : { corpo: pagina([]) }) })
  const usuario = abrir('/clientes')
  expect(screen.getByRole('status')).toHaveTextContent('Carregando')
  expect(await screen.findByRole('alert')).toHaveTextContent('O servidor não respondeu')
  falhar = false
  await usuario.click(screen.getByRole('button', { name: 'Tentar de novo' }))
  expect(await screen.findByText('Nenhum registro por aqui ainda.')).toBeInTheDocument()
})

test('busca e páginas chegam à API', async () => {
  const pedidos = simularApi({ 'GET /sessao': { corpo: atendente }, 'GET /clientes': (_, busca) => ({ corpo: pagina([ana], 45, busca.includes('pagina=2') ? 2 : 1) }) })
  const usuario = abrir('/clientes')
  await usuario.type(await screen.findByRole('searchbox', { name: 'Buscar por nome' }), 'ana{Enter}')
  await waitFor(() => expect(pedidos.at(-1)!.rota).toBe('GET /clientes?busca=ana'))
  await usuario.click(await screen.findByRole('button', { name: 'Próxima' }))
  expect(await screen.findByText('Página 2 de 3')).toBeInTheDocument()
  expect(pedidos.at(-1)!.rota).toContain('pagina=2')
})

test('erro da API aparece ligado ao campo, e o cadastro funciona só com o teclado', async () => {
  let certo = false
  const pedidos = simularApi({
    'GET /sessao': { corpo: atendente },
    'GET /clientes': { corpo: pagina([]) },
    'POST /clientes': () =>
      certo ? { codigo: 201, corpo: ana } : { codigo: 400, corpo: { title: 'Confira os campos.', errors: { telefone: ['Informe o telefone com DDD: 10 ou 11 números.'] } } },
  })
  const usuario = abrir('/clientes')
  await usuario.click(await screen.findByRole('button', { name: 'Novo cliente' }))
  expect(screen.getByLabelText('Nome')).toHaveFocus()
  await usuario.keyboard('Ana Exemplo{Tab}123{Enter}')
  const telefone = await screen.findByLabelText('Telefone')
  await waitFor(() => expect(telefone).toBeInvalid())
  expect(telefone).toHaveAccessibleDescription('Informe o telefone com DDD: 10 ou 11 números.')
  expect(screen.getByLabelText('Nome')).toHaveValue('Ana Exemplo') // não perde o que foi digitado
  certo = true
  await usuario.clear(telefone)
  await usuario.type(telefone, '11900000001{Enter}')
  expect(await screen.findByText('Cadastro salvo.')).toBeInTheDocument()
  expect(pedidos.filter((p) => p.rota === 'POST /clientes').at(-1)!.corpo).toMatchObject({ nome: 'Ana Exemplo', telefone: '11900000001' })
})

test('excluir pede confirmação e mostra a recusa da API', async () => {
  const pedidos = simularApi({
    'GET /sessao': { corpo: atendente },
    'GET /clientes': { corpo: pagina([ana]) },
    'DELETE /clientes/1': { codigo: 409, corpo: { title: 'Este cliente tem veículo cadastrado e não pode ser excluído.' } },
  })
  const usuario = abrir('/clientes')
  await usuario.click(await screen.findByRole('button', { name: 'Excluir Ana Exemplo' }))
  expect(pedidos.some((p) => p.rota.startsWith('DELETE'))).toBe(false)
  await usuario.click(screen.getByRole('button', { name: 'Sim, excluir' }))
  expect(await screen.findByRole('alert')).toHaveTextContent('tem veículo cadastrado')
  expect(screen.getByText('Ana Exemplo')).toBeInTheDocument()
})

test('o veículo leva às ordens dele, a lista diz qual é o filtro, e dá para voltar a todas', async () => {
  const gol = ordem().veiculo
  const pedidos = simularApi({
    'GET /sessao': { corpo: atendente },
    'GET /veiculos': { corpo: pagina([gol]) },
    'GET /veiculos/1': { corpo: gol },
    'GET /ordens': { corpo: pagina([]) },
  })
  const usuario = abrir('/veiculos')
  await usuario.click(await screen.findByRole('link', { name: 'Ordens de Gol DEF4567' }))
  expect(await screen.findByText('Gol DEF4567')).toBeInTheDocument()
  expect(pedidos.map((p) => p.rota)).toContain('GET /ordens?veiculoId=1')
  await usuario.click(screen.getByRole('button', { name: 'Mostrar todas' }))
  await waitFor(() => expect(pedidos.at(-1)!.rota).toBe('GET /ordens'))
  expect(screen.queryByText('Gol DEF4567')).not.toBeInTheDocument()
})

test('atendente consulta peças, mas não vê os botões do gerente nem o painel', async () => {
  simularApi({ 'GET /sessao': { corpo: atendente }, 'GET /pecas': { corpo: pagina([filtro]) } })
  abrir('/pecas')
  expect(await screen.findByText('Filtro')).toBeInTheDocument()
  expect(screen.getByText('Repor')).toBeInTheDocument()
  expect(screen.queryByRole('button', { name: 'Nova peça' })).not.toBeInTheDocument()
  expect(screen.queryByRole('button', { name: /Editar|Excluir|Entrada/ })).not.toBeInTheDocument()
  expect(screen.queryByRole('link', { name: /Histórico/ })).not.toBeInTheDocument()
  expect(screen.queryByRole('link', { name: 'Painel' })).not.toBeInTheDocument()
  expect(screen.queryByRole('link', { name: 'Usuários' })).not.toBeInTheDocument()
})

test('código de peça repetido mostra a recusa e mantém o que foi digitado', async () => {
  const pedidos = simularApi({
    'GET /sessao': { corpo: gerente },
    'GET /pecas': { corpo: pagina([]) },
    'POST /pecas': { codigo: 409, corpo: { title: 'O código F1 já está cadastrado.' } },
  })
  const usuario = abrir('/pecas')
  await usuario.click(await screen.findByRole('button', { name: 'Nova peça' }))
  await usuario.type(screen.getByLabelText('Código'), 'F1')
  await usuario.type(screen.getByLabelText('Nome'), 'Filtro')
  await usuario.type(screen.getByLabelText('Preço'), '38,50{Enter}')
  expect(await screen.findByRole('alert')).toHaveTextContent('já está cadastrado')
  expect(screen.getByLabelText('Nome')).toHaveValue('Filtro')
  expect(pedidos.at(-1)).toMatchObject({ rota: 'POST /pecas', corpo: { codigo: 'F1', preco: 38.5 } })
})

test('gerente dá entrada de peça e edita sem mexer no estoque', async () => {
  const pedidos = simularApi({
    'GET /sessao': { corpo: gerente },
    'GET /pecas': { corpo: pagina([filtro]) },
    'POST /pecas/9/entradas': { corpo: filtro },
  })
  const usuario = abrir('/pecas')
  await usuario.click(await screen.findByRole('button', { name: 'Entrada de Filtro' }))
  await usuario.type(screen.getByLabelText('Quantidade que chegou'), '6{Enter}')
  await waitFor(() => expect(pedidos.find((p) => p.rota === 'POST /pecas/9/entradas')?.corpo).toEqual({ quantidade: 6 }))
  await usuario.click(await screen.findByRole('button', { name: 'Editar Filtro' }))
  expect(screen.queryByLabelText('Estoque inicial')).not.toBeInTheDocument()
  expect(screen.getByLabelText('Preço')).toHaveValue('38,50')
})

test('avisa a falta de peça antes de aprovar', async () => {
  const falta = ordem()
  falta.itens[0] = { ...falta.itens[0], estoque: 1, falta: true }
  simularApi({ 'GET /sessao': { corpo: atendente }, 'GET /ordens/7': { corpo: falta }, 'GET /servicos': { corpo: pagina([]) } })
  abrir('/ordens/7')
  expect(await screen.findByText(/Falta peça para aprovar: Pastilha \(precisa de 2, há 1\)/)).toBeInTheDocument()
})

test('aprova com quem autorizou e o meio', async () => {
  const pedidos = simularApi({
    'GET /sessao': { corpo: atendente },
    'GET /ordens/7': { corpo: ordem() },
    'GET /servicos': { corpo: pagina([]) },
    'POST /ordens/7/aprovacao': {
      corpo: ordem({ estado: 'Aprovada', autorizadaPor: 'José Modelo', meioAprovacao: 'Telefone', aprovadaEm: '2027-03-11T12:00:00+00:00', aprovadaPorUsuario: 'Atendente Teste' }),
    },
  })
  const usuario = abrir('/ordens/7')
  await usuario.click(await screen.findByRole('button', { name: 'Aprovar orçamento' }))
  await usuario.selectOptions(screen.getByLabelText('Como autorizou'), 'Telefone')
  await usuario.click(screen.getByRole('button', { name: 'Confirmar aprovação' }))
  expect(await screen.findByText(/José Modelo, por telefone, em 11\/03\/2027.*Lançada por Atendente Teste/)).toBeInTheDocument()
  expect(pedidos.find((p) => p.rota.startsWith('POST'))?.corpo).toEqual({ autorizadaPor: 'José Modelo', meio: 'Telefone' })
  expect(screen.queryByRole('form', { name: 'Incluir item' })).not.toBeInTheDocument() // itens travados
  expect(screen.queryByRole('button', { name: 'Cancelar ordem' })).not.toBeInTheDocument() // só o gerente
})

test('conflito mostra o motivo e busca a ordem de novo', async () => {
  let vezes = 0
  simularApi({
    'GET /sessao': { corpo: gerente },
    'GET /ordens/7': () => ({ corpo: ++vezes === 1 ? ordem({ estado: 'Aprovada' }) : ordem({ estado: 'Concluida', concluidaEm: '2027-03-10T15:00:00+00:00', garantiaAte: '2027-06-08' }) }),
    'POST /ordens/7/cancelamento': { codigo: 409, corpo: { title: 'A ordem está concluída e não muda mais.' } },
  })
  const usuario = abrir('/ordens/7')
  await usuario.click(await screen.findByRole('button', { name: 'Cancelar ordem' }))
  await usuario.type(screen.getByLabelText('Motivo'), 'Desistiu{Enter}')
  expect(await screen.findByRole('alert')).toHaveTextContent('A ordem está concluída')
  expect(await screen.findByText('08/06/2027')).toBeInTheDocument()
})

test('quantidade recusada volta ao número anterior', async () => {
  const pedidos = simularApi({
    'GET /sessao': { corpo: atendente },
    'GET /ordens/7': { corpo: ordem() },
    'GET /servicos': { corpo: pagina([]) },
    'PUT /ordens/7/itens/3': { codigo: 400, corpo: { title: 'Confira os campos.', errors: { quantidade: ['Informe um número inteiro de 1 a 999.'] } } },
  })
  const usuario = abrir('/ordens/7')
  const campo = await screen.findByLabelText('Quantidade de Pastilha')
  await usuario.clear(campo)
  await usuario.type(campo, '1000{Enter}')
  expect(await screen.findByRole('alert')).toHaveTextContent('Informe um número inteiro de 1 a 999.')
  expect(campo).toHaveValue('2')
  expect(pedidos.filter((p) => p.rota.startsWith('PUT'))).toHaveLength(1)
})

test('painel mostra os números do mês e o aviso sobre o desconto', async () => {
  simularApi({
    'GET /sessao': { corpo: gerente },
    'GET /painel': {
      corpo: { ano: 2027, mes: 1, faturamento: 900, concluidas: 1, valorMedio: 900, aguardandoAprovacao: 2, atrasadas: 0, pecasARepor: 3, servicos: [{ servico: 'Revisão', quantidade: 1, valor: 1000 }] },
    },
  })
  abrir('/painel?ano=2027&mes=1')
  expect(await screen.findByText('janeiro de 2027')).toBeInTheDocument()
  const linha = (await screen.findByText('Revisão')).closest('tr')!
  expect(within(linha).getByText(/1\.000,00/)).toBeInTheDocument()
  expect(screen.getByText(/Valores sem o desconto/)).toBeInTheDocument()
})

const maria = { id: 5, nome: 'Maria Teste', login: 'maria', perfil: 'Atendente', ativo: true }

test('gerente cria usuário com perfil e senha escondida, e não há como excluir', async () => {
  const pedidos = simularApi({ 'GET /sessao': { corpo: gerente }, 'GET /usuarios': { corpo: pagina([maria]) }, 'POST /usuarios': { codigo: 201, corpo: maria } })
  const usuario = abrir('/usuarios')
  expect(await screen.findByText('Maria Teste')).toBeInTheDocument()
  expect(screen.queryByRole('button', { name: /Excluir/ })).not.toBeInTheDocument()
  await usuario.click(screen.getByRole('button', { name: 'Novo usuário' }))
  await usuario.type(screen.getByLabelText('Nome'), 'Maria Teste')
  await usuario.type(screen.getByLabelText('Usuário'), 'maria')
  const senha = screen.getByLabelText('Senha inicial')
  expect(senha).toHaveAttribute('type', 'password')
  await usuario.type(senha, 'senha-inventada')
  await usuario.selectOptions(screen.getByLabelText('Perfil'), 'Atendente')
  await usuario.click(screen.getByRole('button', { name: 'Salvar' }))
  expect(await screen.findByText('Cadastro salvo.')).toBeInTheDocument()
  expect(pedidos.find((p) => p.rota === 'POST /usuarios')?.corpo).toEqual({ nome: 'Maria Teste', login: 'maria', senha: 'senha-inventada', perfil: 'Atendente' })
})

test('desativar pede confirmação e mostra a recusa do último gerente', async () => {
  const pedidos = simularApi({
    'GET /sessao': { corpo: gerente },
    'GET /usuarios': { corpo: pagina([{ ...maria, perfil: 'Gerente' }]) },
    'POST /usuarios/5/desativacao': { codigo: 409, corpo: { title: 'A oficina precisa de ao menos um gerente ativo.' } },
  })
  const usuario = abrir('/usuarios')
  await usuario.click(await screen.findByRole('button', { name: 'Desativar Maria Teste' }))
  expect(pedidos.some((p) => p.rota.startsWith('POST'))).toBe(false)
  await usuario.click(screen.getByRole('button', { name: 'Sim, desativar' }))
  expect(await screen.findByRole('alert')).toHaveTextContent('ao menos um gerente ativo')
})

test('troca a senha de um usuário e reativa outro', async () => {
  const pedidos = simularApi({
    'GET /sessao': { corpo: gerente },
    'GET /usuarios': { corpo: pagina([maria, { ...maria, id: 6, nome: 'João Teste', login: 'joao', ativo: false }]) },
    'POST /usuarios/5/senha': (corpo) =>
      (corpo as { senha: string }).senha.length < 12 ? { codigo: 400, corpo: { title: 'Confira os campos.', errors: { senha: ['Use de 12 a 200 caracteres.'] } } } : { corpo: maria },
    'POST /usuarios/6/reativacao': { corpo: maria },
  })
  const usuario = abrir('/usuarios')
  await usuario.click(await screen.findByRole('button', { name: 'Trocar a senha de Maria Teste' }))
  await usuario.type(screen.getByLabelText('Senha nova'), 'curta{Enter}')
  await waitFor(() => expect(screen.getByLabelText('Senha nova')).toHaveAccessibleDescription('Use de 12 a 200 caracteres.'))
  await usuario.type(screen.getByLabelText('Senha nova'), '-agora-longa{Enter}')
  await waitFor(() => expect(screen.queryByLabelText('Senha nova')).not.toBeInTheDocument())
  await usuario.click(await screen.findByRole('button', { name: 'Reativar João Teste' }))
  await waitFor(() => expect(pedidos.map((p) => p.rota)).toContain('POST /usuarios/6/reativacao'))
})

test('o histórico mostra o que entrou, o que saiu, a ordem e quem fez', async () => {
  const linha = { ordemId: null, usuario: 'Gerente Teste', quando: '2027-03-11T01:30:00+00:00' }
  simularApi({
    'GET /sessao': { corpo: gerente },
    'GET /pecas': { corpo: pagina([filtro]) },
    'GET /pecas/9': { corpo: filtro },
    'GET /pecas/9/movimentos': {
      corpo: pagina([
        { ...linha, id: 3, tipo: 'Aprovacao', quantidade: -3, saldoDepois: 2, ordemId: 7, usuario: 'Atendente Teste' },
        { ...linha, id: 2, tipo: 'Entrada', quantidade: 4, saldoDepois: 5 },
        { ...linha, id: 1, tipo: 'SaldoInicial', quantidade: 1, saldoDepois: 1, usuario: null },
      ]),
    },
  })
  const usuario = abrir('/pecas')
  await usuario.click(await screen.findByRole('link', { name: 'Histórico de Filtro' }))
  const saida = (await screen.findByText('Saída pela aprovação')).closest('tr')!
  expect(within(saida).getByText('-3')).toBeInTheDocument()
  expect(within(saida).getByText('Atendente Teste')).toBeInTheDocument()
  expect(within(saida).getByText(/10\/03\/2027/)).toBeInTheDocument() // o dia é o de Brasília
  expect(within(saida).getByRole('link', { name: 'OS 000007' })).toHaveAttribute('href', '/ordens/7')
  expect(screen.getByText('+4')).toBeInTheDocument()
  expect(within(screen.getByText('Saldo inicial').closest('tr')!).getByText('Sistema')).toBeInTheDocument()
})

const gol = { id: 4, dia: '2027-03-11', hora: 9, motivo: 'Barulho ao frear', estado: 'Marcado', ordemId: null, cliente: 'José Modelo', placa: 'DEF4567', modelo: 'Gol' }
const agendaDe = (...agendamentos: object[]) => ({
  corpo: { dia: '2027-03-11', horarios: [{ hora: 8, livres: 0, agendamentos: [] }, { hora: 9, livres: 2 - agendamentos.length, agendamentos }] },
})

test('marca um horário, e a vaga perdida para outra pessoa atualiza o dia', async () => {
  let ocupada = false
  const pedidos = simularApi({
    'GET /sessao': { corpo: atendente },
    'GET /agenda': () => (ocupada ? agendaDe(gol, { ...gol, id: 5, placa: 'JKL2M34' }) : agendaDe(gol)),
    'GET /veiculos': { corpo: pagina([ordem().veiculo]) },
    'POST /agenda': () => {
      ocupada = true
      return { codigo: 409, corpo: { title: 'As 2 vagas deste horário já foram ocupadas. Escolha outro.' } }
    },
  })
  const usuario = abrir('/agenda?dia=2027-03-11')
  expect(await screen.findByText('quinta-feira, 11 de março')).toBeInTheDocument()
  expect(screen.queryByRole('button', { name: 'Marcar às 8h' })).not.toBeInTheDocument() // já passou ou lotou
  await usuario.click(screen.getByRole('button', { name: 'Marcar às 9h' }))
  await usuario.selectOptions(await screen.findByLabelText('Veículo'), await screen.findByRole('option', { name: /DEF4567/ }))
  await usuario.type(screen.getByLabelText('Motivo'), 'Revisão{Enter}')
  expect(await screen.findByText('JKL2M34')).toBeInTheDocument()
  expect(pedidos.find((p) => p.rota === 'POST /agenda')?.corpo).toEqual({ veiculoId: 1, dia: '2027-03-11', hora: 9, motivo: 'Revisão' })
})

test('a chegada pede a previsão e leva à ordem aberta', async () => {
  const pedidos = simularApi({
    'GET /sessao': { corpo: atendente },
    'GET /agenda': agendaDe(gol),
    'POST /agenda/4/chegada': (corpo) =>
      (corpo as { previsaoEntrega: string | null }).previsaoEntrega
        ? { corpo: { ...gol, estado: 'Atendido', ordemId: 7 } }
        : { codigo: 400, corpo: { title: 'Confira os campos.', errors: { previsaoEntrega: ['Preencha este campo.'] } } },
    'GET /ordens/7': { corpo: ordem() },
    'GET /servicos': { corpo: pagina([]) },
  })
  const usuario = abrir('/agenda?dia=2027-03-11')
  await usuario.click(await screen.findByRole('button', { name: 'Chegada de Gol DEF4567' }))
  await usuario.click(screen.getByRole('button', { name: 'Abrir ordem' }))
  const previsao = await screen.findByLabelText('Previsão de entrega')
  await waitFor(() => expect(previsao).toHaveAccessibleDescription('Preencha este campo.'))
  await usuario.type(previsao, '2027-03-12')
  await usuario.click(screen.getByRole('button', { name: 'Abrir ordem' }))
  expect(await screen.findByRole('heading', { name: 'OS 000007' })).toBeInTheDocument()
  expect(pedidos.filter((p) => p.rota === 'POST /agenda/4/chegada').at(-1)!.corpo).toEqual({ previsaoEntrega: '2027-03-12' })
})

test('cancelar um horário pede o motivo e avisa que a vaga voltou', async () => {
  let cancelado = false
  const pedidos = simularApi({
    'GET /sessao': { corpo: atendente },
    'GET /agenda': () => (cancelado ? agendaDe() : agendaDe(gol)),
    'POST /agenda/4/cancelamento': () => {
      cancelado = true
      return { corpo: { ...gol, estado: 'Cancelado' } }
    },
  })
  const usuario = abrir('/agenda?dia=2027-03-11')
  await usuario.click(await screen.findByRole('button', { name: 'Cancelar Gol DEF4567' }))
  await usuario.type(screen.getByLabelText('Motivo do cancelamento'), 'O cliente desistiu{Enter}')
  expect(await screen.findByText(/A vaga voltou/)).toBeInTheDocument()
  expect(await screen.findByRole('button', { name: 'Marcar às 9h' })).toHaveTextContent('2 vagas')
  expect(pedidos.find((p) => p.rota.startsWith('POST'))?.corpo).toEqual({ motivo: 'O cliente desistiu' })
})

test('no fim de semana a agenda explica, em vez de mostrar uma lista vazia', async () => {
  simularApi({ 'GET /sessao': { corpo: atendente }, 'GET /agenda': { corpo: { dia: '2027-03-13', horarios: [] } } })
  abrir('/agenda?dia=2027-03-13')
  expect(await screen.findByText('A oficina não atende no fim de semana.')).toBeInTheDocument()
})

const foto = { id: 31, enviadaEm: '2027-03-11T01:30:00+00:00', enviadaPor: 'Atendente Teste' }

test.each([[4000, 3000, 1600, 1200], [3000, 4000, 1200, 1600], [800, 600, 800, 600], [1600, 1600, 1600, 1600]])(
  'foto de %i por %i vira %i por %i',
  (largura, altura, novaLargura, novaAltura) => expect(medidas(largura, altura)).toEqual({ largura: novaLargura, altura: novaAltura }),
)

test('envia a foto reduzida, mostra na ordem, e a recusa aparece', async () => {
  let recusar = false
  const pedidos = simularApi({
    'GET /sessao': { corpo: atendente },
    'GET /ordens/7': { corpo: ordem() },
    'GET /servicos': { corpo: pagina([]) },
    'POST /ordens/7/fotos': () =>
      recusar ? { codigo: 400, corpo: { title: 'Confira os campos.', errors: { foto: ['A foto pode ter até 2 MB.'] } } } : { codigo: 201, corpo: [foto] },
  })
  const usuario = abrir('/ordens/7')
  const campo = await screen.findByLabelText(/Enviar foto/)
  await usuario.upload(campo, new File(['original grande'], 'carro.jpg', { type: 'image/jpeg' }))
  expect(await screen.findByRole('img', { name: 'Foto 1 do veículo' })).toHaveAttribute('src', expect.stringMatching(/\/api\/ordens\/7\/fotos\/31$/))
  const enviado = pedidos.find((p) => p.rota === 'POST /ordens/7/fotos')!.corpo as Blob
  expect(enviado.size).toBe('pequena'.length) // foi a reduzida, e não a original
  expect(screen.queryByRole('button', { name: /Excluir foto/ })).not.toBeInTheDocument() // só o gerente
  recusar = true
  await usuario.upload(screen.getByLabelText(/Enviar foto/), new File(['x'], 'outra.jpg', { type: 'image/jpeg' }))
  expect(await screen.findByRole('alert')).toHaveTextContent('A foto pode ter até 2 MB.')
  expect(screen.getByRole('img', { name: 'Foto 1 do veículo' })).toBeInTheDocument()
})

test('o gerente exclui a foto com confirmação, e na ordem concluída elas só aparecem', async () => {
  let estado: 'Aberta' | 'Concluida' = 'Aberta'
  const pedidos = simularApi({
    'GET /sessao': { corpo: gerente },
    'GET /ordens/7': () => ({ corpo: ordem({ estado }) }),
    'GET /servicos': { corpo: pagina([]) },
    'GET /ordens/7/fotos': { corpo: [foto] },
    'DELETE /ordens/7/fotos/31': { corpo: [] },
  })
  const usuario = abrir('/ordens/7')
  await usuario.click(await screen.findByRole('button', { name: 'Excluir foto 1' }))
  expect(pedidos.some((p) => p.rota.startsWith('DELETE'))).toBe(false)
  await usuario.click(screen.getByRole('button', { name: 'Sim, excluir' }))
  expect(await screen.findByText('Nenhuma foto ainda.')).toBeInTheDocument()

  cleanup()
  estado = 'Concluida'
  abrir('/ordens/7')
  expect(await screen.findByRole('img', { name: 'Foto 1 do veículo' })).toBeInTheDocument()
  expect(screen.queryByRole('button', { name: 'Excluir foto 1' })).not.toBeInTheDocument()
  expect(screen.queryByLabelText(/Enviar foto/)).not.toBeInTheDocument()
})
