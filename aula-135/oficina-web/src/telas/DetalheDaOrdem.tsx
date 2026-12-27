import { useState } from 'react'
import { useParams } from 'react-router'
import { ErroDaApi, chamar, mensagemDe } from '../api.ts'
import { Aviso, Botao, Campo, Etiqueta, Situacao, Titulo } from '../componentes/Basicos.tsx'
import { Escolha } from '../componentes/Escolha.tsx'
import { data, dataHora, dinheiro, hoje, lerInteiro, numeroDaOrdem } from '../formatos.ts'
import { useSessao } from '../sessao.ts'
import type { ItemDaOrdem, Ordem, Peca, Servico } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'
import { FotosDaOrdem } from './FotosDaOrdem.tsx'

/** Faz a mudança na API e devolve o erro, se houver. A tela mostra sempre a ordem que o servidor respondeu. */
type Mudar = (caminho: string, metodo: 'POST' | 'PUT' | 'DELETE', corpo?: unknown) => Promise<ErroDaApi | null>

export function DetalheDaOrdem() {
  const { id } = useParams()
  const ordem = useBusca<Ordem>(`/ordens/${id}`)
  const [erro, setErro] = useState<string | null>(null)
  const [ocupado, setOcupado] = useState(false)

  const mudar: Mudar = async (caminho, metodo, corpo) => {
    setOcupado(true)
    setErro(null)
    try {
      ordem.trocar(await chamar<Ordem>(`/ordens/${id}${caminho}`, { metodo, corpo }))
      return null
    } catch (e) {
      const problema = e instanceof ErroDaApi ? e : new ErroDaApi(0, mensagemDe(e))
      setErro(Object.values(problema.campos)[0] ?? problema.message)
      // 409: a ordem ou o estoque mudou. Busca de novo para mostrar a situação real.
      if (problema.codigo === 409) ordem.recarregar()
      return problema
    } finally {
      setOcupado(false)
    }
  }

  return (
    <Situacao busca={ordem}>
      {(o) => (
        <>
          <Titulo texto={numeroDaOrdem(o.id)}><Etiqueta estado={o.estado} atrasada={o.atrasada} /></Titulo>
          {erro && <Aviso tipo="erro">{erro}</Aviso>}
          <section className="folha" aria-label="Dados da ordem">
            <dl className="ficha">
              <div><dt>Cliente</dt><dd>{o.veiculo.cliente}</dd></div>
              <div><dt>Veículo</dt><dd>{o.veiculo.marca} {o.veiculo.modelo} {o.veiculo.ano} <span className="placa">{o.veiculo.placa}</span></dd></div>
              <div><dt>Aberta em</dt><dd>{dataHora(o.abertaEm)}</dd></div>
              <div><dt>Entrega prevista</dt><dd>{data(o.previsaoEntrega)}</dd></div>
              <div className="largo"><dt>Problema relatado</dt><dd>{o.problema}</dd></div>
              {o.aprovadaEm && (
                <div className="largo">
                  <dt>Aprovação</dt>
                  <dd>{o.autorizadaPor}, por {o.meioAprovacao === 'Presencial' ? 'conversa presencial' : o.meioAprovacao?.toLowerCase()}, em {dataHora(o.aprovadaEm)}. Lançada por {o.aprovadaPorUsuario}.</dd>
                </div>
              )}
              {o.concluidaEm && <div><dt>Concluída em</dt><dd>{dataHora(o.concluidaEm)}</dd></div>}
              {o.garantiaAte && <div><dt>Garantia até</dt><dd>{data(o.garantiaAte)}</dd></div>}
              {o.canceladaEm && <div className="largo"><dt>Cancelamento</dt><dd>{o.motivoCancelamento}, em {dataHora(o.canceladaEm)}</dd></div>}
            </dl>
          </section>
          <Orcamento ordem={o} mudar={mudar} ocupado={ocupado} />
          <FotosDaOrdem ordem={o} />
          <Decisao ordem={o} mudar={mudar} ocupado={ocupado} />
          {o.estado === 'Concluida' && <Garantia ordem={o} />}
        </>
      )}
    </Situacao>
  )
}

