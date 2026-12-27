type Cliente = {
  id: number
  nome: string
  telefone: string
  email: string | null
}

type Pagina<T> = { itens: T[]; total: number }

const resposta: Pagina<Cliente> = {
  itens: [{ id: 1, nome: 'Ana Exemplo', telefone: '11900000001', email: null }],
  total: 1,
}

function apresentar(cliente: Cliente): string {
  return `${cliente.nome}: ${cliente.email ?? 'sem e-mail'}`
}

console.log(apresentar(resposta.itens[0]))
