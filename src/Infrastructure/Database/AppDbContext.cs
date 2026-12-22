using Domain;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Plano> Planos => Set<Plano>();

    public DbSet<PlanoVersao> PlanoVersoes => Set<PlanoVersao>();

    public DbSet<Assinatura> Assinaturas => Set<Assinatura>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var planos = modelBuilder.Entity<Plano>();
        planos.ToTable("planos");
        planos.HasKey(p => p.Id);
        planos.Property(p => p.Nome).HasMaxLength(Plano.NomeMaxLength).IsRequired();
        planos.HasIndex(p => p.Nome).IsUnique();
        planos.HasData(
            new { Id = PlanosPadrao.MinimoId, Nome = PlanosPadrao.NomeMinimo },
            new { Id = PlanosPadrao.PadraoId, Nome = PlanosPadrao.NomePadrao },
            new { Id = PlanosPadrao.MaximoId, Nome = PlanosPadrao.NomeMaximo });

        var versoes = modelBuilder.Entity<PlanoVersao>();
        versoes.ToTable("plano_versoes");
        versoes.HasKey(v => v.Id);
        versoes.Property(v => v.PlanoId).IsRequired();
        versoes.Property(v => v.Numero).IsRequired();
        versoes.Property(v => v.MaxUploadMbMes).IsRequired();
        versoes.Property(v => v.MaxVideoMb).IsRequired();
        versoes.Property(v => v.MaxZipsRetidosMb).IsRequired();
        versoes.Property(v => v.MaxRetencaoDias).IsRequired();
        versoes.Property(v => v.ClassePrioridade).IsRequired();
        versoes.Property(v => v.CriadaEm).IsRequired();
        versoes.HasIndex(v => new { v.PlanoId, v.Numero }).IsUnique();
        versoes.HasOne<Plano>().WithMany().HasForeignKey(v => v.PlanoId).OnDelete(DeleteBehavior.Restrict);
        versoes.HasData(
            new
            {
                Id = PlanosPadrao.MinimoVersaoId,
                PlanoId = PlanosPadrao.MinimoId,
                Numero = 1,
                MaxUploadMbMes = 2048,
                MaxVideoMb = 500,
                MaxZipsRetidosMb = 1024,
                MaxRetencaoDias = 7,
                ClassePrioridade = 2,
                CriadaEm = PlanosPadrao.SeedCriadaEm
            },
            new
            {
                Id = PlanosPadrao.PadraoVersaoId,
                PlanoId = PlanosPadrao.PadraoId,
                Numero = 1,
                MaxUploadMbMes = 20480,
                MaxVideoMb = 1024,
                MaxZipsRetidosMb = 10240,
                MaxRetencaoDias = 30,
                ClassePrioridade = 1,
                CriadaEm = PlanosPadrao.SeedCriadaEm
            },
            new
            {
                Id = PlanosPadrao.MaximoVersaoId,
                PlanoId = PlanosPadrao.MaximoId,
                Numero = 1,
                MaxUploadMbMes = 1048576,
                MaxVideoMb = 1024,
                MaxZipsRetidosMb = 524288,
                MaxRetencaoDias = 365,
                ClassePrioridade = 0,
                CriadaEm = PlanosPadrao.SeedCriadaEm
            });

        var assinaturas = modelBuilder.Entity<Assinatura>();
        assinaturas.ToTable("assinaturas");
        assinaturas.HasKey(a => a.UserId);
        assinaturas.Property(a => a.PlanoId).IsRequired();
        assinaturas.Property(a => a.CriadaEm).IsRequired();
        assinaturas.Property(a => a.AtualizadaEm).IsRequired();
        assinaturas.HasOne<Plano>().WithMany().HasForeignKey(a => a.PlanoId).OnDelete(DeleteBehavior.Restrict);
    }
}
