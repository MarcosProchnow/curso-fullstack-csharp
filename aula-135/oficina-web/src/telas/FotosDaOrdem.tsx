import { useRef, useState } from 'react'
import { ErroDaApi, chamar, enderecoDe, mensagemDe } from '../api.ts'
import { Aviso, Botao, Situacao } from '../componentes/Basicos.tsx'
import { dataHora } from '../formatos.ts'
import { reduzirFoto } from '../reduzirFoto.ts'
import { useSessao } from '../sessao.ts'
import type { Foto, Ordem } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'

const LIMITE = 8

export function FotosDaOrdem({ ordem }: { ordem: Ordem }) {
  const { ehGerente } = useSessao()
  const caminho = `/ordens/${ordem.id}/fotos`
  const fotos = useBusca<Foto[]>(caminho)
  const campo = useRef<HTMLInputElement>(null)
  const [excluindo, setExcluindo] = useState<number | null>(null)
  const [erro, setErro] = useState<string | null>(null)
  const [enviando, setEnviando] = useState(false)
  const podeMudar = ordem.estado === 'Aberta' || ordem.estado === 'Aprovada'

  /** A API sempre responde com a lista de fotos já atualizada. */
  async function mudar(pedido: () => Promise<Foto[]>) {
    setEnviando(true)
    setErro(null)
    try {
      fotos.trocar(await pedido())
    } catch (e) {
      setErro(e instanceof ErroDaApi ? (e.campos.foto ?? e.message) : mensagemDe(e))
    } finally {
      setEnviando(false)
      setExcluindo(null)
    }
  }

  async function enviar(arquivo: File | undefined) {
    if (!arquivo) return
    await mudar(async () => chamar<Foto[]>(caminho, { metodo: 'POST', corpo: await reduzirFoto(arquivo) }))
    if (campo.current) campo.current.value = '' // permite escolher o mesmo arquivo de novo
  }

  return (
    <section className="folha" aria-label="Fotos do veículo">
      <h2>Fotos do veículo</h2>
      {erro && <Aviso tipo="erro">{erro}</Aviso>}
      <Situacao busca={fotos}>
        {(lista) => (
          <>
            {lista.length === 0 && <p className="vazio">Nenhuma foto ainda.</p>}
            <ul className="fotos">
              {lista.map((f, i) => (
                <li key={f.id}>
                  <a href={enderecoDe(`${caminho}/${f.id}`)} target="_blank" rel="noreferrer">
                    <img src={enderecoDe(`${caminho}/${f.id}`)} alt={`Foto ${i + 1} do veículo`} loading="lazy" />
                  </a>
                  <small>{f.enviadaPor}, em {dataHora(f.enviadaEm)}</small>
                  {ehGerente && podeMudar && (excluindo === f.id ? (
                    <div className="acoes">
                      <span>Excluir mesmo?</span>
                      <Botao tipo="perigo" disabled={enviando} onClick={() => mudar(() => chamar<Foto[]>(`${caminho}/${f.id}`, { metodo: 'DELETE' }))}>Sim, excluir</Botao>
                      <Botao autoFocus onClick={() => setExcluindo(null)}>Não</Botao>
                    </div>
                  ) : (
                    <Botao tipo="discreto" aria-label={`Excluir foto ${i + 1}`} onClick={() => setExcluindo(f.id)}>Excluir</Botao>
                  ))}
                </li>
              ))}
            </ul>
            {podeMudar && lista.length < LIMITE && (
              <label className="campo">
                {enviando ? 'Enviando…' : 'Enviar foto'}
                <input ref={campo} type="file" accept="image/jpeg,image/png" disabled={enviando} onChange={(e) => enviar(e.target.files?.[0])} />
                <span className="dica">JPEG ou PNG, até {LIMITE} por ordem. Evite mostrar pessoas.</span>
              </label>
            )}
            {podeMudar && lista.length >= LIMITE && <p className="dica">A ordem já tem {LIMITE} fotos, que é o limite.</p>}
          </>
        )}
      </Situacao>
    </section>
  )
}
