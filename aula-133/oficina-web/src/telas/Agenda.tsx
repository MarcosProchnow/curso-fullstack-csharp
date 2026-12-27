import { useState } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router'
import { ErroDaApi, chamar, mensagemDe } from '../api.ts'
import { Aviso, Botao, Campo, Situacao, Titulo } from '../componentes/Basicos.tsx'
import { Escolha } from '../componentes/Escolha.tsx'
import { diaUtil, diaPorExtenso, hoje, numeroDaOrdem } from '../formatos.ts'
import type { Agendamento, DiaDaAgenda, Veiculo } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'

export function Agenda() {
  const [url, setUrl] = useSearchParams()
  const pedido = url.get('dia') ?? ''
  const dia = /^\d{4}-\d\d-\d\d$/.test(pedido) && Date.parse(pedido) ? pedido : hoje()
  const agenda = useBusca<DiaDaAgenda>(`/agenda?dia=${dia}`)
  const [marcando, setMarcando] = useState<number | null>(null)
  const [recado, setRecado] = useState<string | null>(null)

  function irPara(novo: string) {
    setMarcando(null)
    setRecado(null)
    setUrl(novo === hoje() ? {} : { dia: novo })
  }
  function pronto(texto: string) {
    setMarcando(null)
    setRecado(texto)
    agenda.recarregar()
  }

  return (
    <>
      <Titulo texto="Agenda" />
      <div className="filtros">
        <Botao onClick={() => irPara(diaUtil(dia, -1))}>Dia anterior</Botao>
        <label className="marcar">
          Dia
          <input type="date" value={dia} onChange={(e) => { if (e.target.value) irPara(e.target.value) }} />
        </label>
        <Botao onClick={() => irPara(diaUtil(dia, 1))}>Próximo dia</Botao>
      </div>
      {recado && <Aviso tipo="certo">{recado}</Aviso>}
      <Situacao busca={agenda} vazio={(d) => d.horarios.length === 0 && 'A oficina não atende no fim de semana.'}>
        {(d) => (
          <section className="folha" aria-label="Horários do dia">
            <h2>{diaPorExtenso(d.dia)}</h2>
            <ul className="horarios">
              {d.horarios.map((h) => (
                <li key={h.hora}>
                  <strong className="hora">{h.hora}h</strong>
                  <div className="marcados">
                    {h.agendamentos.map((a) => (
                      <Marcado key={a.id} agendamento={a} aoCancelar={() => pronto('Agendamento cancelado. A vaga voltou a ficar livre.')} />
                    ))}
                    {marcando === h.hora ? (
                      <Marcar dia={d.dia} hora={h.hora} aoMarcar={() => pronto(`Marcado para as ${h.hora}h.`)} aoRecusar={agenda.recarregar} aoFechar={() => setMarcando(null)} />
                    ) : h.livres > 0 ? (
                      <Botao tipo="discreto" aria-label={`Marcar às ${h.hora}h`} onClick={() => { setRecado(null); setMarcando(h.hora) }}>
                        Marcar ({h.livres === 1 ? '1 vaga' : `${h.livres} vagas`})
                      </Botao>
                    ) : (
                      <span className="dica">Sem vaga</span>
                    )}
                  </div>
                </li>
              ))}
            </ul>
          </section>
        )}
      </Situacao>
    </>
  )
}

function Marcar({ dia, hora, aoMarcar, aoRecusar, aoFechar }: {
  dia: string
  hora: number
  aoMarcar: () => void
  aoRecusar: () => void
  aoFechar: () => void
}) {
  const [veiculoId, setVeiculoId] = useState<number | null>(null)
  const [motivo, setMotivo] = useState('')
  const { erros, erro, enviando, enviar } = useEnvio()

  async function marcar() {
    const { problema } = await enviar(() => chamar('/agenda', { metodo: 'POST', corpo: { veiculoId, dia, hora, motivo } }))
    if (!problema) aoMarcar()
    // 409: a vaga foi ocupada por outra pessoa. Busca de novo para mostrar quem está no horário.
    else if (problema.codigo === 409) aoRecusar()
  }

  return (
    <form aria-label={`Marcar às ${hora}h`} noValidate onSubmit={(e) => { e.preventDefault(); void marcar() }}>
      {erro && <Aviso tipo="erro">{erro}</Aviso>}
      <Escolha<Veiculo>
        rotulo="Veículo"
        caminho="/veiculos"
        descrever={(v) => `${v.placa}, ${v.modelo}, de ${v.cliente}`}
        valor={veiculoId}
        aoEscolher={setVeiculoId}
        erro={erros.veiculoId}
      />
      <Campo rotulo="Motivo" erro={erros.motivo} dica="Vira o problema relatado na ordem">
        {(ligacao) => <input {...ligacao} maxLength={200} value={motivo} onChange={(e) => setMotivo(e.target.value)} />}
      </Campo>
      <div className="botoes">
        <Botao tipo="principal" enviar disabled={enviando}>Marcar</Botao>
        <Botao onClick={aoFechar}>Voltar</Botao>
      </div>
    </form>
  )
}

