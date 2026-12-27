import { useState } from 'react'
import { Aviso, Botao, Situacao, Titulo } from '../componentes/Basicos.tsx'
import { FormularioDeCliente } from '../componentes/FormularioDeCliente.tsx'
import { Tabela } from '../componentes/Tabela.tsx'
import type { Coluna } from '../componentes/Tabela.tsx'
import { telefone } from '../formatos.ts'
import type { Cliente, Pagina } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'

const colunas: Coluna<Cliente>[] = [
  { titulo: 'Nome', valor: (c) => c.nome },
  { titulo: 'Telefone', valor: (c) => telefone(c.telefone) },
  { titulo: 'E-mail', valor: (c) => c.email ?? 'Não informado' },
]

export function Clientes() {
  const clientes = useBusca<Pagina<Cliente>>('/clientes')
  const [cadastrando, setCadastrando] = useState(false)
  const [recado, setRecado] = useState<string | null>(null)

  function aoSalvar() {
    setCadastrando(false)
    setRecado('Cadastro salvo.')
    clientes.recarregar()
  }

  return (
    <>
      <Titulo texto="Clientes">
        {!cadastrando && <Botao tipo="principal" onClick={() => { setRecado(null); setCadastrando(true) }}>Novo cliente</Botao>}
      </Titulo>
      {recado && <Aviso tipo="certo">{recado}</Aviso>}
      {cadastrando && <FormularioDeCliente aoSalvar={aoSalvar} aoFechar={() => setCadastrando(false)} />}
      <Situacao busca={clientes} vazio={(d) => d.total === 0 && 'Nenhum registro por aqui ainda.'}>
        {(d) => <Tabela colunas={colunas} itens={d.itens} />}
      </Situacao>
    </>
  )
}
