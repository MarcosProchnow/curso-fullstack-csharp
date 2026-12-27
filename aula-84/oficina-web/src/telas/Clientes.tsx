import { useEffect, useState } from 'react'
import type { Cliente, Pagina } from '../tipos.ts'

export function Clientes() {
  const [clientes, setClientes] = useState<Cliente[] | null>(null) // null: ainda não chegou
  const [erro, setErro] = useState<string | null>(null)
  const [vez, setVez] = useState(0)

  useEffect(() => {
    fetch(`${import.meta.env.VITE_API}/api/clientes`)
      .then((resposta) => {
        if (!resposta.ok) throw new Error()
        return resposta.json()
      })
      .then((pagina: Pagina<Cliente>) => {
        setClientes(pagina.itens)
        setErro(null)
      })
      .catch(() => setErro('Não foi possível buscar os clientes. Tente de novo.'))
  }, [vez])

  return (
    <>
      <h1>Clientes</h1>
      {erro ? (
        <div className="aviso erro" role="alert">
          <p>{erro}</p>
          <button type="button" className="botao comum" onClick={() => setVez(vez + 1)}>Tentar de novo</button>
        </div>
      ) : clientes === null ? (
        <p className="carregando" role="status">Carregando…</p>
      ) : clientes.length === 0 ? (
        <p className="vazio">Nenhum registro por aqui ainda.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th scope="col">Nome</th>
              <th scope="col">Telefone</th>
            </tr>
          </thead>
          <tbody>
            {clientes.map((c) => (
              <tr key={c.id}>
                <td data-rotulo="Nome">{c.nome}</td>
                <td data-rotulo="Telefone">{c.telefone}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  )
}
