import { Link, useSearchParams } from 'react-router'
import { Botao, Situacao, Titulo } from '../componentes/Basicos.tsx'
import { dinheiro, hoje } from '../formatos.ts'
import type { Resumo } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'

const MESES = ['janeiro', 'fevereiro', 'março', 'abril', 'maio', 'junho', 'julho', 'agosto', 'setembro', 'outubro', 'novembro', 'dezembro']

export function Painel() {
  const [url, setUrl] = useSearchParams()
  const [anoAtual, mesAtual] = hoje().split('-').map(Number)
  const ano = Number(url.get('ano')) || anoAtual
  const mes = Number(url.get('mes')) || mesAtual
  const resumo = useBusca<Resumo>(`/painel?ano=${ano}&mes=${mes}`)

  function andar(meses: number) {
    const total = ano * 12 + (mes - 1) + meses
    setUrl({ ano: String(Math.floor(total / 12)), mes: String((total % 12) + 1) })
  }

  return (
    <>
      <Titulo texto="Painel do mês" />
      <div className="mes">
        <Botao onClick={() => andar(-1)}>Mês anterior</Botao>
        <strong aria-live="polite">{MESES[mes - 1]} de {ano}</strong>
        <Botao disabled={ano === anoAtual && mes === mesAtual} onClick={() => andar(1)}>Próximo mês</Botao>
      </div>
      <Situacao busca={resumo}>
        {(r) => (
          <>
            <h2>Concluído no mês</h2>
            <dl className="cartoes">
              <div className="destaque"><dt>Faturamento</dt><dd>{dinheiro(r.faturamento)}</dd></div>
              <div><dt>Ordens concluídas</dt><dd>{r.concluidas}</dd></div>
              <div><dt>Valor médio por ordem</dt><dd>{dinheiro(r.valorMedio)}</dd></div>
            </dl>
            <h2>Agora na oficina</h2>
            <dl className="cartoes">
              <div><dt><Link to="/ordens?estado=Aberta">Aguardam aprovação</Link></dt><dd>{r.aguardandoAprovacao}</dd></div>
              <div><dt><Link to="/ordens?atrasadas=true">Atrasadas</Link></dt><dd>{r.atrasadas}</dd></div>
              <div><dt><Link to="/pecas?repor=true">Peças a repor</Link></dt><dd>{r.pecasARepor}</dd></div>
            </dl>
            <h2>Serviços do mês</h2>
            {r.servicos.length === 0 ? (
              <p className="vazio">Nenhum serviço concluído neste mês.</p>
            ) : (
              <>
                <table>
                  <thead>
                    <tr><th scope="col">Serviço</th><th scope="col" className="numero">Quantidade</th><th scope="col" className="numero">Valor</th></tr>
                  </thead>
                  <tbody>
                    {r.servicos.map((s) => (
                      <tr key={s.servico}>
                        <td data-rotulo="Serviço">{s.servico}</td>
                        <td data-rotulo="Quantidade" className="numero">{s.quantidade}</td>
                        <td data-rotulo="Valor" className="numero">{dinheiro(s.valor)}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
                <p className="dica">Valores sem o desconto e sem as peças. Por isso, a soma pode ser diferente do faturamento.</p>
              </>
            )}
          </>
        )}
      </Situacao>
    </>
  )
}
