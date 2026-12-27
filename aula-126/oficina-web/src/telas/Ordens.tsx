import { Link, useSearchParams } from 'react-router'
import { parametros } from '../api.ts'
import { Botao, Etiqueta, Paginacao, Situacao, Titulo } from '../componentes/Basicos.tsx'
import { CaixaDeBusca } from '../componentes/CaixaDeBusca.tsx'
import { data, dinheiro, nomeDoEstado, numeroDaOrdem } from '../formatos.ts'
import type { Estado, OrdemNaLista, Pagina, Veiculo } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'

export function Ordens() {
  // os filtros ficam no endereço: voltar e recarregar não perdem a busca
  const [url, setUrl] = useSearchParams()
  const filtro = (nome: string) => url.get(nome) ?? ''
  const lista = useBusca<Pagina<OrdemNaLista>>('/ordens' + parametros(Object.fromEntries(url)))

  function mudar(mudancas: Record<string, string>) {
    const nova = new URLSearchParams(url)
    nova.delete('pagina')
    for (const [nome, valor] of Object.entries(mudancas)) {
      if (valor) nova.set(nome, valor)
      else nova.delete(nome)
    }
    setUrl(nova)
  }

  return (
    <>
      <Titulo texto="Ordens de serviço">
        <Link className="botao principal" to="/ordens/nova">Nova ordem</Link>
      </Titulo>
      <div className="filtros">
        <CaixaDeBusca key={filtro('busca')} rotulo="Buscar por número, placa ou cliente" inicial={filtro('busca')} aoBuscar={(busca) => mudar({ busca })} />
        <label className="marcar">
          Estado
          <select value={filtro('estado')} onChange={(e) => mudar({ estado: e.target.value })}>
            <option value="">Todos</option>
            {(Object.keys(nomeDoEstado) as Estado[]).map((e) => <option key={e} value={e}>{nomeDoEstado[e]}</option>)}
          </select>
        </label>
        <label className="marcar">
          <input type="checkbox" checked={filtro('atrasadas') === 'true'} onChange={(e) => mudar({ atrasadas: e.target.checked ? 'true' : '' })} /> Só atrasadas
        </label>
      </div>
      {filtro('veiculoId') && <SoDeUmVeiculo id={filtro('veiculoId')} aoMostrarTodas={() => mudar({ veiculoId: '' })} />}
      <Situacao busca={lista} vazio={(d) => d.total === 0 && (url.size > 0 ? 'Nenhuma ordem com estes filtros.' : 'Nenhuma ordem ainda. Abra a primeira em "Nova ordem".')}>
        {(d) => (
          <>
            <table>
              <thead>
                <tr>
                  <th scope="col">Ordem</th>
                  <th scope="col">Situação</th>
                  <th scope="col">Cliente</th>
                  <th scope="col">Veículo</th>
                  <th scope="col">Entrega prevista</th>
                  <th scope="col" className="numero">Total</th>
                </tr>
              </thead>
              <tbody>
                {d.itens.map((o) => (
                  <tr key={o.id}>
                    <td data-rotulo="Ordem"><Link to={`/ordens/${o.id}`}>{numeroDaOrdem(o.id)}</Link></td>
                    <td data-rotulo="Situação"><Etiqueta estado={o.estado} atrasada={o.atrasada} /></td>
                    <td data-rotulo="Cliente">{o.cliente}</td>
                    <td data-rotulo="Veículo">{o.modelo} <span className="placa">{o.placa}</span></td>
                    <td data-rotulo="Entrega prevista">{data(o.previsaoEntrega)}</td>
                    <td data-rotulo="Total" className="numero">{dinheiro(o.total)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
            <Paginacao numero={d.numero} tamanho={d.tamanho} total={d.total} aoMudar={(n) => mudar({ pagina: n > 1 ? String(n) : '' })} />
          </>
        )}
      </Situacao>
    </>
  )
}

/** Sem este recado, a lista filtrada parece ser a lista inteira. */
function SoDeUmVeiculo({ id, aoMostrarTodas }: { id: string; aoMostrarTodas: () => void }) {
  const { dados: v } = useBusca<Veiculo>(`/veiculos/${encodeURIComponent(id)}`)
  return (
    <p>
      Só as ordens de <strong>{v ? `${v.modelo} ${v.placa}` : 'um veículo'}</strong>. <Botao tipo="discreto" onClick={aoMostrarTodas}>Mostrar todas</Botao>
    </p>
  )
}
