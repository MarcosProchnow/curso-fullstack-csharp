using Microsoft.EntityFrameworkCore;
using Oficina.Dominio;

namespace Oficina.Dados;

public class Banco(DbContextOptions<Banco> opcoes) : DbContext(opcoes)
{
    /// <summary>Compara sem diferenciar maiúsculas nem acentos: "jose" encontra "José".</summary>
    const string SemAcento = "Latin1_General_100_CI_AI";

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<Servico> Servicos => Set<Servico>();
    public DbSet<Peca> Pecas => Set<Peca>();
    public DbSet<Ordem> Ordens => Set<Ordem>();
    public DbSet<ItemOrdem> ItensOrdem => Set<ItemOrdem>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<MovimentoDeEstoque> Movimentos => Set<MovimentoDeEstoque>();
    public DbSet<Agendamento> Agendamentos => Set<Agendamento>();
    public DbSet<FotoDaOrdem> Fotos => Set<FotoDaOrdem>();

    protected override void ConfigureConventions(ModelConfigurationBuilder c)
    {
        c.Properties<decimal>().HavePrecision(10, 2);
        c.Properties<EstadoOrdem>().HaveConversion<string>().HaveMaxLength(12);
        c.Properties<MeioAprovacao>().HaveConversion<string>().HaveMaxLength(12);
        c.Properties<Perfil>().HaveConversion<string>().HaveMaxLength(12);
        c.Properties<TipoMovimento>().HaveConversion<string>().HaveMaxLength(12);
        c.Properties<EstadoAgendamento>().HaveConversion<string>().HaveMaxLength(12);
    }

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<Cliente>(e =>
        {
            e.Property(c => c.Nome).HasMaxLength(100).UseCollation(SemAcento);
            e.Property(c => c.Telefone).HasMaxLength(11);
            e.Property(c => c.Email).HasMaxLength(150);
            e.HasIndex(c => c.Nome);
        });

        m.Entity<Veiculo>(e =>
        {
            e.Property(v => v.Placa).HasMaxLength(7);
            e.Property(v => v.Marca).HasMaxLength(50);
            e.Property(v => v.Modelo).HasMaxLength(50).UseCollation(SemAcento);
            e.HasIndex(v => v.Placa).IsUnique();
            e.HasOne(v => v.Cliente).WithMany(c => c.Veiculos).HasForeignKey(v => v.ClienteId).OnDelete(DeleteBehavior.Restrict);
        });

        m.Entity<Servico>(e =>
        {
            e.Property(s => s.Nome).HasMaxLength(100).UseCollation(SemAcento);
            e.ToTable(t => t.HasCheckConstraint("CK_Servicos_Preco", "[Preco] > 0"));
        });

        m.Entity<Peca>(e =>
        {
            e.Property(p => p.Codigo).HasMaxLength(20);
            e.Property(p => p.Nome).HasMaxLength(100).UseCollation(SemAcento);
            e.HasIndex(p => p.Codigo).IsUnique();
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Pecas_Preco", "[Preco] > 0");
                t.HasCheckConstraint("CK_Pecas_Estoque", "[Estoque] >= 0 AND [EstoqueMinimo] >= 0");
            });
        });

        m.Entity<Ordem>(e =>
        {
            e.Property(o => o.Problema).HasMaxLength(500);
            e.Property(o => o.AutorizadaPor).HasMaxLength(100);
            e.Property(o => o.MotivoCancelamento).HasMaxLength(200);
            e.Property(o => o.Versao).IsRowVersion();
            e.HasOne(o => o.Veiculo).WithMany().HasForeignKey(o => o.VeiculoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(o => o.AprovadaPorUsuario).WithMany().HasForeignKey(o => o.AprovadaPorUsuarioId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(o => o.Itens).WithOne().HasForeignKey(i => i.OrdemId).OnDelete(DeleteBehavior.Cascade);
            e.Navigation(o => o.Itens).HasField("_itens").UsePropertyAccessMode(PropertyAccessMode.Field);
            e.HasIndex(o => new { o.Estado, o.PrevisaoEntrega });
            e.HasIndex(o => o.ConcluidaEm).IncludeProperties(o => o.Total);
        });

        m.Entity<ItemOrdem>(e =>
        {
            e.Property(i => i.Descricao).HasMaxLength(100);
            e.Ignore(i => i.Total);
            e.HasOne<Servico>().WithMany().HasForeignKey(i => i.ServicoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Peca>().WithMany().HasForeignKey(i => i.PecaId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(i => new { i.OrdemId, i.ServicoId }).IsUnique().HasFilter("[ServicoId] IS NOT NULL");
            e.HasIndex(i => new { i.OrdemId, i.PecaId }).IsUnique().HasFilter("[PecaId] IS NOT NULL");
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_ItensOrdem_Tipo", "([ServicoId] IS NULL AND [PecaId] IS NOT NULL) OR ([ServicoId] IS NOT NULL AND [PecaId] IS NULL)");
                t.HasCheckConstraint("CK_ItensOrdem_Quantidade", "[Quantidade] BETWEEN 1 AND 999");
            });
        });

        m.Entity<Usuario>(e =>
        {
            e.Property(u => u.Nome).HasMaxLength(100);
            e.Property(u => u.Login).HasMaxLength(50);
            e.Property(u => u.SenhaHash).HasMaxLength(200);
            // vale para quem já estava cadastrado: sem isto, a migração desativa todo mundo
            e.Property(u => u.Ativo).HasDefaultValue(true);
            e.HasIndex(u => u.Login).IsUnique();
        });

        m.Entity<MovimentoDeEstoque>(e =>
        {
            // cada chave estrangeira já ganha um índice: a busca por peça usa o de PecaId
            e.HasOne(x => x.Peca).WithMany().HasForeignKey(x => x.PecaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Ordem>().WithMany().HasForeignKey(x => x.OrdemId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Restrict);
            e.ToTable("MovimentosDeEstoque", t =>
                t.HasCheckConstraint("CK_MovimentosDeEstoque_Saldo", "[Quantidade] <> 0 AND [SaldoDepois] >= 0"));
        });

        m.Entity<Agendamento>(e =>
        {
            e.Property(a => a.Motivo).HasMaxLength(200);
            e.Property(a => a.MotivoCancelamento).HasMaxLength(200);
            e.Property(a => a.Versao).IsRowVersion();
            e.HasOne(a => a.Veiculo).WithMany().HasForeignKey(a => a.VeiculoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.Ordem).WithOne().HasForeignKey<Agendamento>(a => a.OrdemId).OnDelete(DeleteBehavior.Restrict);
            // segura o terceiro veículo do horário. O cancelado fica fora, e a vaga volta a valer
            e.HasIndex(a => new { a.Dia, a.Hora, a.Vaga }).IsUnique().HasFilter("[Estado] <> 'Cancelado'");
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Agendamentos_Hora", "[Hora] BETWEEN 8 AND 16");
                t.HasCheckConstraint("CK_Agendamentos_Vaga", "[Vaga] BETWEEN 1 AND 2");
            });
        });

        m.Entity<FotoDaOrdem>(e =>
        {
            e.Property(f => f.Tipo).HasMaxLength(10);
            e.HasOne<Ordem>().WithMany().HasForeignKey(f => f.OrdemId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(f => f.Usuario).WithMany().HasForeignKey(f => f.UsuarioId).OnDelete(DeleteBehavior.Restrict);
            e.ToTable("FotosDaOrdem", t => t.HasCheckConstraint("CK_FotosDaOrdem_Tamanho", "DATALENGTH([Conteudo]) BETWEEN 1 AND 2097152"));
        });
    }
}
