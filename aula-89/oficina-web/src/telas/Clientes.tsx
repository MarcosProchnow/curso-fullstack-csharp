import { useEffect, useState } from 'react'
import { chamar, mensagemDe } from '../api.ts'
import { Aviso, Botao, Titulo } from '../componentes/Basicos.tsx'
import { FormularioDeCliente } from '../componentes/FormularioDeCliente.tsx'
import { telefone } from '../formatos.ts'
import type { Cliente, Pagina } from '../tipos.ts'

export function Clientes() {
  const [clientes, setClientes] = useState<Cliente[] | null>(null)
  const [erro, setErro] = useState<string | null>(null)
  const [vez, setVez] = useState(0)
  const [cadastrando, setCadastrando] = useState(false)
  const [recado, setRecado] = useState<string | null>(null)

  useEffect(() => {
    chamar<Pagina<Cliente>>('/clientes')
      .then((pagina) => {
        setClientes(pagina.itens)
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
      <Titulo texto="Clientes">
        {!cadastrando && <Botao tipo="principal" onClick={() => { setRecado(null); setCadastrando(true) }}>Novo cliente</Botao>}
      </Titulo>
      {recado && <Aviso tipo="certo">{recado}</Aviso>}
      {cadastrando && <FormularioDeCliente aoSalvar={aoSalvar} aoFechar={() => setCadastrando(false)} />}
      {erro ? (
        <Aviso tipo="erro">
          <p>{erro}</p>
          <Botao onClick={() => setVez(vez + 1)}>Tentar de novo</Botao>
        </Aviso>
      ) : clientes === null ? (
        <p className="carregando" role="status">Carregando…</p>
      ) : clientes.length === 0 ? (
        <p className="vazio">Nenhum registro por aqui ainda.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th scope="col">Nome</th>
              <th scope="col">Telefone</th>
              <th scope="col">E-mail</th>
            </tr>
          </thead>
          <tbody>
            {clientes.map((c) => (
              <tr key={c.id}>
                <td data-rotulo="Nome">{c.nome}</td>
                <td data-rotulo="Telefone">{telefone(c.telefone)}</td>
                <td data-rotulo="E-mail">{c.email ?? 'Não informado'}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  )
}
