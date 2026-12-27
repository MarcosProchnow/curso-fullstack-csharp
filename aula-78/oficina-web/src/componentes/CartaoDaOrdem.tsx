type Props = {
  numero: number
  cliente: string
  veiculo: string
  estado: string
}

export function CartaoDaOrdem({ numero, cliente, veiculo, estado }: Props) {
  return (
    <article>
      <h3>OS {numero} <span className="etiqueta">{estado}</span></h3>
      <p>{cliente}, {veiculo}</p>
    </article>
  )
}
