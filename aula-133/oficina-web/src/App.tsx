import { useEffect, useState } from 'react'
import { NavLink, Navigate, Route, Routes } from 'react-router'
import { ErroDaApi, SESSAO_ENCERRADA, chamar, mensagemDe } from './api.ts'
import { Aviso, Botao } from './componentes/Basicos.tsx'
import { ContextoDaSessao } from './sessao.ts'
import { Agenda } from './telas/Agenda.tsx'
import { Clientes, Pecas, Servicos, Veiculos } from './telas/Cadastros.tsx'
import { DetalheDaOrdem } from './telas/DetalheDaOrdem.tsx'
import { Entrar } from './telas/Entrar.tsx'
import { HistoricoDaPeca } from './telas/HistoricoDaPeca.tsx'
import { NovaOrdem } from './telas/NovaOrdem.tsx'
import { Ordens } from './telas/Ordens.tsx'
import { Painel } from './telas/Painel.tsx'
import { Usuarios } from './telas/Usuarios.tsx'
import type { Sessao } from './tipos.ts'

export default function App() {
  // undefined: ainda não sei; null: ninguém entrou
  const [sessao, setSessao] = useState<Sessao | null | undefined>(undefined)
  const [erro, setErro] = useState<string | null>(null)
  const [aviso, setAviso] = useState<string | null>(null)

  useEffect(() => {
    chamar<Sessao>('/sessao')
      .then(setSessao)
      .catch((e) => (e instanceof ErroDaApi && e.codigo === 401 ? setSessao(null) : setErro(mensagemDe(e))))
    const encerrar = () => {
      setSessao(null)
      setAviso('Sua sessão terminou. Entre de novo para continuar.')
    }
    window.addEventListener(SESSAO_ENCERRADA, encerrar)
    return () => window.removeEventListener(SESSAO_ENCERRADA, encerrar)
  }, [])

  if (erro)
    return (
      <main className="entrada">
        <Aviso tipo="erro">{erro}</Aviso>
        <Botao onClick={() => window.location.reload()}>Tentar de novo</Botao>
      </main>
    )
  if (sessao === undefined) return <p className="carregando" role="status">Carregando…</p>
  if (sessao === null)
    return (
      <Entrar
        aviso={aviso}
        aoEntrar={(nova) => {
          setAviso(null)
          setSessao(nova)
        }}
      />
    )

  const ehGerente = sessao.perfil === 'Gerente'
  async function sair() {
    await chamar('/sessao', { metodo: 'DELETE' })
    setSessao(null)
  }

  return (
    <ContextoDaSessao value={{ sessao, ehGerente, sair }}>
      <a className="pular" href="#conteudo">Pular para o conteúdo</a>
      <header className="topo">
        <p className="marca">Oficina Modelo</p>
        <nav aria-label="Principal">
          <NavLink to="/ordens">Ordens</NavLink>
          <NavLink to="/agenda">Agenda</NavLink>
          <NavLink to="/clientes">Clientes</NavLink>
          <NavLink to="/veiculos">Veículos</NavLink>
          <NavLink to="/servicos">Serviços</NavLink>
          <NavLink to="/pecas">Peças</NavLink>
          {ehGerente && <NavLink to="/usuarios">Usuários</NavLink>}
          {ehGerente && <NavLink to="/painel">Painel</NavLink>}
        </nav>
        <p className="usuario">
          <span>{sessao.nome}</span>
          <Botao tipo="discreto" onClick={sair}>Sair</Botao>
        </p>
      </header>
      <main id="conteudo" tabIndex={-1}>
        <Routes>
          <Route path="/" element={<Navigate to="/ordens" replace />} />
          <Route path="/ordens" element={<Ordens />} />
          <Route path="/ordens/nova" element={<NovaOrdem />} />
          <Route path="/ordens/:id" element={<DetalheDaOrdem />} />
          <Route path="/agenda" element={<Agenda />} />
          <Route path="/clientes" element={<Clientes />} />
          <Route path="/veiculos" element={<Veiculos />} />
          <Route path="/servicos" element={<Servicos />} />
          <Route path="/pecas" element={<Pecas />} />
          {ehGerente && <Route path="/pecas/:id/historico" element={<HistoricoDaPeca />} />}
          {ehGerente && <Route path="/usuarios" element={<Usuarios />} />}
          {ehGerente && <Route path="/painel" element={<Painel />} />}
          <Route path="*" element={<Aviso tipo="erro">Esta página não existe ou o seu perfil não tem acesso a ela.</Aviso>} />
        </Routes>
      </main>
    </ContextoDaSessao>
  )
}
