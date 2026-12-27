import { useState } from 'react'
import type { FormEvent } from 'react'

export function FormularioDeCliente() {
  const [nome, setNome] = useState('')
  const [telefone, setTelefone] = useState('')
  const [recado, setRecado] = useState('')

  function salvar(evento: FormEvent) {
    evento.preventDefault() // sem isto, o navegador recarrega a página
    setRecado(`Anotado: ${nome}, ${telefone}`)
    setNome('')
    setTelefone('')
  }

  return (
    <form className="folha" onSubmit={salvar}>
      <h2>Novo cliente</h2>
      {recado && <p className="aviso certo" role="status">{recado}</p>}
      <div className="campo">
        <label htmlFor="nome">Nome</label>
        <input id="nome" value={nome} onChange={(e) => setNome(e.target.value)} />
      </div>
      <div className="campo">
        <label htmlFor="telefone">Telefone com DDD</label>
        <input id="telefone" value={telefone} onChange={(e) => setTelefone(e.target.value)} />
      </div>
      <div className="botoes">
        <button type="submit" className="botao principal" disabled={nome.trim().length < 2}>Salvar</button>
      </div>
    </form>
  )
}
