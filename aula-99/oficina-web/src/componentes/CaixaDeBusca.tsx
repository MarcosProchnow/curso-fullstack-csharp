import { useState } from 'react'
import { Botao } from './Basicos.tsx'

export function CaixaDeBusca({ rotulo, inicial = '', aoBuscar }: { rotulo: string; inicial?: string; aoBuscar: (texto: string) => void }) {
  const [texto, setTexto] = useState(inicial)
  return (
    <form
      className="busca"
      role="search"
      onSubmit={(e) => {
        e.preventDefault()
        aoBuscar(texto.trim())
      }}
    >
      <input type="search" aria-label={rotulo} placeholder={rotulo} value={texto} onChange={(e) => setTexto(e.target.value)} />
      <Botao enviar>Buscar</Botao>
    </form>
  )
}