function Marcado({ agendamento: a, aoCancelar }: { agendamento: Agendamento; aoCancelar: () => void }) {
  const navegar = useNavigate()
  const [acao, setAcao] = useState<'chegada' | 'cancelar' | null>(null)
  const [previsao, setPrevisao] = useState('')
  const [motivo, setMotivo] = useState('')
  const { erros, erro, enviando, enviar } = useEnvio()
  const quem = `${a.modelo} ${a.placa}`

  async function registrarChegada() {
    const { resposta } = await enviar(() => chamar<Agendamento>(`/agenda/${a.id}/chegada`, { metodo: 'POST', corpo: { previsaoEntrega: previsao || null } }))
    if (resposta) await navegar(`/ordens/${resposta.ordemId}`)
  }
  async function cancelar() {
    const { problema } = await enviar(() => chamar(`/agenda/${a.id}/cancelamento`, { metodo: 'POST', corpo: { motivo } }))
    if (!problema) aoCancelar()
  }

  return (
    <div className="marcado">
      <p><strong>{a.modelo} <span className="placa">{a.placa}</span></strong>, de {a.cliente}. {a.motivo}</p>
      {erro && <Aviso tipo="erro">{erro}</Aviso>}
      {a.ordemId ? (
        <Link to={`/ordens/${a.ordemId}`}>{numeroDaOrdem(a.ordemId)}</Link>
      ) : acao === null ? (
        <div className="botoes">
          <Botao aria-label={`Chegada de ${quem}`} onClick={() => setAcao('chegada')}>O carro chegou</Botao>
          <Botao tipo="discreto" aria-label={`Cancelar ${quem}`} onClick={() => setAcao('cancelar')}>Cancelar</Botao>
        </div>
      ) : acao === 'chegada' ? (
        <form aria-label={`Chegada de ${quem}`} noValidate onSubmit={(e) => { e.preventDefault(); void registrarChegada() }}>
          <Campo rotulo="Previsão de entrega" erro={erros.previsaoEntrega}>
            {(ligacao) => <input {...ligacao} autoFocus type="date" min={hoje()} value={previsao} onChange={(e) => setPrevisao(e.target.value)} />}
          </Campo>
          <div className="botoes">
            <Botao tipo="principal" enviar disabled={enviando}>Abrir ordem</Botao>
            <Botao onClick={() => setAcao(null)}>Voltar</Botao>
          </div>
        </form>
      ) : (
        <form aria-label={`Cancelar ${quem}`} noValidate onSubmit={(e) => { e.preventDefault(); void cancelar() }}>
          <Campo rotulo="Motivo do cancelamento" erro={erros.motivo}>
            {(ligacao) => <input {...ligacao} autoFocus maxLength={200} value={motivo} onChange={(e) => setMotivo(e.target.value)} />}
          </Campo>
          <div className="botoes">
            <Botao tipo="perigo" enviar disabled={enviando}>Cancelar o horário</Botao>
            <Botao onClick={() => setAcao(null)}>Voltar</Botao>
          </div>
        </form>
      )}
    </div>
  )
}

/** Envia, guarda os erros de cada campo e devolve a resposta ou o problema. */
function useEnvio() {
  const [erros, setErros] = useState<Record<string, string>>({})
  const [erro, setErro] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)

  async function enviar<T>(pedido: () => Promise<T>): Promise<{ resposta?: T; problema?: ErroDaApi }> {
    setEnviando(true)
    setErro(null)
    setErros({})
    try {
      return { resposta: await pedido() }
    } catch (e) {
      const problema = e instanceof ErroDaApi ? e : new ErroDaApi(0, mensagemDe(e))
      setErros(problema.campos)
      // um erro sem campo na tela, como o do horário que passou, aparece no aviso
      setErro(problema.campos.dia ?? problema.campos.hora ?? problema.message)
      return { problema }
    } finally {
      setEnviando(false)
    }
  }
  return { erros, erro, enviando, enviar }
}
