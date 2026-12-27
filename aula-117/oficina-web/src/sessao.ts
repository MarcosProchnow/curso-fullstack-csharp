import { createContext, useContext } from 'react'
import type { Sessao } from './tipos.ts'

type Contexto = { sessao: Sessao; ehGerente: boolean; sair: () => Promise<void> }

export const ContextoDaSessao = createContext<Contexto | null>(null)

export function useSessao(): Contexto {
  const contexto = useContext(ContextoDaSessao)
  if (!contexto) throw new Error('useSessao só funciona depois do login.')
  return contexto
}
