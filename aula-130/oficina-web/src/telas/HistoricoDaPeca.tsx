import { Link, useParams, useSearchParams } from 'react-router'
import { parametros } from '../api.ts'
import { Paginacao, Situacao, Titulo } from '../componentes/Basicos.tsx'
import { comSinal, dataHora, nomeDoMovimento, numeroDaOrdem } from '../formatos.ts'
import type { Movimento, Pagina, Peca } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'

/** Para onde foi a peça, quando e por quem. Só o gerente chega aqui. */
export function HistoricoDaPeca() {
  const { id } = useParams()
  const [url, setUrl] = useSearchParams()
  const pagina = Number(url.get('pagina')) || 1
  const peca = useBusca<Peca>(`/pecas/${id}`)
  const movimentos = useBusca<Pagina<Movimento>>(`/pecas/${id}/movimentos` + parametros({ pagina: pagina > 1 ? pagina : null }))

  return (
    <Situacao busca={peca}>
      {(p) => (
        <>
          <Titulo texto={`Histórico de ${p.nome}`}>
            <Link className="botao comum" to="/pecas">Voltar às peças</Link>
          </Titulo>
          <p>Código {p.codigo}. Hoje há <strong>{p.estoque}</strong> em estoque.</p>
          <Situacao busca={movimentos} vazio={(d) => d.total === 0 && 'Esta peça ainda não entrou no estoque.'}>
            {(d) => (
              <>
                <table>
                  <thead>
                    <tr>
                      <th scope="col">Quando</th>
                      <th scope="col">Movimento</th>
                      <th scope="col" className="numero">Quantidade</th>
                      <th scope="col" className="numero">Saldo depois</th>
                      <th scope="col">Ordem</th>
                      <th scope="col">Quem</th>
                    </tr>
                  </thead>
                  <tbody>
                    {d.itens.map((m) => (
                      <tr key={m.id}>
                        <td data-rotulo="Quando">{dataHora(m.quando)}</td>
                        <td data-rotulo="Movimento">{nomeDoMovimento[m.tipo]}</td>
                        <td data-rotulo="Quantidade" className="numero">{comSinal(m.quantidade)}</td>
                        <td data-rotulo="Saldo depois" className="numero">{m.saldoDepois}</td>
                        <td data-rotulo="Ordem">{m.ordemId ? <Link to={`/ordens/${m.ordemId}`}>{numeroDaOrdem(m.ordemId)}</Link> : 'Nenhuma'}</td>
                        <td data-rotulo="Quem">{m.usuario ?? 'Sistema'}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
                <Paginacao numero={d.numero} tamanho={d.tamanho} total={d.total} aoMudar={(n) => setUrl(n > 1 ? { pagina: String(n) } : {})} />
              </>
            )}
          </Situacao>
        </>
      )}
    </Situacao>
  )
}
