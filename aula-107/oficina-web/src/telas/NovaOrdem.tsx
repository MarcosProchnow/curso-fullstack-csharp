import { useState } from 'react'
import { Link, useNavigate } from 'react-router'
import { ErroDaApi, chamar, mensagemDe } from '../api.ts'
import { Aviso, Botao, Campo, Titulo } from '../componentes/Basicos.tsx'
import { Escolha } from '../componentes/Escolha.tsx'
import { hoje } from '../formatos.ts'
import type { Ordem, Veiculo } from '../tipos.ts'

export function NovaOrdem() {
  const navegar = useNavigate()
  const [veiculoId, setVeiculoId] = useState<number | null>(null)
  const [problema, setProblema] = useState('')
  const [previsao, setPrevisao] = useState('')
  const [erros, setErros] = useState<Record<string, string>>({})
  const [erro, setErro] = useState<string | null>(null)
  const [salvando, setSalvando] = useState(false)

  async function abrir() {
    setSalvando(true)
    setErro(null)
    setErros({})
    try {
      const ordem = await chamar<Ordem>('/ordens', { metodo: 'POST', corpo: { veiculoId, problema, previsaoEntrega: previsao || null } })
      await navegar(`/ordens/${ordem.id}`)
    } catch (e) {
      if (e instanceof ErroDaApi) setErros(e.campos)
      setErro(mensagemDe(e))
      setSalvando(false)
    }
  }

  return (
    <>
      <Titulo texto="Nova ordem" />
      <form className="folha" noValidate onSubmit={(e) => { e.preventDefault(); void abrir() }}>
        {erro && <Aviso tipo="erro">{erro}</Aviso>}
        <Escolha<Veiculo>
          rotulo="Veículo"
          caminho="/veiculos"
          descrever={(v) => `${v.placa}, ${v.modelo}, de ${v.cliente}`}
          valor={veiculoId}
          aoEscolher={setVeiculoId}
          erro={erros.veiculoId}
        />
        <p className="dica">O veículo não está na lista? <Link to="/veiculos">Cadastre primeiro em Veículos</Link>.</p>
        <Campo rotulo="Problema relatado" erro={erros.problema}>
          {(ligacao) => <textarea {...ligacao} rows={3} maxLength={500} value={problema} onChange={(e) => setProblema(e.target.value)} />}
        </Campo>
        <Campo rotulo="Previsão de entrega" erro={erros.previsaoEntrega}>
          {(ligacao) => <input {...ligacao} type="date" min={hoje()} value={previsao} onChange={(e) => setPrevisao(e.target.value)} />}
        </Campo>
        <div className="botoes">
          <Botao tipo="principal" enviar disabled={salvando}>{salvando ? 'Abrindo…' : 'Abrir ordem'}</Botao>
          <Link className="botao comum" to="/ordens">Voltar sem abrir</Link>
        </div>
      </form>
    </>
  )
}
