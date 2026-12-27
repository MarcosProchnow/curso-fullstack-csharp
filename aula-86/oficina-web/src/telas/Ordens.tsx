import { useEffect, useState } from 'react'
import { chamar } from '../api.ts'
import { data, nomeDoEstado, numeroDaOrdem } from '../formatos.ts'
import type { OrdemNaLista, Pagina } from '../tipos.ts'

export function Ordens() {
  const [ordens, setOrdens] = useState<OrdemNaLista[] | null>(null) // null: ainda não chegou
  const [erro, setErro] = useState<string | null>(null)
  const [vez, setVez] = useState(0)

  useEffect(() => {
    chamar<Pagina<OrdemNaLista>>('/ordens')
      .then((pagina) => {
        setOrdens(pagina.itens)
        setErro(null)
      })
      .catch((e: Error) => setErro(e.message))
  }, [vez])

  return (
    <>
      <h1>Ordens de serviço</h1>
      {erro ? (
        <div className="aviso erro" role="alert">
          <p>{erro}</p>
          <button type="button" className="botao comum" onClick={() => setVez(vez + 1)}>Tentar de novo</button>
        </div>
      ) : ordens === null ? (
        <p className="carregando" role="status">Carregando…</p>
      ) : ordens.length === 0 ? (
        <p className="vazio">Nenhuma ordem ainda.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th scope="col">Ordem</th>
              <th scope="col">Situação</th>
              <th scope="col">Cliente</th>
              <th scope="col">Veículo</th>
              <th scope="col">Entrega prevista</th>
            </tr>
          </thead>
          <tbody>
            {ordens.map((o) => (
              <tr key={o.id}>
                <td data-rotulo="Ordem">{numeroDaOrdem(o.id)}</td>
                <td data-rotulo="Situação"><span className={`etiqueta ${o.estado.toLowerCase()}`}>{nomeDoEstado[o.estado]}</span></td>
                <td data-rotulo="Cliente">{o.cliente}</td>
                <td data-rotulo="Veículo">{o.modelo} {o.placa}</td>
                <td data-rotulo="Entrega prevista">{data(o.previsaoEntrega)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  )
}
