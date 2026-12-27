const BASE = import.meta.env.VITE_API ?? ''

type Opcoes = { metodo?: 'GET' | 'POST' | 'PUT' | 'DELETE'; corpo?: unknown }

export async function chamar<T>(caminho: string, { metodo = 'GET', corpo }: Opcoes = {}): Promise<T> {
  let resposta: Response
  try {
    resposta = await fetch(`${BASE}/api${caminho}`, {
      method: metodo,
      headers: corpo === undefined ? undefined : { 'Content-Type': 'application/json' },
      body: corpo === undefined ? undefined : JSON.stringify(corpo),
    })
  } catch {
    throw new Error('O servidor não respondeu. Confira a conexão e tente de novo.')
  }

  const dados = await resposta.json().catch(() => null)
  if (resposta.ok) return dados as T
  throw new Error(dados?.title ?? 'Algo deu errado. Tente de novo em instantes.')
}
