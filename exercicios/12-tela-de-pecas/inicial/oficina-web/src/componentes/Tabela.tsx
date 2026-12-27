import type { ReactNode } from 'react'

export type Coluna<T> = { titulo: string; valor: (item: T) => ReactNode; numero?: boolean }

export function Tabela<T extends { id: number }>({ colunas, itens }: { colunas: Coluna<T>[]; itens: T[] }) {
  return (
    <table>
      <thead>
        <tr>
          {colunas.map((c) => <th key={c.titulo} scope="col" className={c.numero ? 'numero' : undefined}>{c.titulo}</th>)}
        </tr>
      </thead>
      <tbody>
        {itens.map((item) => (
          <tr key={item.id}>
            {colunas.map((c) => <td key={c.titulo} data-rotulo={c.titulo} className={c.numero ? 'numero' : undefined}>{c.valor(item)}</td>)}
          </tr>
        ))}
      </tbody>
    </table>
  )
}
