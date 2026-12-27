import { Cadastro } from '../componentes/Cadastro.tsx'
import { Escolha } from '../componentes/Escolha.tsx'
import { dinheiro, escreverDinheiro, lerDinheiro, lerInteiro, telefone } from '../formatos.ts'
import type { Cliente, Peca, Servico, Veiculo } from '../tipos.ts'

export function Clientes() {
  return (
    <Cadastro<Cliente>
      titulo="Clientes"
      singular="cliente"
      novo="Novo"
      caminho="/clientes"
      rotuloDaBusca="Buscar por nome"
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
    />
  )
}

export function Servicos() {
  return (
    <Cadastro<Servico>
      titulo="Serviços"
      singular="serviço"
      novo="Novo"
      caminho="/servicos"
      rotuloDaBusca="Buscar por nome"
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
  return (
    <Cadastro<Peca>
      titulo="Peças"
      singular="peça"
      novo="Nova"
      caminho="/pecas"
      rotuloDaBusca="Buscar por nome ou código"
      descrever={(p) => p.nome}
      colunas={[
        { titulo: 'Código', valor: (p) => p.codigo },
        { titulo: 'Peça', valor: (p) => p.nome },
        { titulo: 'Preço', valor: (p) => dinheiro(p.preco), numero: true },
        { titulo: 'Estoque', valor: (p) => p.estoque, numero: true },
        { titulo: 'Mínimo', valor: (p) => p.estoqueMinimo, numero: true },
      ]}
      campos={[
        { nome: 'codigo', rotulo: 'Código' },
        { nome: 'nome', rotulo: 'Nome' },
        { nome: 'preco', rotulo: 'Preço', dica: 'Exemplo: 45,90', teclado: 'decimal' },
        { nome: 'estoque', rotulo: 'Estoque', teclado: 'numeric' },
        { nome: 'estoqueMinimo', rotulo: 'Estoque mínimo', teclado: 'numeric' },
      ]}
      paraFormulario={(p) => ({ codigo: p.codigo, nome: p.nome, preco: escreverDinheiro(p.preco), estoque: String(p.estoque), estoqueMinimo: String(p.estoqueMinimo) })}
      paraApi={(v) => ({
        codigo: v.codigo,
        nome: v.nome,
        preco: lerDinheiro(v.preco ?? ''),
        estoque: lerInteiro(v.estoque ?? ''),
        estoqueMinimo: lerInteiro(v.estoqueMinimo ?? ''),
      })}
    />
  )
}
