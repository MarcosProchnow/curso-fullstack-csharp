import { useEffect, useState } from 'react'
import { chamar, mensagemDe } from '../api.ts'
import type { Cliente, Pagina } from '../tipos.ts'
import { Campo } from './Basicos.tsx'

type Props = { valor: string; aoEscolher: (id: string) => void; erro?: string }

export function SelecaoDeCliente({ valor, aoEscolher, erro }: Props) {
  const [clientes, setClientes] = useState<Cliente[]>([])
  const [falha, setFalha] = useState<string>()

  useEffect(() => {
    chamar<Pagina<Cliente>>('/clientes?tamanho=100')
      .then((pagina) => setClientes(pagina.itens))
      .catch((e) => setFalha(mensagemDe(e)))
  }, [])

  return (
    <Campo rotulo="Cliente" erro={erro ?? falha}>
      {(ligacao) => (
        <select {...ligacao} value={valor} onChange={(e) => aoEscolher(e.target.value)}>
          <option value="">Escolha</option>
          {clientes.map((c) => <option key={c.id} value={c.id}>{c.nome}</option>)}
        </select>
      )}
    </Campo>
  )
}
