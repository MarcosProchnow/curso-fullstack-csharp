import { useState } from 'react'
import { Link, useSearchParams } from 'react-router'
import { chamar, mensagemDe } from '../api.ts'
import { Aviso, Botao, Campo } from '../componentes/Basicos.tsx'
import { Cadastro } from '../componentes/Cadastro.tsx'
import { Escolha } from '../componentes/Escolha.tsx'
import { dinheiro, escreverDinheiro, lerDinheiro, lerInteiro, telefone } from '../formatos.ts'
import { useSessao } from '../sessao.ts'
import type { Cliente, Peca, Servico, Veiculo } from '../tipos.ts'

export function Clientes() {
  return (
    <Cadastro<Cliente>
      titulo="Clientes"
      singular="cliente"
      novo="Novo"
      caminho="/clientes"
      rotuloDaBusca="Buscar por nome"
      podeEditar
      descrever={(c) => c.nome}
      colunas={[
        { titulo: 'Nome', valor: (c) => c.nome },
        { titulo: 'Telefone', valor: (c) => telefone(c.telefone) },
        { titulo: 'E-mail', valor: (c) => c.email ?? 'Não informado' },
      ]}
      campos={[
        { nome: 'nome', rotulo: 'Nome' },
        { nome: 'telefone', rotulo: 'Telefone', dica: 'Com DDD', teclado: 'tel' },
        { nome: 'email', rotulo: 'E-mail (opcional)', teclado: 'email' },
      ]}
      paraFormulario={(c) => ({ nome: c.nome, telefone: telefone(c.telefone), email: c.email ?? '' })}
      paraApi={(v) => ({ nome: v.nome, telefone: v.telefone, email: v.email })}
    />
  )
}

export function Veiculos() {
  return (
    <Cadastro<Veiculo>
      titulo="Veículos"
      singular="veículo"
      novo="Novo"
      caminho="/veiculos"
      rotuloDaBusca="Buscar por placa, modelo ou cliente"
      podeEditar
      descrever={(v) => `${v.modelo} ${v.placa}`}
      colunas={[
        { titulo: 'Placa', valor: (v) => <strong className="placa">{v.placa}</strong> },
        { titulo: 'Veículo', valor: (v) => `${v.marca} ${v.modelo}` },
        { titulo: 'Ano', valor: (v) => v.ano },
        { titulo: 'Cliente', valor: (v) => v.cliente },
      ]}
      campos={[
        { nome: 'placa', rotulo: 'Placa', dica: 'ABC1234 ou ABC1D23' },
        { nome: 'marca', rotulo: 'Marca' },
        { nome: 'modelo', rotulo: 'Modelo' },
        { nome: 'ano', rotulo: 'Ano', teclado: 'numeric' },
      ]}
      paraFormulario={(v) => ({ clienteId: String(v.clienteId), placa: v.placa, marca: v.marca, modelo: v.modelo, ano: String(v.ano) })}
      paraApi={(v) => ({ clienteId: v.clienteId ? Number(v.clienteId) : null, placa: v.placa, marca: v.marca, modelo: v.modelo, ano: lerInteiro(v.ano ?? '') })}
      extra={(valores, mudar, erros, item) => (
        <Escolha<Cliente>
          rotulo="Cliente"
          caminho="/clientes"
          descrever={(c) => c.nome}
          valor={valores.clienteId ? Number(valores.clienteId) : null}
          aoEscolher={(id) => mudar('clienteId', id ? String(id) : '')}
          erro={erros.clienteId}
          escolhido={item ? { id: item.clienteId, texto: item.cliente } : undefined}
        />
      )}
      acoes={(v) => <Link className="botao discreto" aria-label={`Ordens de ${v.modelo} ${v.placa}`} to={`/ordens?veiculoId=${v.id}`}>Ordens</Link>}
    />
  )
}

export function Servicos() {
  const { ehGerente } = useSessao()
  return (
    <Cadastro<Servico>
      titulo="Serviços"
      singular="serviço"
      novo="Novo"
      caminho="/servicos"
      rotuloDaBusca="Buscar por nome"
      podeEditar={ehGerente}
      descrever={(s) => s.nome}
      colunas={[
        { titulo: 'Serviço', valor: (s) => s.nome },
        { titulo: 'Preço', valor: (s) => dinheiro(s.preco), numero: true },
      ]}
      campos={[
        { nome: 'nome', rotulo: 'Nome' },
        { nome: 'preco', rotulo: 'Preço', dica: 'Exemplo: 120,00', teclado: 'decimal' },
      ]}
      paraFormulario={(s) => ({ nome: s.nome, preco: escreverDinheiro(s.preco) })}
      paraApi={(v) => ({ nome: v.nome, preco: lerDinheiro(v.preco ?? '') })}
    />
  )
}

