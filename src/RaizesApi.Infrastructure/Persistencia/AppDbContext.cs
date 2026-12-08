using Microsoft.EntityFrameworkCore;
using RaizesApi.Domain.Entities;

namespace RaizesApi.Infrastructure.Persistencia;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Unidade> Unidades => Set<Unidade>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Estoque> Estoques => Set<Estoque>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();
    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();
    public DbSet<AuditoriaLog> AuditoriaLogs => Set<AuditoriaLog>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Usuario>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Nome).HasMaxLength(120).IsRequired();
            e.Property(u => u.Email).HasMaxLength(160).IsRequired();
            e.Property(u => u.Perfil).HasConversion<string>();
        });

        mb.Entity<Produto>(e =>
        {
            e.Property(p => p.Nome).HasMaxLength(120).IsRequired();
            e.Property(p => p.Preco).HasPrecision(10, 2);
        });

        mb.Entity<Estoque>(e =>
        {
            // Uma linha de estoque por produto em cada unidade
            e.HasIndex(x => new { x.UnidadeId, x.ProdutoId }).IsUnique();
        });

        mb.Entity<Pedido>(e =>
        {
            e.Property(p => p.Total).HasPrecision(10, 2);
            e.Property(p => p.CanalPedido).HasConversion<string>();
            e.Property(p => p.Status).HasConversion<string>();
            e.HasOne(p => p.Pagamento)
             .WithOne(pg => pg.Pedido)
             .HasForeignKey<Pagamento>(pg => pg.PedidoId);
        });

        mb.Entity<ItemPedido>(e =>
        {
            e.Property(i => i.PrecoUnitario).HasPrecision(10, 2);
        });

        mb.Entity<Pagamento>(e =>
        {
            e.Property(p => p.Status).HasConversion<string>();
        });

        // Seed (os usuários de teste entram na Etapa 3, com senha em hash)
        mb.Entity<Unidade>().HasData(
            new Unidade { Id = 1, Nome = "Raízes do Nordeste - Centro", Cidade = "Belo Horizonte" },
            new Unidade { Id = 2, Nome = "Raízes do Nordeste - Savassi", Cidade = "Belo Horizonte" }
        );

        mb.Entity<Produto>().HasData(
            new Produto { Id = 1, Nome = "Baião de Dois", Descricao = "Arroz, feijão e queijo coalho", Preco = 24.90m },
            new Produto { Id = 2, Nome = "Tapioca de Carne de Sol", Descricao = "Tapioca recheada", Preco = 19.90m },
            new Produto { Id = 3, Nome = "Suco de Cajá", Descricao = "500 ml", Preco = 9.90m }
        );

        mb.Entity<Estoque>().HasData(
            new Estoque { Id = 1, UnidadeId = 1, ProdutoId = 1, Quantidade = 50 },
            new Estoque { Id = 2, UnidadeId = 1, ProdutoId = 2, Quantidade = 40 },
            new Estoque { Id = 3, UnidadeId = 1, ProdutoId = 3, Quantidade = 5 },
            new Estoque { Id = 4, UnidadeId = 2, ProdutoId = 1, Quantidade = 30 },
            new Estoque { Id = 5, UnidadeId = 2, ProdutoId = 2, Quantidade = 0 }
        );
    }
}