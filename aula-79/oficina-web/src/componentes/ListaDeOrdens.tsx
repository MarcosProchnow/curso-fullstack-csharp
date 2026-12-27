import { CartaoDaOrdem } from './CartaoDaOrdem.tsx'

export function ListaDeOrdens() {
  return (
    <section className="folha">
      <h2>Ordens de serviço</h2>
      <CartaoDaOrdem numero={1} cliente="Ana Exemplo" veiculo="Uno" estado="Aprovada" problema="Troca de óleo" />
      <CartaoDaOrdem numero={2} cliente="José Modelo" veiculo="Gol" estado="Aberta" problema="Barulho ao frear" />
      <CartaoDaOrdem numero={3} cliente="Clara Teste" veiculo="Onix" estado="Aberta" problema="Carro puxando para a direita" />
    </section>
  )
}
