import { useState } from 'react'
import { useParams } from 'react-router'
import { ErroDaApi, chamar, mensagemDe } from '../api.ts'
import { Aviso, Botao, Campo, Etiqueta, Situacao, Titulo } from '../componentes/Basicos.tsx'
import { Escolha } from '../componentes/Escolha.tsx'
import { data, dataHora, dinheiro, lerInteiro, numeroDaOrdem } from '../formatos.ts'
import type { ItemDaOrdem, Ordem, Peca, Servico } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'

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
            </dl>
          </section>
          <Orcamento ordem={o} mudar={mudar} ocupado={ocupado} />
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
