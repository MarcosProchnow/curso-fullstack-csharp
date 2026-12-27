import { useEffect, useId, useRef } from 'react'
import type { ComponentProps, ReactNode } from 'react'
import { nomeDoEstado } from '../formatos.ts'
import type { Estado } from '../tipos.ts'

type PropsDoBotao = Omit<ComponentProps<'button'>, 'type'> & { tipo?: 'principal' | 'comum' | 'discreto' | 'perigo'; enviar?: boolean }

export function Botao({ tipo = 'comum', enviar = false, className = '', ...resto }: PropsDoBotao) {
  return <button type={enviar ? 'submit' : 'button'} className={`botao ${tipo} ${className}`} {...resto} />
}

/** Título da página. Recebe o foco na troca de tela, para o leitor de tela anunciar. */
export function Titulo({ children, texto }: { children?: ReactNode; texto: string }) {
  const ref = useRef<HTMLHeadingElement>(null)
  useEffect(() => {
    document.title = `${texto} | Oficina Modelo`
    ref.current?.focus()
  }, [texto])
  return (
    <div className="titulo">
      <h1 ref={ref} tabIndex={-1}>{texto}</h1>
      {children}
    </div>
  )
}

export function Aviso({ tipo, children }: { tipo: 'erro' | 'alerta' | 'certo'; children: ReactNode }) {
  return <div className={`aviso ${tipo}`} role={tipo === 'erro' ? 'alert' : 'status'}>{children}</div>
}

type PropsDoCampo = {
  rotulo: string
  erro?: string
  dica?: string
  children: (ligacao: { id: string; 'aria-invalid'?: true; 'aria-describedby'?: string }) => ReactNode
}

/** Liga rótulo, dica e erro ao campo, para mouse, teclado e leitor de tela. */
export function Campo({ rotulo, erro, dica, children }: PropsDoCampo) {
  const id = useId()
  const descricao = erro ? `${id}-erro` : dica ? `${id}-dica` : undefined
  return (
    <div className="campo">
      <label htmlFor={id}>{rotulo}</label>
      {children({ id, 'aria-invalid': erro ? true : undefined, 'aria-describedby': descricao })}
      {erro ? <p className="erro-do-campo" id={`${id}-erro`}>{erro}</p> : dica && <p className="dica" id={`${id}-dica`}>{dica}</p>}
    </div>
  )
}

/** Mostra carregando, erro ou vazio. Só chama os filhos quando há dados. */
export function Situacao<T>({ busca, vazio, children }: {
  busca: { dados?: T; erro?: string; carregando: boolean; recarregar: () => void }
  vazio?: (dados: T) => string | false
  children: (dados: T) => ReactNode
}) {
  if (busca.carregando) return <p className="carregando" role="status">Carregando…</p>
  if (busca.erro || busca.dados === undefined)
    return (
      <Aviso tipo="erro">
        <p>{busca.erro}</p>
        <Botao onClick={busca.recarregar}>Tentar de novo</Botao>
      </Aviso>
    )
  const texto = vazio?.(busca.dados)
  return texto ? <p className="vazio">{texto}</p> : <>{children(busca.dados)}</>
}

export function Paginacao({ numero, tamanho, total, aoMudar }: { numero: number; tamanho: number; total: number; aoMudar: (pagina: number) => void }) {
  const paginas = Math.max(1, Math.ceil(total / tamanho))
  if (paginas === 1) return null
  return (
    <nav className="paginacao" aria-label="Páginas">
      <Botao disabled={numero <= 1} onClick={() => aoMudar(numero - 1)}>Anterior</Botao>
      <span>Página {numero} de {paginas}</span>
      <Botao disabled={numero >= paginas} onClick={() => aoMudar(numero + 1)}>Próxima</Botao>
    </nav>
  )
}

export function Etiqueta({ estado, atrasada }: { estado: Estado; atrasada?: boolean }) {
  return (
    <span className="etiquetas">
      <span className={`etiqueta ${estado.toLowerCase()}`}>{nomeDoEstado[estado]}</span>
      {atrasada && <span className="etiqueta atrasada">Atrasada</span>}
    </span>
  )
}
