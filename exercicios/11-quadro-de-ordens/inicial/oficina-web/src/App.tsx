import { FormularioDeCliente } from './componentes/FormularioDeCliente.tsx'
import { ListaDeOrdens } from './componentes/ListaDeOrdens.tsx'
import { Topo } from './componentes/Topo.tsx'

export default function App() {
  return (
    <>
      <Topo />
      <main>
        <ListaDeOrdens />
        <FormularioDeCliente />
      </main>
    </>
  )
}
