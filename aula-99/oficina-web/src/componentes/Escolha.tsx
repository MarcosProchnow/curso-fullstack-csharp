import { useEffect, useState } from 'react'
import { parametros } from '../api.ts'
import type { Pagina } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'
import { Campo } from './Basicos.tsx'

type Props<T> = {
  rotulo: string
  caminho: string
  descrever: (item: T) => string
  valor: number | null
  aoEscolher: (id: number | null) => void
  erro?: string
  /** Mostrado enquanto o item já escolhido não aparece na lista, como ao editar. */
  escolhido?: { id: number; texto: string }
}

/** Digite para filtrar na API e escolha na lista. Serve para cadastros grandes, só com o teclado. */
export function Escolha<T extends { id: number }>({ rotulo, caminho, descrever, valor, aoEscolher, erro, escolhido }: Props<T>) {
  const [texto, setTexto] = useState('')
  const [busca, setBusca] = useState('')
  const [guardado, setGuardado] = useState(escolhido)

  useEffect(() => {
    const espera = setTimeout(() => setBusca(texto.trim()), 300)
    return () => clearTimeout(espera)
  }, [texto])

  const { dados, erro: falha, carregando } = useBusca<Pagina<T>>(caminho + parametros({ busca }))
  const itens = (dados?.itens ?? []).map((i) => ({ id: i.id, texto: descrever(i) }))
  const foraDaLista = valor !== null && guardado?.id === valor && !itens.some((i) => i.id === valor)
  const resto = (dados?.total ?? 0) - itens.length

  return (
    <div className="escolha">
      <Campo rotulo={`Filtrar ${rotulo.toLowerCase()}`}>
        {(ligacao) => <input {...ligacao} type="search" value={texto} onChange={(e) => setTexto(e.target.value)} placeholder="Digite parte do nome" />}
      </Campo>
      <Campo rotulo={rotulo} erro={erro ?? falha} dica={resto > 0 ? `Há mais ${resto}. Filtre para encontrar.` : undefined}>
        {(ligacao) => (
          <select
            {...ligacao}
            value={valor ?? ''}
            onChange={(e) => {
              const id = e.target.value ? Number(e.target.value) : null
              setGuardado(itens.find((i) => i.id === id) ?? guardado)
              aoEscolher(id)
            }}
          >
            <option value="">{carregando ? 'Carregando…' : itens.length === 0 ? 'Nada encontrado' : 'Escolha'}</option>
            {foraDaLista && <option value={guardado!.id}>{guardado!.texto}</option>}
            {itens.map((i) => <option key={i.id} value={i.id}>{i.texto}</option>)}
          </select>
        )}
      </Campo>
    </div>
  )
}
