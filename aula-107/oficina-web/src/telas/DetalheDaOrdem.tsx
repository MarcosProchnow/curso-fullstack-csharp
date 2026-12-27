import { useParams } from 'react-router'
import { Etiqueta, Situacao, Titulo } from '../componentes/Basicos.tsx'
import { data, dataHora, numeroDaOrdem } from '../formatos.ts'
import type { Ordem } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'

export function DetalheDaOrdem() {
  const { id } = useParams()
  const ordem = useBusca<Ordem>(`/ordens/${id}`)

  return (
    <Situacao busca={ordem}>
      {(o) => (
        <>
          <Titulo texto={numeroDaOrdem(o.id)}><Etiqueta estado={o.estado} atrasada={o.atrasada} /></Titulo>
          <section className="folha" aria-label="Dados da ordem">
            <dl className="ficha">
              <div><dt>Cliente</dt><dd>{o.veiculo.cliente}</dd></div>
              <div><dt>Veículo</dt><dd>{o.veiculo.marca} {o.veiculo.modelo} {o.veiculo.ano} <span className="placa">{o.veiculo.placa}</span></dd></div>
              <div><dt>Aberta em</dt><dd>{dataHora(o.abertaEm)}</dd></div>
              <div><dt>Entrega prevista</dt><dd>{data(o.previsaoEntrega)}</dd></div>
              <div className="largo"><dt>Problema relatado</dt><dd>{o.problema}</dd></div>
            </dl>
          </section>
        </>
      )}
    </Situacao>
  )
}
