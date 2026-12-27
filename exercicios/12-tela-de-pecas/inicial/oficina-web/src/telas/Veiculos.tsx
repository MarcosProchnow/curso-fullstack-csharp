import { useState } from 'react'
import { Aviso, Botao, Situacao, Titulo } from '../componentes/Basicos.tsx'
import { FormularioDeVeiculo } from '../componentes/FormularioDeVeiculo.tsx'
import { Tabela } from '../componentes/Tabela.tsx'
import type { Coluna } from '../componentes/Tabela.tsx'
import type { Pagina, Veiculo } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'

const colunas: Coluna<Veiculo>[] = [
  { titulo: 'Placa', valor: (v) => v.placa },
  { titulo: 'Veículo', valor: (v) => `${v.marca} ${v.modelo}` },
  { titulo: 'Ano', valor: (v) => v.ano },
  { titulo: 'Cliente', valor: (v) => v.cliente },
]

export function Veiculos() {
  const veiculos = useBusca<Pagina<Veiculo>>('/veiculos')
  const [cadastrando, setCadastrando] = useState(false)
  const [recado, setRecado] = useState<string | null>(null)

  function aoSalvar() {
    setCadastrando(false)
    setRecado('Cadastro salvo.')
    veiculos.recarregar()
  }

  return (
    <>
      <Titulo texto="Veículos">
        {!cadastrando && <Botao tipo="principal" onClick={() => { setRecado(null); setCadastrando(true) }}>Novo veículo</Botao>}
      </Titulo>
      {recado && <Aviso tipo="certo">{recado}</Aviso>}
      {cadastrando && <FormularioDeVeiculo aoSalvar={aoSalvar} aoFechar={() => setCadastrando(false)} />}
      <Situacao busca={veiculos} vazio={(d) => d.total === 0 && 'Nenhum registro por aqui ainda.'}>
        {(d) => <Tabela colunas={colunas} itens={d.itens} />}
      </Situacao>
    </>
  )
}
