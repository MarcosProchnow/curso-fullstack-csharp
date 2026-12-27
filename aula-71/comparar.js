const nome = 'Ana Exemplo'
let quilometros = 10000
quilometros += 500

console.log(`${nome} rodou ${quilometros} km`)

const proximaTroca = (km) => km + 10000
if (quilometros > 10000) console.log('Próxima troca:', proximaTroca(quilometros))

console.log('5' == 5, '5' === 5)
console.log('5' + 5, Number('5') + 5)

console.log(0.1 + 0.2)

const cliente = { nome: 'José Modelo', email: null }
console.log(cliente.telefone, cliente.email)