function Orcamento({ ordem, mudar, ocupado }: { ordem: Ordem; mudar: Mudar; ocupado: boolean }) {
  const aberta = ordem.estado === 'Aberta'
  return (
    <section className="folha" aria-label="Orçamento">
      <h2>Orçamento</h2>
      {ordem.itens.length === 0 ? (
        <p className="vazio">Nenhum item ainda.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th scope="col">Item</th>
              <th scope="col" className="numero">Preço</th>
              <th scope="col" className="numero">Quantidade</th>
              <th scope="col" className="numero">Total</th>
              {aberta && <th scope="col">Ações</th>}
            </tr>
          </thead>
          <tbody>
            {ordem.itens.map((item) => (
              <tr key={item.id}>
                <td data-rotulo="Item">
                  {item.descricao} <small>{item.pecaId ? 'peça' : 'serviço'}</small>
                  {item.falta && <span className="etiqueta atrasada">Falta peça: há {item.estoque}</span>}
                </td>
                <td data-rotulo="Preço" className="numero">{dinheiro(item.precoUnitario)}</td>
                <td data-rotulo="Quantidade" className="numero">
                  {aberta ? <Quantidade key={item.quantidade} item={item} mudar={mudar} ocupado={ocupado} /> : item.quantidade}
                </td>
                <td data-rotulo="Total" className="numero">{dinheiro(item.total)}</td>
                {aberta && (
                  <td className="acoes">
                    <Botao tipo="discreto" disabled={ocupado} aria-label={`Remover ${item.descricao}`} onClick={() => mudar(`/itens/${item.id}`, 'DELETE')}>Remover</Botao>
                  </td>
                )}
              </tr>
            ))}
          </tbody>
        </table>
      )}
      <dl className="totais">
        <div><dt>Soma dos itens</dt><dd>{dinheiro(ordem.subtotal)}</dd></div>
        <div><dt>Desconto</dt><dd>{dinheiro(ordem.desconto)}</dd></div>
        <div className="total"><dt>Total</dt><dd>{dinheiro(ordem.total)}</dd></div>
      </dl>
      {aberta && <NovoItem mudar={mudar} ocupado={ocupado} />}
    </section>
  )
}

/** Grava ao sair do campo ou apertar Enter. Se a API recusar, volta ao número anterior. */
function Quantidade({ item, mudar, ocupado }: { item: ItemDaOrdem; mudar: Mudar; ocupado: boolean }) {
  const [texto, setTexto] = useState(String(item.quantidade))
  async function gravar() {
    if (texto === String(item.quantidade)) return
    const erro = await mudar(`/itens/${item.id}`, 'PUT', { quantidade: lerInteiro(texto) })
    if (erro) setTexto(String(item.quantidade))
  }
  return (
    <input
      className="quantidade"
      aria-label={`Quantidade de ${item.descricao}`}
      inputMode="numeric"
      value={texto}
      disabled={ocupado}
      onChange={(e) => setTexto(e.target.value)}
      onBlur={gravar}
      onKeyDown={(e) => { if (e.key === 'Enter') e.currentTarget.blur() }}
    />
  )
}

