import { Topo } from './componentes/Topo.tsx'
import { Clientes } from './telas/Clientes.tsx'

export default function App() {
  return (
    <>
      <Topo />
      <main>
        <Clientes />
      </main>
    </>
  )
}
