import { useState } from 'react'
import { ErroDaApi, chamar, mensagemDe } from '../api.ts'
import { lerDinheiro } from '../formatos.ts'
import { Aviso, Botao, Campo } from './Basicos.tsx'

type Props = { aoSalvar: () => void; aoFechar: () => void }

export function FormularioDeServico({ aoSalvar, aoFechar }: Props) {
  const [nome, setNome] = useState('')
  const [preco, setPreco] = useState('')
  const [erro, setErro] = useState<string | null>(null)
  const [erros, setErros] = useState<Record<string, string>>({})
  const [salvando, setSalvando] = useState(false)

  async function salvar() {
    setSalvando(true)
    setErro(null)
    setErros({})
    try {
      await chamar('/servicos', { metodo: 'POST', corpo: { nome, preco: lerDinheiro(preco) } })
      aoSalvar()
    } catch (e) {
      if (e instanceof ErroDaApi) setErros(e.campos)
      setErro(mensagemDe(e))
      setSalvando(false)
    }
  }

  return (
    <form className="folha" noValidate onSubmit={(e) => { e.preventDefault(); void salvar() }}>
      <h2>Novo serviço</h2>
      {erro && <Aviso tipo="erro">{erro}</Aviso>}
      <div className="campos">
        <Campo rotulo="Nome" erro={erros.nome}>
          {(ligacao) => <input {...ligacao} autoFocus value={nome} onChange={(e) => setNome(e.target.value)} />}
        </Campo>
        <Campo rotulo="Preço" dica="Exemplo: 120,00" erro={erros.preco}>
          {(ligacao) => <input {...ligacao} inputMode="decimal" value={preco} onChange={(e) => setPreco(e.target.value)} />}
        </Campo>
      </div>
      <div className="botoes">
        <Botao tipo="principal" enviar disabled={salvando}>{salvando ? 'Salvando…' : 'Salvar'}</Botao>
        <Botao onClick={aoFechar}>Voltar sem salvar</Botao>
      </div>
    </form>
  )
}
