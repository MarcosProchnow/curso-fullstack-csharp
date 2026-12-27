import { useState } from 'react'

type Props = {
  numero: number
  cliente: string
  veiculo: string
  estado: string
  problema: string
}

export function CartaoDaOrdem({ numero, cliente, veiculo, estado, problema }: Props) {
  const [aberto, setAberto] = useState(false)
  return (
    <article>
      <h3>OS {numero} <span className="etiqueta">{estado}</span></h3>
      <p>{cliente}, {veiculo}</p>
      {aberto && <p>{problema}</p>}
      <button type="button" className="botao comum" aria-expanded={aberto} onClick={() => setAberto(!aberto)}>
        {aberto ? 'Esconder o problema' : 'Ver o problema'}
      </button>
    </article>
  )
}
