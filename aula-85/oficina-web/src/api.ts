const BASE = import.meta.env.VITE_API ?? ''

export async function chamar<T>(caminho: string): Promise<T> {
  let resposta: Response
  try {
    resposta = await fetch(`${BASE}/api${caminho}`)
  } catch {
    throw new Error('O servidor não respondeu. Confira a conexão e tente de novo.')
  }

  const dados = await resposta.json().catch(() => null)
  if (resposta.ok) return dados as T
  throw new Error(dados?.title ?? 'Algo deu errado. Tente de novo em instantes.')
}
