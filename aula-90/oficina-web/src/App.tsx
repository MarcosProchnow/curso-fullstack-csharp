import { NavLink, Navigate, Route, Routes } from 'react-router'
import { Aviso } from './componentes/Basicos.tsx'
import { Clientes } from './telas/Clientes.tsx'
import { Ordens } from './telas/Ordens.tsx'
import { Servicos } from './telas/Servicos.tsx'
import { Veiculos } from './telas/Veiculos.tsx'

export default function App() {
  return (
    <>
      <header className="topo">
        <p className="marca">Oficina Modelo</p>
        <nav aria-label="Principal">
          <NavLink to="/ordens">Ordens</NavLink>
          <NavLink to="/clientes">Clientes</NavLink>
          <NavLink to="/veiculos">Veículos</NavLink>
          <NavLink to="/servicos">Serviços</NavLink>
        </nav>
      </header>
      <main>
        <Routes>
          <Route path="/" element={<Navigate to="/ordens" replace />} />
          <Route path="/ordens" element={<Ordens />} />
          <Route path="/clientes" element={<Clientes />} />
          <Route path="/veiculos" element={<Veiculos />} />
          <Route path="/servicos" element={<Servicos />} />
          <Route path="*" element={<Aviso tipo="erro">Esta página não existe.</Aviso>} />
        </Routes>
      </main>
    </>
  )
}
