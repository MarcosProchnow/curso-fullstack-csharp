import { useEffect, useState } from 'react'
import { chamar, mensagemDe } from '../api.ts'
import { Aviso, Botao, Titulo } from '../componentes/Basicos.tsx'
import { FormularioDeServico } from '../componentes/FormularioDeServico.tsx'
import { Tabela } from '../componentes/Tabela.tsx'
import type { Coluna } from '../componentes/Tabela.tsx'
import { dinheiro } from '../formatos.ts'
import type { Pagina, Servico } from '../tipos.ts'

const colunas: Coluna<Servico>[] = [
  { titulo: 'Serviço', valor: (s) => s.nome },
  { titulo: 'Preço', valor: (s) => dinheiro(s.preco), numero: true },
]

export function Servicos() {
  const [servicos, setServicos] = useState<Servico[] | null>(null)
  const [erro, setErro] = useState<string | null>(null)
  const [vez, setVez] = useState(0)
  const [cadastrando, setCadastrando] = useState(false)
  const [recado, setRecado] = useState<string | null>(null)

  useEffect(() => {
    chamar<Pagina<Servico>>('/servicos')
      .then((pagina) => {
        setServicos(pagina.itens)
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
      <Titulo texto="Serviços">
        {!cadastrando && <Botao tipo="principal" onClick={() => { setRecado(null); setCadastrando(true) }}>Novo serviço</Botao>}
      </Titulo>
      {recado && <Aviso tipo="certo">{recado}</Aviso>}
      {cadastrando && <FormularioDeServico aoSalvar={aoSalvar} aoFechar={() => setCadastrando(false)} />}
      {erro ? (
        <Aviso tipo="erro">
          <p>{erro}</p>
          <Botao onClick={() => setVez(vez + 1)}>Tentar de novo</Botao>
        </Aviso>
      ) : servicos === null ? (
        <p className="carregando" role="status">Carregando…</p>
      ) : servicos.length === 0 ? (
        <p className="vazio">Nenhum registro por aqui ainda.</p>
      ) : (
        <Tabela colunas={colunas} itens={servicos} />
      )}
    </>
  )
}
