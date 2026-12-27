import { useState } from 'react'
import type { ReactNode } from 'react'
import { useSearchParams } from 'react-router'
import { ErroDaApi, chamar, mensagemDe, parametros } from '../api.ts'
import type { Pagina } from '../tipos.ts'
import { useBusca } from '../useBusca.ts'
import { Aviso, Botao, Campo, Paginacao, Situacao, Titulo } from './Basicos.tsx'
import { CaixaDeBusca } from './CaixaDeBusca.tsx'

export type Coluna<T> = { titulo: string; valor: (item: T) => ReactNode; numero?: boolean }

export type Valores = Record<string, string>

export type CampoDoFormulario = {
  nome: string
  rotulo: string
  dica?: string
  teclado?: 'numeric' | 'decimal' | 'tel' | 'email'
  soAoCriar?: boolean
  /** Esconde o que é digitado. */
  senha?: boolean
  /** Vira uma lista para escolher. */
  opcoes?: string[]
}

type Props<T> = {
  titulo: string
  singular: string
  /** "Novo" ou "Nova", conforme o cadastro. */
  novo: 'Novo' | 'Nova'
  caminho: string
  rotuloDaBusca: string
  podeEditar: boolean
  /** Para o que não pode ser excluído, como um usuário. */
  semExcluir?: boolean
  colunas: Coluna<T>[]
  campos: CampoDoFormulario[]
  /** Transforma o registro em textos, para preencher o formulário. */
  paraFormulario: (item: T) => Valores
  /** Transforma os textos digitados no que a API espera. */
  paraApi: (valores: Valores) => object
  /** Campo especial, como a escolha do cliente de um veículo. */
  extra?: (valores: Valores, mudar: (nome: string, valor: string) => void, erros: Record<string, string>, item: T | null) => ReactNode
  /** Botões a mais em cada linha. */
  acoes?: (item: T, recarregar: () => void) => ReactNode
  filtros?: ReactNode
  parametrosExtras?: Record<string, string | null>
  descrever: (item: T) => string
}

