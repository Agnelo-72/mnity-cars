using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MnityCars.Data.Entities;
using MnityCars.Data.Enums;
using MnityCars.Data.Identity;


namespace MnityCars.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Concessionario> Concessionarios => Set<Concessionario>();
    public DbSet<TipoViatura> TiposViatura => Set<TipoViatura>();
    public DbSet<TipoEnergia> TiposEnergia => Set<TipoEnergia>();
    public DbSet<Modelo> Modelos => Set<Modelo>();
    public DbSet<Versao> Versoes => Set<Versao>();
    public DbSet<Caracteristica> Caracteristicas => Set<Caracteristica>();
    public DbSet<VersaoCaracteristica> VersoesCaracteristicas => Set<VersaoCaracteristica>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<CategoriaVersao> CategoriasVersoes => Set<CategoriaVersao>();
    public DbSet<Viatura> Viaturas => Set<Viatura>();
    public DbSet<Marcacao> Marcacoes => Set<Marcacao>();
    public DbSet<ItemMarcacao> ItensMarcacao => Set<ItemMarcacao>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder); // obrigatório: tabelas do Identity

     
        foreach (var entity in builder.Model.GetEntityTypes()
                 .Where(e => e.ClrType.Namespace == typeof(Cliente).Namespace))
        {
            entity.SetTableName(entity.ClrType.Name);
        }


        // 1) Por defeito, NADA se apaga em cascata nas nossas entidades.
        //    Garante "só apagar viatura sem marcações" e evita o erro
        //    "multiple cascade paths" do SQL Server.
        foreach (var fk in builder.Model.GetEntityTypes()
                     .Where(e => e.ClrType.Namespace == typeof(Cliente).Namespace)
                     .SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }

        // 2) Exceções: linhas que só existem presas a outra (cascade)
        builder.Entity<ItemMarcacao>()
            .HasOne(i => i.Marcacao).WithMany(m => m.ItensMarcacao)
            .HasForeignKey(i => i.MarcacaoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<VersaoCaracteristica>()
            .HasOne(vc => vc.Versao).WithMany(v => v.VersoesCaracteristicas)
            .HasForeignKey(vc => vc.VersaoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<VersaoCaracteristica>()
            .HasOne(vc => vc.Caracteristica).WithMany(c => c.VersoesCaracteristicas)
            .HasForeignKey(vc => vc.CaracteristicaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CategoriaVersao>()
            .HasOne(cv => cv.Categoria).WithMany(c => c.CategoriasVersoes)
            .HasForeignKey(cv => cv.CategoriaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<CategoriaVersao>()
            .HasOne(cv => cv.Versao).WithMany(v => v.CategoriasVersoes)
            .HasForeignKey(cv => cv.VersaoId)
            .OnDelete(DeleteBehavior.Cascade);

        // 3) Relações explícitas: Cliente 1:1 com o utilizador e hierarquia de categorias
        builder.Entity<Cliente>()
            .HasOne(c => c.Utilizador).WithOne(u => u.Cliente)
            .HasForeignKey<Cliente>(c => c.UtilizadorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Categoria>()
            .HasOne(c => c.CategoriaPai).WithMany(c => c.SubCategorias)
            .HasForeignKey(c => c.CategoriaPaiId)
            .OnDelete(DeleteBehavior.Restrict);

        // 4) Estados guardados como texto + valores por defeito
        builder.Entity<Cliente>().Property(c => c.ClienteEstado)
            .HasConversion<string>().HasMaxLength(20)
            .HasDefaultValue(ClienteEstado.Pendente);

        builder.Entity<Marcacao>().Property(m => m.MarcacaoEstado)
            .HasConversion<string>().HasMaxLength(20)
            .HasDefaultValue(MarcacaoEstado.Pendente);

        builder.Entity<Marcacao>().Property(m => m.MarcacaoDataCriacao)
            .HasDefaultValueSql("SYSDATETIME()");

        // 5) UNIQUE do MER
        builder.Entity<TipoViatura>().HasIndex(t => t.TipoViaturaNome).IsUnique();
        builder.Entity<TipoEnergia>().HasIndex(t => t.TipoEnergiaNome).IsUnique();
        builder.Entity<Modelo>().HasIndex(m => m.ModeloNome).IsUnique();
        builder.Entity<Caracteristica>().HasIndex(c => c.CaracteristicaNome).IsUnique();
        builder.Entity<Viatura>().HasIndex(v => v.ViaturaCodigoInterno).IsUnique();
        builder.Entity<Versao>().HasIndex(v => new { v.ModeloId, v.VersaoNome }).IsUnique();
        builder.Entity<ItemMarcacao>().HasIndex(i => new { i.MarcacaoId, i.ViaturaId }).IsUnique();

        // 6) CHECK do MER
        builder.Entity<Cliente>().ToTable(t => t.HasCheckConstraint(
            "CK_Cliente_Estado", "[ClienteEstado] IN ('Pendente', 'Ativo', 'Inativo')"));
        builder.Entity<Marcacao>().ToTable(t => t.HasCheckConstraint(
            "CK_Marcacao_Estado", "[MarcacaoEstado] IN ('Pendente', 'Confirmada', 'Rejeitada')"));
        builder.Entity<Versao>().ToTable(t => t.HasCheckConstraint(
            "CK_Versao_Preco", "[VersaoPreco] >= 0"));
        builder.Entity<Viatura>().ToTable(t => t.HasCheckConstraint(
            "CK_Viatura_Quilometragem", "[ViaturaQuilometragem] >= 0"));
        builder.Entity<Categoria>().ToTable(t => t.HasCheckConstraint(
            "CK_Categoria_Pai", "[CategoriaPaiId] IS NULL OR [CategoriaPaiId] <> [CategoriaId]"));
    }
}



//so vai ser possivel apagar o que nao tem dependencias