function NovoItem({ mudar, ocupado }: { mudar: Mudar; ocupado: boolean }) {
  const [tipo, setTipo] = useState<'servico' | 'peca'>('servico')
  const [id, setId] = useState<number | null>(null)
  const [quantidade, setQuantidade] = useState('1')
  const [erros, setErros] = useState<Record<string, string>>({})
  const [vez, setVez] = useState(0)

  async function incluir() {
    if (id === null) {
      setErros({ item: 'Escolha um item da lista.' })
      return
    }
    const erro = await mudar('/itens', 'POST', { [tipo === 'servico' ? 'servicoId' : 'pecaId']: id, quantidade: lerInteiro(quantidade) })
    setErros(erro?.campos ?? {})
    if (erro) return
    setId(null)
    setQuantidade('1')
    setVez(vez + 1) // limpa o filtro
  }

  const escolher = (novo: 'servico' | 'peca') => { setTipo(novo); setId(null); setErros({}) }
  const comuns = { valor: id, aoEscolher: setId, erro: erros.item ?? erros.servicoId ?? erros.pecaId }
  return (
    <form className="novo-item" aria-label="Incluir item" noValidate onSubmit={(e) => { e.preventDefault(); void incluir() }}>
      <h3>Incluir item</h3>
      <fieldset>
        <legend>Tipo</legend>
        <label><input type="radio" name="tipo" checked={tipo === 'servico'} onChange={() => escolher('servico')} /> Serviço</label>
        <label><input type="radio" name="tipo" checked={tipo === 'peca'} onChange={() => escolher('peca')} /> Peça</label>
      </fieldset>
      {tipo === 'servico' ? (
        <Escolha<Servico> key={`s${vez}`} rotulo="Serviço" caminho="/servicos" descrever={(s) => `${s.nome}, ${dinheiro(s.preco)}`} {...comuns} />
      ) : (
        <Escolha<Peca> key={`p${vez}`} rotulo="Peça" caminho="/pecas" descrever={(p) => `${p.nome}, ${dinheiro(p.preco)}, ${p.estoque} em estoque`} {...comuns} />
      )}
      <Campo rotulo="Quantidade" erro={erros.quantidade}>
        {(ligacao) => <input {...ligacao} className="quantidade" inputMode="numeric" value={quantidade} onChange={(e) => setQuantidade(e.target.value)} />}
      </Campo>
      <Botao tipo="principal" enviar disabled={ocupado}>Incluir</Botao>
    </form>
  )
}

