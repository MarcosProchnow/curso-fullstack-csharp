import { useState } from 'react'
import { ordensDeExemplo } from '../ordensDeExemplo.ts'
import { CartaoDaOrdem } from './CartaoDaOrdem.tsx'

export function ListaDeOrdens() {
  const [texto, setTexto] = useState('')
  const encontradas = ordensDeExemplo.filter((o) => o.cliente.toLowerCase().includes(texto.trim().toLowerCase()))
  return (
    <section className="folha">
      <h2>Ordens de serviço</h2>
      <div className="campo">
        <label htmlFor="filtro">Filtrar por cliente</label>
        <input id="filtro" type="search" value={texto} onChange={(e) => setTexto(e.target.value)} />
      </div>
      {encontradas.length === 0 ? (
        <p>Nenhuma ordem encontrada.</p>
      ) : (
        encontradas.map((o) => (
          <CartaoDaOrdem key={o.id} numero={o.id} cliente={o.cliente} veiculo={o.veiculo} estado={o.estado} problema={o.problema} />
        ))
      )}
    </section>
  )
}
