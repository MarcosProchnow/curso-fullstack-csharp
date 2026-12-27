const ordens = [
  { id: 1, cliente: 'Ana Exemplo', estado: 'Concluida', total: 342.1 },
  { id: 2, cliente: 'José Modelo', estado: 'Aberta', total: 610 },
  { id: 3, cliente: 'Clara Teste', estado: 'Aberta', total: 150 },
]

const abertas = ordens.filter((o) => o.estado === 'Aberta')
console.log(abertas.map((o) => o.cliente))

console.log(ordens.find((o) => o.id === 2)?.cliente)
console.log(ordens.some((o) => o.total > 500))

const concluida = { ...ordens[1], estado: 'Concluida' }
console.log(concluida.estado, ordens[1].estado)
