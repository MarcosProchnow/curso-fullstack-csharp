import { useEffect, useState } from 'react'
import { chamar } from '../api.ts'
import type { Pagina, Veiculo } from '../tipos.ts'

export function Veiculos() {
  const [veiculos, setVeiculos] = useState<Veiculo[] | null>(null) // null: ainda não chegou
  const [erro, setErro] = useState<string | null>(null)
  const [vez, setVez] = useState(0)

  useEffect(() => {
    chamar<Pagina<Veiculo>>('/veiculos')
      .then((pagina) => {
        setVeiculos(pagina.itens)
        setErro(null)
      })
      .catch((e: Error) => setErro(e.message))
  }, [vez])

  return (
    <>
      <h1>Veículos</h1>
      {erro ? (
        <div className="aviso erro" role="alert">
          <p>{erro}</p>
          <button type="button" className="botao comum" onClick={() => setVez(vez + 1)}>Tentar de novo</button>
        </div>
      ) : veiculos === null ? (
        <p className="carregando" role="status">Carregando…</p>
      ) : veiculos.length === 0 ? (
        <p className="vazio">Nenhum registro por aqui ainda.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th scope="col">Placa</th>
              <th scope="col">Veículo</th>
              <th scope="col">Ano</th>
              <th scope="col">Cliente</th>
            </tr>
          </thead>
          <tbody>
            {veiculos.map((v) => (
              <tr key={v.id}>
                <td data-rotulo="Placa">{v.placa}</td>
                <td data-rotulo="Veículo">{v.marca} {v.modelo}</td>
                <td data-rotulo="Ano">{v.ano}</td>
                <td data-rotulo="Cliente">{v.cliente}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  )
}
