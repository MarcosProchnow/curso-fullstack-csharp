const situacao = document.querySelector('#situacao')
const linhas = document.querySelector('#linhas')

async function carregar() {
  try {
    const resposta = await fetch('clientes.json')
    if (!resposta.ok) throw new Error(`O servidor respondeu ${resposta.status}`)
    const clientes = await resposta.json()
    for (const cliente of clientes) {
      const linha = linhas.insertRow()
      linha.insertCell().textContent = cliente.nome
      linha.insertCell().textContent = cliente.telefone
    }
    situacao.textContent = `${clientes.length} clientes`
  } catch (erro) {
    console.error(erro)
    situacao.textContent = 'Não foi possível carregar os clientes. Recarregue a página.'
  }
}

carregar()
