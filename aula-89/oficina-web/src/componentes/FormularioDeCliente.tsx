import { useState } from 'react'
import { ErroDaApi, chamar, mensagemDe } from '../api.ts'
import { Aviso, Botao, Campo } from './Basicos.tsx'

type Props = { aoSalvar: () => void; aoFechar: () => void }

export function FormularioDeCliente({ aoSalvar, aoFechar }: Props) {
  const [nome, setNome] = useState('')
  const [telefone, setTelefone] = useState('')
  const [email, setEmail] = useState('')
  const [erro, setErro] = useState<string | null>(null)
  const [erros, setErros] = useState<Record<string, string>>({})
  const [salvando, setSalvando] = useState(false)

  async function salvar() {
    setSalvando(true)
    setErro(null)
    setErros({})
    try {
      await chamar('/clientes', { metodo: 'POST', corpo: { nome, telefone, email } })
      aoSalvar()
    } catch (e) {
      if (e instanceof ErroDaApi) setErros(e.campos)
      setErro(mensagemDe(e))
      setSalvando(false)
    }
  }

  return (
    <form className="folha" noValidate onSubmit={(e) => { e.preventDefault(); void salvar() }}>
      <h2>Novo cliente</h2>
      {erro && <Aviso tipo="erro">{erro}</Aviso>}
      <div className="campos">
        <Campo rotulo="Nome" erro={erros.nome}>
          {(ligacao) => <input {...ligacao} autoFocus value={nome} onChange={(e) => setNome(e.target.value)} />}
        </Campo>
        <Campo rotulo="Telefone" dica="Com DDD" erro={erros.telefone}>
          {(ligacao) => <input {...ligacao} inputMode="tel" value={telefone} onChange={(e) => setTelefone(e.target.value)} />}
        </Campo>
        <Campo rotulo="E-mail (opcional)" erro={erros.email}>
          {(ligacao) => <input {...ligacao} inputMode="email" value={email} onChange={(e) => setEmail(e.target.value)} />}
        </Campo>
      </div>
      <div className="botoes">
        <Botao tipo="principal" enviar disabled={salvando}>{salvando ? 'Salvando…' : 'Salvar'}</Botao>
        <Botao onClick={aoFechar}>Voltar sem salvar</Botao>
      </div>
    </form>
  )
}
