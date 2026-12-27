import { useState } from 'react'
import { Aviso, Botao, Situacao, Titulo } from '../componentes/Basicos.tsx'
import { FormularioDeServico } from '../componentes/FormularioDeServico.tsx'
import { Tabela } from '../componentes/Tabela.tsx'
import type { Coluna } from '../componentes/Tabela.tsx'
import { dinheiro } from '../formatos.ts'
import type { Pagina, Servico } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'

const colunas: Coluna<Servico>[] = [
  { titulo: 'Serviço', valor: (s) => s.nome },
  { titulo: 'Preço', valor: (s) => dinheiro(s.preco), numero: true },
]

export function Servicos() {
  const servicos = useBusca<Pagina<Servico>>('/servicos')
  const [cadastrando, setCadastrando] = useState(false)
  const [recado, setRecado] = useState<string | null>(null)

  function aoSalvar() {
    setCadastrando(false)
    setRecado('Cadastro salvo.')
    servicos.recarregar()
  }

  return (
    <>
      <Titulo texto="Serviços">
        {!cadastrando && <Botao tipo="principal" onClick={() => { setRecado(null); setCadastrando(true) }}>Novo serviço</Botao>}
      </Titulo>
      {recado && <Aviso tipo="certo">{recado}</Aviso>}
      {cadastrando && <FormularioDeServico aoSalvar={aoSalvar} aoFechar={() => setCadastrando(false)} />}
      <Situacao busca={servicos} vazio={(d) => d.total === 0 && 'Nenhum registro por aqui ainda.'}>
        {(d) => <Tabela colunas={colunas} itens={d.itens} />}
      </Situacao>
    </>
  )
}
