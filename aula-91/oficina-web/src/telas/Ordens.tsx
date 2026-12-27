import { Etiqueta, Situacao, Titulo } from '../componentes/Basicos.tsx'
import { Tabela } from '../componentes/Tabela.tsx'
import type { Coluna } from '../componentes/Tabela.tsx'
import { data, numeroDaOrdem } from '../formatos.ts'
import type { OrdemNaLista, Pagina } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'

const colunas: Coluna<OrdemNaLista>[] = [
  { titulo: 'Ordem', valor: (o) => numeroDaOrdem(o.id) },
  { titulo: 'Situação', valor: (o) => <Etiqueta estado={o.estado} atrasada={o.atrasada} /> },
  { titulo: 'Cliente', valor: (o) => o.cliente },
  { titulo: 'Veículo', valor: (o) => `${o.modelo} ${o.placa}` },
  { titulo: 'Entrega prevista', valor: (o) => data(o.previsaoEntrega) },
]

export function Ordens() {
  const ordens = useBusca<Pagina<OrdemNaLista>>('/ordens')
  return (
    <>
      <Titulo texto="Ordens de serviço" />
      <Situacao busca={ordens} vazio={(d) => d.total === 0 && 'Nenhuma ordem ainda.'}>
        {(d) => <Tabela colunas={colunas} itens={d.itens} />}
      </Situacao>
    </>
  )
}