function Decisao({ ordem, mudar, ocupado }: { ordem: Ordem; mudar: Mudar; ocupado: boolean }) {
  const { ehGerente } = useSessao()
  const [acao, setAcao] = useState<'aprovar' | 'concluir' | 'cancelar' | null>(null)
  const [autorizadaPor, setAutorizadaPor] = useState(ordem.veiculo.cliente)
  const [meio, setMeio] = useState('')
  const [motivo, setMotivo] = useState('')
  const [erros, setErros] = useState<Record<string, string>>({})
  const aberta = ordem.estado === 'Aberta'
  const aprovada = ordem.estado === 'Aprovada'
  if (!aberta && !aprovada) return null

  const faltas = ordem.itens.filter((i) => i.falta)
  const abrir = (nova: typeof acao) => { setAcao(nova); setErros({}) }
  async function enviar(caminho: string, corpo?: unknown) {
    const erro = await mudar(caminho, 'POST', corpo)
    setErros(erro?.campos ?? {})
    if (!erro) setAcao(null)
  }

  return (
    <section className="folha" aria-label="Decisão">
      <h2>{aberta ? 'O cliente respondeu?' : 'Serviço em andamento'}</h2>
      {faltas.length > 0 && (
        <Aviso tipo="alerta">
          Falta peça para aprovar: {faltas.map((i) => `${i.descricao} (precisa de ${i.quantidade}, há ${i.estoque})`).join('; ')}.
        </Aviso>
      )}
      {acao === null && (
        <div className="botoes">
          {aberta && <Botao tipo="principal" disabled={ordem.itens.length === 0} onClick={() => abrir('aprovar')}>Aprovar orçamento</Botao>}
          {aprovada && <Botao tipo="principal" onClick={() => abrir('concluir')}>Concluir e entregar</Botao>}
          {(aberta || ehGerente) && <Botao onClick={() => abrir('cancelar')}>{aberta ? 'Recusar ou cancelar' : 'Cancelar ordem'}</Botao>}
        </div>
      )}
      {acao === null && aberta && ordem.itens.length === 0 && <p className="dica">Inclua ao menos um item para aprovar.</p>}
      {acao === null && aprovada && !ehGerente && <p className="dica">Só o gerente cancela uma ordem aprovada.</p>}

      {acao === 'aprovar' && (
        <form aria-label="Aprovar orçamento" noValidate onSubmit={(e) => { e.preventDefault(); void enviar('/aprovacao', { autorizadaPor, meio: meio || null }) }}>
          <p>Total a aprovar: <strong>{dinheiro(ordem.total)}</strong>. As peças saem do estoque.</p>
          <Campo rotulo="Quem autorizou" erro={erros.autorizadaPor}>
            {(ligacao) => <input {...ligacao} autoFocus value={autorizadaPor} onChange={(e) => setAutorizadaPor(e.target.value)} />}
          </Campo>
          <Campo rotulo="Como autorizou" erro={erros.meio}>
            {(ligacao) => (
              <select {...ligacao} value={meio} onChange={(e) => setMeio(e.target.value)}>
                <option value="">Escolha</option>
                <option value="Presencial">Presencial</option>
                <option value="Telefone">Telefone</option>
                <option value="Mensagem">Mensagem</option>
              </select>
            )}
          </Campo>
          <div className="botoes">
            <Botao tipo="principal" enviar disabled={ocupado}>Confirmar aprovação</Botao>
            <Botao onClick={() => abrir(null)}>Voltar</Botao>
          </div>
        </form>
      )}

      {acao === 'concluir' && (
        <div>
          <p>O veículo foi entregue ao cliente? A garantia de 90 dias começa hoje, e a ordem não muda mais.</p>
          <div className="botoes">
            <Botao tipo="principal" disabled={ocupado} onClick={() => enviar('/conclusao')}>Sim, concluir</Botao>
            <Botao autoFocus onClick={() => abrir(null)}>Voltar</Botao>
          </div>
        </div>
      )}

      {acao === 'cancelar' && (
        <form aria-label="Cancelar ordem" noValidate onSubmit={(e) => { e.preventDefault(); void enviar('/cancelamento', { motivo }) }}>
          <p>{aprovada ? 'As peças voltam ao estoque. ' : ''}A ordem cancelada não pode ser reaberta.</p>
          <Campo rotulo="Motivo" erro={erros.motivo} dica="Exemplo: orçamento recusado">
            {(ligacao) => <input {...ligacao} autoFocus maxLength={200} value={motivo} onChange={(e) => setMotivo(e.target.value)} />}
          </Campo>
          <div className="botoes">
            <Botao tipo="perigo" enviar disabled={ocupado}>Cancelar a ordem</Botao>
            <Botao onClick={() => abrir(null)}>Voltar</Botao>
          </div>
        </form>
      )}
    </section>
  )
}

function Garantia({ ordem }: { ordem: Ordem }) {
  const [retorno, setRetorno] = useState(hoje())
  const [resposta, setResposta] = useState<{ tipo: 'certo' | 'alerta'; texto: string } | null>(null)
  const [erro, setErro] = useState<string | undefined>()

  async function conferir() {
    setResposta(null)
    setErro(undefined)
    try {
      const g = await chamar<{ retorno: string; validaAte: string; valida: boolean }>(`/ordens/${ordem.id}/garantia?retorno=${retorno}`)
      setResposta(g.valida
        ? { tipo: 'certo', texto: `Em ${data(g.retorno)}, o serviço está na garantia.` }
        : { tipo: 'alerta', texto: `Em ${data(g.retorno)}, a garantia já terminou. Valia até ${data(g.validaAte)}.` })
    } catch (e) {
      setErro(e instanceof ErroDaApi ? (e.campos.retorno ?? e.message) : mensagemDe(e))
    }
  }

  return (
    <section className="folha" aria-label="Garantia">
      <h2>O cliente voltou?</h2>
      <form className="em-linha" noValidate onSubmit={(e) => { e.preventDefault(); void conferir() }}>
        <Campo rotulo="Data do retorno" erro={erro}>
          {(ligacao) => <input {...ligacao} type="date" value={retorno} onChange={(e) => setRetorno(e.target.value)} />}
        </Campo>
        <Botao enviar>Conferir garantia</Botao>
      </form>
      {resposta && <Aviso tipo={resposta.tipo}>{resposta.texto}</Aviso>}
    </section>
  )
}
