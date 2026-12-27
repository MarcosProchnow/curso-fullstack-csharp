import { useState } from 'react'
import { chamar, ErroDaApi, mensagemDe } from '../api.ts'
import { Aviso, Botao, Campo } from '../componentes/Basicos.tsx'
import { Cadastro } from '../componentes/Cadastro.tsx'
import type { Usuario } from '../tipos.ts'

export function Usuarios() {
  return (
    <Cadastro<Usuario>
      titulo="Usuários"
      singular="usuário"
      novo="Novo"
      caminho="/usuarios"
      rotuloDaBusca="Buscar por nome ou usuário"
      podeEditar
      semExcluir
      descrever={(u) => u.nome}
      colunas={[
        { titulo: 'Nome', valor: (u) => u.nome },
        { titulo: 'Usuário', valor: (u) => u.login },
        { titulo: 'Perfil', valor: (u) => u.perfil },
        { titulo: 'Situação', valor: (u) => (u.ativo ? 'Ativo' : <span className="etiqueta cancelada">Desativado</span>) },
      ]}
      campos={[
        { nome: 'nome', rotulo: 'Nome' },
        { nome: 'login', rotulo: 'Usuário', dica: 'Sem espaço. É usado para entrar e não muda depois', soAoCriar: true },
        { nome: 'senha', rotulo: 'Senha inicial', dica: 'No mínimo 12 caracteres', senha: true, soAoCriar: true },
        { nome: 'perfil', rotulo: 'Perfil', opcoes: ['Atendente', 'Gerente'] },
      ]}
      paraFormulario={(u) => ({ nome: u.nome, perfil: u.perfil })}
      paraApi={(v) => ({ nome: v.nome, login: v.login, senha: v.senha, perfil: v.perfil || null })}
      acoes={(usuario, recarregar) => <Acesso usuario={usuario} aoMudar={recarregar} />}
    />
  )
}

function Acesso({ usuario, aoMudar }: { usuario: Usuario; aoMudar: () => void }) {
  const [acao, setAcao] = useState<'senha' | 'desativar' | null>(null)
  const [senha, setSenha] = useState('')
  const [erro, setErro] = useState<string | null>(null)

  function fechar() {
    setAcao(null)
    setSenha('')
    setErro(null)
  }

  async function enviar(caminho: 'senha' | 'desativacao' | 'reativacao', corpo?: object) {
    setErro(null)
    try {
      await chamar(`/usuarios/${usuario.id}/${caminho}`, { metodo: 'POST', corpo })
      fechar()
      aoMudar()
    } catch (e) {
      setErro(e instanceof ErroDaApi ? (e.campos.senha ?? e.message) : mensagemDe(e))
    }
  }

  if (acao === 'senha')
    return (
      <form className="entrada-de-peca" aria-label={`Trocar a senha de ${usuario.nome}`} noValidate onSubmit={(e) => { e.preventDefault(); void enviar('senha', { senha }) }}>
        <Campo rotulo="Senha nova" erro={erro ?? undefined} dica="A sessão aberta desta pessoa termina">
          {(ligacao) => <input {...ligacao} autoFocus type="password" autoComplete="new-password" value={senha} onChange={(e) => setSenha(e.target.value)} />}
        </Campo>
        <Botao tipo="principal" enviar>Trocar senha</Botao>
        <Botao onClick={fechar}>Voltar</Botao>
      </form>
    )
  return (
    <>
      {erro && <Aviso tipo="erro">{erro}</Aviso>}
      {acao === 'desativar' ? (
        <>
          <span>Desativar mesmo? A pessoa sai do sistema na hora.</span>
          <Botao tipo="perigo" onClick={() => enviar('desativacao')}>Sim, desativar</Botao>
          <Botao autoFocus onClick={fechar}>Não</Botao>
        </>
      ) : (
        <>
          <Botao tipo="discreto" aria-label={`Trocar a senha de ${usuario.nome}`} onClick={() => setAcao('senha')}>Trocar senha</Botao>
          {usuario.ativo ? (
            <Botao tipo="discreto" aria-label={`Desativar ${usuario.nome}`} onClick={() => setAcao('desativar')}>Desativar</Botao>
          ) : (
            <Botao tipo="discreto" aria-label={`Reativar ${usuario.nome}`} onClick={() => enviar('reativacao')}>Reativar</Botao>
          )}
        </>
      )}
    </>
  )
}
