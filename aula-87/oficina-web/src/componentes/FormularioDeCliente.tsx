import { useState } from 'react'
import type { FormEvent } from 'react'
import { chamar } from '../api.ts'

type Props = { aoSalvar: () => void; aoFechar: () => void }

export function FormularioDeCliente({ aoSalvar, aoFechar }: Props) {
  const [nome, setNome] = useState('')
  const [telefone, setTelefone] = useState('')
  const [email, setEmail] = useState('')
  const [erro, setErro] = useState<string | null>(null)
  const [salvando, setSalvando] = useState(false)

  async function salvar(evento: FormEvent) {
    evento.preventDefault()
    setSalvando(true)
    setErro(null)
    try {
      await chamar('/clientes', { metodo: 'POST', corpo: { nome, telefone, email } })
      aoSalvar()
    } catch (e) {
      setErro(e instanceof Error ? e.message : 'Algo deu errado.')
      setSalvando(false)
    }
  }

  return (
    <form className="folha" noValidate onSubmit={salvar}>
      <h2>Novo cliente</h2>
      {erro && <p className="aviso erro" role="alert">{erro}</p>}
      <div className="campo">
        <label htmlFor="nome">Nome</label>
        <input id="nome" autoFocus value={nome} onChange={(e) => setNome(e.target.value)} />
      </div>
      <div className="campo">
        <label htmlFor="telefone">Telefone</label>
        <input id="telefone" inputMode="tel" value={telefone} onChange={(e) => setTelefone(e.target.value)} />
      </div>
      <div className="campo">
        <label htmlFor="email">E-mail (opcional)</label>
        <input id="email" inputMode="email" value={email} onChange={(e) => setEmail(e.target.value)} />
      </div>
      <div className="botoes">
        <button type="submit" className="botao principal" disabled={salvando}>{salvando ? 'Salvando…' : 'Salvar'}</button>
        <button type="button" className="botao comum" onClick={aoFechar}>Voltar sem salvar</button>
      </div>
    </form>
  )
}
