using Mercadinho.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mercadinho.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Mapeamento das tabelas
    public DbSet<Pessoa> Pessoas { get; set; }
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Venda> Vendas { get; set; }
    public DbSet<ItemVenda> ItensVenda { get; set; }
    public DbSet<PagamentoVenda> PagamentosVenda { get; set; }
    public DbSet<ContaFinanceira> ContasFinanceiras { get; set; }
    public DbSet<LancamentoCaixa> LancamentosCaixa { get; set; }
    public DbSet<SessaoCaixa> SessoesCaixa { get; set; } // <-- Nova tabela de Caixa

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ==========================================
        // CONFIGURAÇÕES DE PRECISÃO DECIMAL (Fluent API)
        // ==========================================

        // Pessoa
        modelBuilder.Entity<Pessoa>()
            .Property(p => p.LimiteCredito)
            .HasPrecision(18, 2);

        // Produto
        modelBuilder.Entity<Produto>()
            .Property(p => p.PrecoVenda).HasPrecision(18, 2);
        
        modelBuilder.Entity<Produto>()
            .Property(p => p.EstoqueAtual).HasPrecision(18, 3);
            
        modelBuilder.Entity<Produto>()
            .Property(p => p.EstoqueMinimo).HasPrecision(18, 3);

        // Venda
        modelBuilder.Entity<Venda>()
            .Property(v => v.Total).HasPrecision(18, 2);
        modelBuilder.Entity<Venda>()
            .Property(v => v.ValorPago).HasPrecision(18, 2);
        modelBuilder.Entity<Venda>()
            .Property(v => v.ValorAPrazo).HasPrecision(18, 2);

        // ItemVenda
        modelBuilder.Entity<ItemVenda>()
            .Property(i => i.Quantidade).HasPrecision(18, 3);
        modelBuilder.Entity<ItemVenda>()
            .Property(i => i.PrecoUnitario).HasPrecision(18, 2);
        modelBuilder.Entity<ItemVenda>()
            .Property(i => i.Subtotal).HasPrecision(18, 2);

        // PagamentoVenda
        modelBuilder.Entity<PagamentoVenda>()
            .Property(p => p.Valor).HasPrecision(18, 2);

        // ContaFinanceira
        modelBuilder.Entity<ContaFinanceira>()
            .Property(c => c.Valor).HasPrecision(18, 2);

        // LancamentoCaixa
        modelBuilder.Entity<LancamentoCaixa>()
            .Property(l => l.Valor).HasPrecision(18, 2);

        // SessaoCaixa (Novas propriedades do Controle de Caixa)
        modelBuilder.Entity<SessaoCaixa>()
            .Property(s => s.ValorAbertura).HasPrecision(18, 2);
        modelBuilder.Entity<SessaoCaixa>()
            .Property(s => s.ValorFechamento).HasPrecision(18, 2);
        modelBuilder.Entity<SessaoCaixa>()
            .Property(s => s.ValorEsperado).HasPrecision(18, 2);

        // ==========================================
        // CONFIGURAÇÕES DE DELEÇÃO (Cascade vs Restrict)
        // ==========================================
        
        modelBuilder.Entity<Venda>()
            .HasMany(v => v.Itens)
            .WithOne(i => i.Venda)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Venda>()
            .HasMany(v => v.Pagamentos)
            .WithOne(p => p.Venda)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ContaFinanceira>()
            .HasOne(c => c.Venda)
            .WithMany(v => v.ContasGeradas)
            .HasForeignKey(c => c.VendaId)
            .OnDelete(DeleteBehavior.Restrict);

        // ==========================================
        // SEED (DADOS INICIAIS)
        // ==========================================
        
        modelBuilder.Entity<Pessoa>().HasData(new Pessoa
        {
            Id = 1,
            Nome = "Diversos (Consumidor Final)",
            Ativo = true,
            LimiteCredito = 0,
            BloqueadoParaFiado = true
        });
    }
}