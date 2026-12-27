import { useState } from 'react'
import { ErroDaApi, chamar, mensagemDe } from '../api.ts'
import { lerInteiro } from '../formatos.ts'
import { Aviso, Botao, Campo } from './Basicos.tsx'
import { SelecaoDeCliente } from './SelecaoDeCliente.tsx'

type Props = { aoSalvar: () => void; aoFechar: () => void }

export function FormularioDeVeiculo({ aoSalvar, aoFechar }: Props) {
  const [clienteId, setClienteId] = useState('')
  const [placa, setPlaca] = useState('')
  const [marca, setMarca] = useState('')
  const [modelo, setModelo] = useState('')
  const [ano, setAno] = useState('')
  const [erro, setErro] = useState<string | null>(null)
  const [erros, setErros] = useState<Record<string, string>>({})
  const [salvando, setSalvando] = useState(false)

  async function salvar() {
    setSalvando(true)
    setErro(null)
    setErros({})
    try {
      await chamar('/veiculos', { metodo: 'POST', corpo: { clienteId: clienteId ? Number(clienteId) : null, placa, marca, modelo, ano: lerInteiro(ano) } })
      aoSalvar()
    } catch (e) {
      if (e instanceof ErroDaApi) setErros(e.campos)
      setErro(mensagemDe(e))
      setSalvando(false)
    }
  }

  return (
    <form className="folha" noValidate onSubmit={(e) => { e.preventDefault(); void salvar() }}>
      <h2>Novo veículo</h2>
      {erro && <Aviso tipo="erro">{erro}</Aviso>}
      <div className="campos">
        <SelecaoDeCliente valor={clienteId} aoEscolher={setClienteId} erro={erros.clienteId} />
        <Campo rotulo="Placa" dica="ABC1234 ou ABC1D23" erro={erros.placa}>
          {(ligacao) => <input {...ligacao} value={placa} onChange={(e) => setPlaca(e.target.value)} />}
        </Campo>
        <Campo rotulo="Marca" erro={erros.marca}>
          {(ligacao) => <input {...ligacao} value={marca} onChange={(e) => setMarca(e.target.value)} />}
        </Campo>
        <Campo rotulo="Modelo" erro={erros.modelo}>
          {(ligacao) => <input {...ligacao} value={modelo} onChange={(e) => setModelo(e.target.value)} />}
        </Campo>
        <Campo rotulo="Ano" erro={erros.ano}>
          {(ligacao) => <input {...ligacao} inputMode="numeric" value={ano} onChange={(e) => setAno(e.target.value)} />}
        </Campo>
      </div>
      <div className="botoes">
        <Botao tipo="principal" enviar disabled={salvando}>{salvando ? 'Salvando…' : 'Salvar'}</Botao>
        <Botao onClick={aoFechar}>Voltar sem salvar</Botao>
      </div>
    </form>
  )
}
