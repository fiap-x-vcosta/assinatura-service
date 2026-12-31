using Domain;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Plano> Planos => Set<Plano>();

    public DbSet<Assinatura> Assinaturas => Set<Assinatura>();

    public const string VigenciaId = "Id";

    public DbSet<AssinaturaVigencia> AssinaturaVigencias => Set<AssinaturaVigencia>();

    public DbSet<PlanoVigencia> PlanoVigencias => Set<PlanoVigencia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var planos = modelBuilder.Entity<Plano>();
        planos.ToTable("planos");
        planos.HasKey(p => p.Nome);
        planos.Property(p => p.Nome).HasMaxLength(Plano.NomeMaxLength).IsRequired();
        planos.Property(p => p.MaxUploadMbMes).IsRequired();
        planos.Property(p => p.MaxVideoMb).IsRequired();
        planos.Property(p => p.MaxZipsRetidosMb).IsRequired();
        planos.Property(p => p.MaxRetencaoDias).IsRequired();
        planos.Property(p => p.ClassePrioridade).IsRequired();
        planos.HasData(
            new
            {
                Nome = PlanosPadrao.NomeMinimo,
                MaxUploadMbMes = 2048,
                MaxVideoMb = 500,
                MaxZipsRetidosMb = 1024,
                MaxRetencaoDias = 7,
                ClassePrioridade = 2
            },
            new
            {
                Nome = PlanosPadrao.NomePadrao,
                MaxUploadMbMes = 20480,
                MaxVideoMb = 1024,
                MaxZipsRetidosMb = 10240,
                MaxRetencaoDias = 30,
                ClassePrioridade = 1
            },
            new
            {
                Nome = PlanosPadrao.NomeMaximo,
                MaxUploadMbMes = 1048576,
                MaxVideoMb = 1024,
                MaxZipsRetidosMb = 524288,
                MaxRetencaoDias = 365,
                ClassePrioridade = 0
            });

        var assinaturas = modelBuilder.Entity<Assinatura>();
        assinaturas.ToTable("assinaturas");
        assinaturas.HasKey(a => a.UserId);
        assinaturas.Property(a => a.Plano).HasMaxLength(Plano.NomeMaxLength).IsRequired();
        assinaturas.Property(a => a.CriadaEm).IsRequired();
        assinaturas.Property(a => a.AtualizadaEm).IsRequired();
        assinaturas.HasOne<Plano>().WithMany().HasForeignKey(a => a.Plano).OnDelete(DeleteBehavior.Restrict);

        var assinaturaHistorico = modelBuilder.Entity<AssinaturaVigencia>();
        assinaturaHistorico.ToTable("assinatura_historico");
        assinaturaHistorico.Property<long>(VigenciaId).ValueGeneratedOnAdd();
        assinaturaHistorico.HasKey(VigenciaId);
        assinaturaHistorico.Property(v => v.UserId).IsRequired();
        assinaturaHistorico.Property(v => v.Plano).HasMaxLength(Plano.NomeMaxLength).IsRequired();
        assinaturaHistorico.Property(v => v.Desde).IsRequired();
        assinaturaHistorico.HasIndex(v => new { v.UserId, v.Desde });

        var planoHistorico = modelBuilder.Entity<PlanoVigencia>();
        planoHistorico.ToTable("plano_historico");
        planoHistorico.Property<long>(VigenciaId).ValueGeneratedOnAdd();
        planoHistorico.HasKey(VigenciaId);
        planoHistorico.Property(v => v.Plano).HasMaxLength(Plano.NomeMaxLength).IsRequired();
        planoHistorico.Property(v => v.MaxUploadMbMes).IsRequired();
        planoHistorico.Property(v => v.MaxVideoMb).IsRequired();
        planoHistorico.Property(v => v.MaxZipsRetidosMb).IsRequired();
        planoHistorico.Property(v => v.MaxRetencaoDias).IsRequired();
        planoHistorico.Property(v => v.ClassePrioridade).IsRequired();
        planoHistorico.Property(v => v.Desde).IsRequired();
        planoHistorico.HasIndex(v => new { v.Plano, v.Desde });
    }
}