export function Pecas() {
  const { ehGerente } = useSessao()
  const [url, setUrl] = useSearchParams()
  const repor = url.get('repor') === 'true'
  return (
    <Cadastro<Peca>
      titulo="Peças"
      singular="peça"
      novo="Nova"
      caminho="/pecas"
      rotuloDaBusca="Buscar por nome ou código"
      podeEditar={ehGerente}
      descrever={(p) => p.nome}
      parametrosExtras={{ repor: repor ? 'true' : null }}
      filtros={
        <label className="marcar">
          <input type="checkbox" checked={repor} onChange={(e) => setUrl(e.target.checked ? { repor: 'true' } : {})} /> Só as que precisam repor
        </label>
      }
      colunas={[
        { titulo: 'Código', valor: (p) => p.codigo },
        { titulo: 'Peça', valor: (p) => p.nome },
        { titulo: 'Preço', valor: (p) => dinheiro(p.preco), numero: true },
        { titulo: 'Estoque', valor: (p) => <>{p.repor && <span className="etiqueta atrasada">Repor</span>} {p.estoque}</>, numero: true },
        { titulo: 'Mínimo', valor: (p) => p.estoqueMinimo, numero: true },
      ]}
      campos={[
        { nome: 'codigo', rotulo: 'Código' },
        { nome: 'nome', rotulo: 'Nome' },
        { nome: 'preco', rotulo: 'Preço', dica: 'Exemplo: 45,90', teclado: 'decimal' },
        { nome: 'estoque', rotulo: 'Estoque inicial', teclado: 'numeric', soAoCriar: true },
        { nome: 'estoqueMinimo', rotulo: 'Estoque mínimo', dica: 'Avisa quando chegar a este número', teclado: 'numeric' },
      ]}
      paraFormulario={(p) => ({ codigo: p.codigo, nome: p.nome, preco: escreverDinheiro(p.preco), estoqueMinimo: String(p.estoqueMinimo) })}
      paraApi={(v) => ({
        codigo: v.codigo,
        nome: v.nome,
        preco: lerDinheiro(v.preco ?? ''),
        estoque: lerInteiro(v.estoque ?? ''),
        estoqueMinimo: lerInteiro(v.estoqueMinimo ?? ''),
      })}
      acoes={(peca, recarregar) => (
        <>
          <Entrada peca={peca} aoEntrar={recarregar} />
          <Link className="botao discreto" aria-label={`Histórico de ${peca.nome}`} to={`/pecas/${peca.id}/historico`}>Histórico</Link>
        </>
      )}
    />
  )
}

function Entrada({ peca, aoEntrar }: { peca: Peca; aoEntrar: () => void }) {
  const [aberta, setAberta] = useState(false)
  const [quantidade, setQuantidade] = useState('')
  const [erro, setErro] = useState<string | null>(null)

  async function enviar() {
    setErro(null)
    try {
      await chamar(`/pecas/${peca.id}/entradas`, { metodo: 'POST', corpo: { quantidade: lerInteiro(quantidade) } })
      setAberta(false)
      setQuantidade('')
      aoEntrar()
    } catch (e) {
      setErro(mensagemDe(e))
    }
  }

  if (!aberta) return <Botao tipo="discreto" aria-label={`Entrada de ${peca.nome}`} onClick={() => setAberta(true)}>Entrada</Botao>
  return (
    <form className="entrada-de-peca" onSubmit={(e) => { e.preventDefault(); void enviar() }}>
      {erro && <Aviso tipo="erro">{erro}</Aviso>}
      <Campo rotulo="Quantidade que chegou">
        {(ligacao) => <input {...ligacao} autoFocus inputMode="numeric" value={quantidade} onChange={(e) => setQuantidade(e.target.value)} />}
      </Campo>
      <Botao tipo="principal" enviar>Somar ao estoque</Botao>
      <Botao onClick={() => setAberta(false)}>Voltar</Botao>
    </form>
  )
}
