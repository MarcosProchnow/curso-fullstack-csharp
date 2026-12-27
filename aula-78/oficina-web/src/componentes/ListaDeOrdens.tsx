import { CartaoDaOrdem } from './CartaoDaOrdem.tsx'

export function ListaDeOrdens() {
  return (
    <section className="folha">
      <h2>Ordens de serviço</h2>
      <CartaoDaOrdem numero={1} cliente="Ana Exemplo" veiculo="Uno" estado="Aprovada" />
      <CartaoDaOrdem numero={2} cliente="José Modelo" veiculo="Gol" estado="Aberta" />
      <CartaoDaOrdem numero={3} cliente="Clara Teste" veiculo="Onix" estado="Aberta" />
    </section>
  )
}
