import { useEffect, useState } from 'react'
import type { Cliente, Pagina } from '../tipos.ts'

export function Clientes() {
  const [clientes, setClientes] = useState<Cliente[]>([])

  // o [] no fim faz a busca acontecer uma vez, quando a tela abre
  useEffect(() => {
    fetch(`${import.meta.env.VITE_API}/api/clientes`)
      .then((resposta) => resposta.json())
      .then((pagina: Pagina<Cliente>) => setClientes(pagina.itens))
  }, [])

  return (
    <>
      <h1>Clientes</h1>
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
    </>
  )
}