/** Lista, busca, páginas e formulário. Todas as telas de cadastro usam este componente. */
export function Cadastro<T extends { id: number }>(p: Props<T>) {
  const [url, setUrl] = useSearchParams()
  const busca = url.get('busca') ?? ''
  const pagina = Number(url.get('pagina')) || 1
  const lista = useBusca<Pagina<T>>(p.caminho + parametros({ busca, pagina: pagina > 1 ? pagina : null, ...p.parametrosExtras }))
  const [editando, setEditando] = useState<T | 'novo' | null>(null)
  const [excluindo, setExcluindo] = useState<T | null>(null)
  const [recado, setRecado] = useState<{ tipo: 'certo' | 'erro'; texto: string } | null>(null)

  function navegar(mudancas: Record<string, string>) {
    const nova = new URLSearchParams(url)
    for (const [nome, valor] of Object.entries(mudancas)) {
      if (valor) nova.set(nome, valor)
      else nova.delete(nome)
    }
    setUrl(nova)
  }

  async function excluir(item: T) {
    setExcluindo(null)
    try {
      await chamar(`${p.caminho}/${item.id}`, { metodo: 'DELETE' })
      setRecado({ tipo: 'certo', texto: `${p.descrever(item)}: excluído.` })
      lista.recarregar()
    } catch (e) {
      setRecado({ tipo: 'erro', texto: mensagemDe(e) })
    }
  }

  return (
    <>
      <Titulo texto={p.titulo}>
        {p.podeEditar && !editando && (
          <Botao tipo="principal" onClick={() => { setRecado(null); setEditando('novo') }}>{p.novo} {p.singular}</Botao>
        )}
      </Titulo>
      {recado && <Aviso tipo={recado.tipo}>{recado.texto}</Aviso>}
      {editando && (
        <Formulario
          key={editando === 'novo' ? 'novo' : editando.id}
          cadastro={p}
          item={editando === 'novo' ? null : editando}
          aoFechar={() => setEditando(null)}
          aoSalvar={(texto) => {
            setEditando(null)
            setRecado({ tipo: 'certo', texto })
            lista.recarregar()
          }}
        />
      )}
      <div className="filtros">
        <CaixaDeBusca key={busca} rotulo={p.rotuloDaBusca} inicial={busca} aoBuscar={(texto) => navegar({ busca: texto, pagina: '' })} />
        {p.filtros}
      </div>
      <Situacao busca={lista} vazio={(d) => d.total === 0 && (busca ? `Nada encontrado para "${busca}".` : 'Nenhum registro por aqui ainda.')}>
        {(d) => (
          <>
            <table>
              <thead>
                <tr>
                  {p.colunas.map((c) => <th key={c.titulo} scope="col" className={c.numero ? 'numero' : undefined}>{c.titulo}</th>)}
                  {p.podeEditar && <th scope="col">Ações</th>}
                </tr>
              </thead>
              <tbody>
                {d.itens.map((item) => (
                  <tr key={item.id}>
                    {p.colunas.map((c) => <td key={c.titulo} data-rotulo={c.titulo} className={c.numero ? 'numero' : undefined}>{c.valor(item)}</td>)}
                    {p.podeEditar && (
                      <td className="acoes">
                        {excluindo?.id === item.id ? (
                          <>
                            <span>Excluir mesmo?</span>
                            <Botao tipo="perigo" onClick={() => excluir(item)}>Sim, excluir</Botao>
                            <Botao autoFocus onClick={() => setExcluindo(null)}>Não</Botao>
                          </>
                        ) : (
                          <>
                            {p.acoes?.(item, lista.recarregar)}
                            <Botao tipo="discreto" aria-label={`Editar ${p.descrever(item)}`} onClick={() => { setRecado(null); setEditando(item) }}>Editar</Botao>
                            {!p.semExcluir && <Botao tipo="discreto" aria-label={`Excluir ${p.descrever(item)}`} onClick={() => setExcluindo(item)}>Excluir</Botao>}
                          </>
                        )}
                      </td>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
            <Paginacao numero={d.numero} tamanho={d.tamanho} total={d.total} aoMudar={(n) => navegar({ pagina: n > 1 ? String(n) : '' })} />
          </>
        )}
      </Situacao>
    </>
  )
}

function Formulario<T extends { id: number }>({ cadastro: p, item, aoFechar, aoSalvar }: {
  cadastro: Props<T>
  item: T | null
  aoFechar: () => void
  aoSalvar: (recado: string) => void
}) {
  const campos = p.campos.filter((c) => !item || !c.soAoCriar)
  const [valores, setValores] = useState<Valores>(() => (item ? p.paraFormulario(item) : {}))
  const [erros, setErros] = useState<Record<string, string>>({})
  const [erro, setErro] = useState<string | null>(null)
  const [salvando, setSalvando] = useState(false)
  const mudar = (nome: string, valor: string) => setValores((v) => ({ ...v, [nome]: valor }))
  const titulo = item ? `Editar ${p.descrever(item)}` : `${p.novo} ${p.singular}`

  async function salvar() {
    setSalvando(true)
    setErro(null)
    setErros({})
    try {
      await chamar(p.caminho + (item ? `/${item.id}` : ''), { metodo: item ? 'PUT' : 'POST', corpo: p.paraApi(valores) })
      aoSalvar('Cadastro salvo.')
    } catch (e) {
      if (e instanceof ErroDaApi) setErros(e.campos)
      setErro(mensagemDe(e))
      setSalvando(false)
    }
  }

  return (
    <form className="folha" aria-label={titulo} noValidate onSubmit={(e) => { e.preventDefault(); void salvar() }}>
      <h2>{titulo}</h2>
      {erro && <Aviso tipo="erro">{erro}</Aviso>}
      <div className="campos">
        {p.extra?.(valores, mudar, erros, item)}
        {campos.map((c, i) => (
          <Campo key={c.nome} rotulo={c.rotulo} dica={c.dica} erro={erros[c.nome]}>
            {(ligacao) =>
              c.opcoes ? (
                <select {...ligacao} value={valores[c.nome] ?? ''} onChange={(e) => mudar(c.nome, e.target.value)}>
                  <option value="">Escolha</option>
                  {c.opcoes.map((o) => <option key={o} value={o}>{o}</option>)}
                </select>
              ) : (
                <input
                  {...ligacao}
                  autoFocus={i === 0 && !p.extra}
                  type={c.senha ? 'password' : undefined}
                  autoComplete={c.senha ? 'new-password' : undefined}
                  inputMode={c.teclado}
                  value={valores[c.nome] ?? ''}
                  onChange={(e) => mudar(c.nome, e.target.value)}
                />
              )
            }
          </Campo>
        ))}
      </div>
      <div className="botoes">
        <Botao tipo="principal" enviar disabled={salvando}>{salvando ? 'Salvando…' : 'Salvar'}</Botao>
        <Botao onClick={aoFechar}>Voltar sem salvar</Botao>
      </div>
    </form>
  )
}
