// O contrato da API. Se um campo mudar no C#, muda aqui também.

export type Pagina<T> = { itens: T[]; total: number; numero: number; tamanho: number }

export type Cliente = { id: number; nome: string; telefone: string; email: string | null }
