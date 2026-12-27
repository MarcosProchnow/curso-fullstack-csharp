export function FormularioDeCliente() {
  return (
    <form className="folha">
      <h2>Novo cliente</h2>
      <div className="campo">
        <label htmlFor="nome">Nome</label>
        <input id="nome" />
      </div>
      <div className="campo">
        <label htmlFor="telefone">Telefone com DDD</label>
        <input id="telefone" />
      </div>
      <div className="botoes">
        <button type="submit" className="botao principal">Salvar</button>
      </div>
    </form>
  )
}
