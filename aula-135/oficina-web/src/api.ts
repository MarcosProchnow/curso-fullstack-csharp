const BASE = import.meta.env.VITE_API ?? ''

/** Avisa o sistema que a sessão acabou, para voltar à tela de entrada. */
export const SESSAO_ENCERRADA = 'oficina:sessao-encerrada'

export class ErroDaApi extends Error {
  codigo: number
  campos: Record<string, string>

  constructor(codigo: number, mensagem: string, campos: Record<string, string> = {}) {
    super(mensagem)
    this.codigo = codigo
    this.campos = campos
  }
}

/** Para usar em src e href. O navegador envia o cookie da sessão junto. */
export const enderecoDe = (caminho: string) => `${BASE}/api${caminho}`

type Opcoes = { metodo?: 'GET' | 'POST' | 'PUT' | 'DELETE'; corpo?: unknown; sinal?: AbortSignal }

export async function chamar<T>(caminho: string, { metodo = 'GET', corpo, sinal }: Opcoes = {}): Promise<T> {
  const ehArquivo = corpo instanceof Blob
  let resposta: Response
  try {
    resposta = await fetch(enderecoDe(caminho), {
      method: metodo,
      credentials: 'include', // envia o cookie da sessão
      headers: corpo === undefined ? undefined : { 'Content-Type': ehArquivo ? corpo.type : 'application/json' },
      body: corpo === undefined ? undefined : ehArquivo ? corpo : JSON.stringify(corpo),
      signal: sinal,
    })
  } catch (erro) {
    if (sinal?.aborted) throw erro
    throw new ErroDaApi(0, 'O servidor não respondeu. Confira a conexão e tente de novo.')
  }

  const dados = await resposta.json().catch(() => null)
  if (resposta.ok) return dados as T

  if (resposta.status === 401 && caminho !== '/sessao') window.dispatchEvent(new Event(SESSAO_ENCERRADA))
  const campos: Record<string, string> = {}
  for (const [campo, mensagens] of Object.entries((dados?.errors ?? {}) as Record<string, string[]>)) campos[campo] = mensagens[0]
  throw new ErroDaApi(resposta.status, dados?.title ?? 'Algo deu errado. Tente de novo em instantes.', campos)
}

export function mensagemDe(erro: unknown): string {
  return erro instanceof Error ? erro.message : 'Algo deu errado. Tente de novo em instantes.'
}

/** Monta "?busca=ana&pagina=2", sem os valores vazios. */
export function parametros(valores: Record<string, string | number | boolean | null | undefined>): string {
  const p = new URLSearchParams()
  for (const [nome, valor] of Object.entries(valores)) if (valor) p.set(nome, String(valor))
  const texto = p.toString()
  return texto ? `?${texto}` : ''
}
