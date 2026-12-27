import { useEffect, useState } from 'react'
import { chamar, mensagemDe } from '../api.ts'
import { Aviso, Botao, Titulo } from '../componentes/Basicos.tsx'
import { FormularioDeVeiculo } from '../componentes/FormularioDeVeiculo.tsx'
import { Tabela } from '../componentes/Tabela.tsx'
import type { Coluna } from '../componentes/Tabela.tsx'
import type { Pagina, Veiculo } from '../tipos.ts'

const colunas: Coluna<Veiculo>[] = [
  { titulo: 'Placa', valor: (v) => v.placa },
  { titulo: 'Veículo', valor: (v) => `${v.marca} ${v.modelo}` },
  { titulo: 'Ano', valor: (v) => v.ano },
  { titulo: 'Cliente', valor: (v) => v.cliente },
]

export function Veiculos() {
  const [veiculos, setVeiculos] = useState<Veiculo[] | null>(null)
  const [erro, setErro] = useState<string | null>(null)
  const [vez, setVez] = useState(0)
  const [cadastrando, setCadastrando] = useState(false)
  const [recado, setRecado] = useState<string | null>(null)

  useEffect(() => {
    chamar<Pagina<Veiculo>>('/veiculos')
      .then((pagina) => {
        setVeiculos(pagina.itens)
        setErro(null)
      })
      .catch((e) => setErro(mensagemDe(e)))
  }, [vez])

  function aoSalvar() {
    setCadastrando(false)
    setRecado('Cadastro salvo.')
    setVez(vez + 1)
  }

  return (
    <>
      <Titulo texto="Veículos">
        {!cadastrando && <Botao tipo="principal" onClick={() => { setRecado(null); setCadastrando(true) }}>Novo veículo</Botao>}
      </Titulo>
      {recado && <Aviso tipo="certo">{recado}</Aviso>}
      {cadastrando && <FormularioDeVeiculo aoSalvar={aoSalvar} aoFechar={() => setCadastrando(false)} />}
      {erro ? (
        <Aviso tipo="erro">
          <p>{erro}</p>
          <Botao onClick={() => setVez(vez + 1)}>Tentar de novo</Botao>
        </Aviso>
      ) : veiculos === null ? (
        <p className="carregando" role="status">Carregando…</p>
      ) : veiculos.length === 0 ? (
        <p className="vazio">Nenhum registro por aqui ainda.</p>
      ) : (
        <Tabela colunas={colunas} itens={veiculos} />
      )}
    </>
  )
}
