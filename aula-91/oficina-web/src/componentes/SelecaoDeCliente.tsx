import type { Cliente, Pagina } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'
import { Campo } from './Basicos.tsx'

type Props = { valor: string; aoEscolher: (id: string) => void; erro?: string }

export function SelecaoDeCliente({ valor, aoEscolher, erro }: Props) {
  const clientes = useBusca<Pagina<Cliente>>('/clientes?tamanho=100')
  return (
    <Campo rotulo="Cliente" erro={erro ?? clientes.erro}>
      {(ligacao) => (
        <select {...ligacao} value={valor} onChange={(e) => aoEscolher(e.target.value)}>
          <option value="">Escolha</option>
          {(clientes.dados?.itens ?? []).map((c) => <option key={c.id} value={c.id}>{c.nome}</option>)}
        </select>
      )}
    </Campo>
  )
}
