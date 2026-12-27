import { useCallback, useEffect, useState } from 'react'
import { chamar, mensagemDe } from './api.ts'

type Resultado<T> = { caminho: string; dados?: T; erro?: string }

/** Busca dados da API quando o caminho muda. Uma resposta atrasada nunca troca a mais nova. */
export function useBusca<T>(caminho: string) {
  const [resultado, setResultado] = useState<Resultado<T> | null>(null)
  const [vez, setVez] = useState(0)

  useEffect(() => {
    const controle = new AbortController()
    chamar<T>(caminho, { sinal: controle.signal })
      .then((dados) => setResultado({ caminho, dados }))
      .catch((erro) => {
        if (!controle.signal.aborted) setResultado({ caminho, erro: mensagemDe(erro) })
      })
    return () => controle.abort()
  }, [caminho, vez])

  const recarregar = useCallback(() => setVez((v) => v + 1), [])
  const trocar = useCallback((dados: T) => setResultado({ caminho, dados }), [caminho])
  const atual = resultado?.caminho === caminho ? resultado : null
  return { dados: atual?.dados, erro: atual?.erro, carregando: atual === null, recarregar, trocar }
}
