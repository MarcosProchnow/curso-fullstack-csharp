import { NavLink, Navigate, Route, Routes } from 'react-router'
import { Clientes } from './telas/Clientes.tsx'

export default function App() {
  return (
    <>
      <header className="topo">
        <p className="marca">Oficina Modelo</p>
        <nav aria-label="Principal">
          <NavLink to="/ordens">Ordens</NavLink>
          <NavLink to="/clientes">Clientes</NavLink>
          <NavLink to="/veiculos">Veículos</NavLink>
        </nav>
      </header>
      <main>
        <Routes>
          <Route path="/" element={<Navigate to="/ordens" replace />} />
          <Route path="/ordens" element={<h1>Ordens de serviço</h1>} />
          <Route path="/clientes" element={<Clientes />} />
          <Route path="/veiculos" element={<h1>Veículos</h1>} />
          <Route path="*" element={<p>Esta página não existe.</p>} />
        </Routes>
      </main>
    </>
  )
}
