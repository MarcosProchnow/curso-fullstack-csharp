import { useEffect, useState } from 'react'
import { ErroDaApi, chamar, mensagemDe } from '../api.ts'
import { Aviso, Botao, Campo } from '../componentes/Basicos.tsx'
import type { Sessao } from '../tipos.ts'

export function Entrar({ aviso, aoEntrar }: { aviso: string | null; aoEntrar: (sessao: Sessao) => void }) {
  const [login, setLogin] = useState('')
  const [senha, setSenha] = useState('')
  const [erro, setErro] = useState<string | null>(null)
  const [campos, setCampos] = useState<Record<string, string>>({})
  const [enviando, setEnviando] = useState(false)

  useEffect(() => { document.title = 'Entrar | Oficina Modelo' }, [])

  async function entrar() {
    setEnviando(true)
    setErro(null)
    setCampos({})
    try {
      aoEntrar(await chamar<Sessao>('/sessao', { metodo: 'POST', corpo: { login, senha } }))
    } catch (e) {
      if (e instanceof ErroDaApi) setCampos(e.campos)
      setErro(mensagemDe(e))
      setSenha('')
      setEnviando(false)
    }
  }

  return (
    <main className="entrada">
      <form className="folha" noValidate onSubmit={(e) => { e.preventDefault(); void entrar() }}>
        <p className="marca">Oficina Modelo</p>
        <h1>Entrar</h1>
        {erro ? <Aviso tipo="erro">{erro}</Aviso> : aviso && <Aviso tipo="alerta">{aviso}</Aviso>}
        <Campo rotulo="Usuário" erro={campos.login}>
          {(ligacao) => <input {...ligacao} autoFocus autoComplete="username" autoCapitalize="none" value={login} onChange={(e) => setLogin(e.target.value)} />}
        </Campo>
        <Campo rotulo="Senha" erro={campos.senha}>
          {(ligacao) => <input {...ligacao} type="password" autoComplete="current-password" value={senha} onChange={(e) => setSenha(e.target.value)} />}
        </Campo>
        <Botao tipo="principal" enviar disabled={enviando}>{enviando ? 'Entrando…' : 'Entrar'}</Botao>
      </form>
    </main>
  )
}
