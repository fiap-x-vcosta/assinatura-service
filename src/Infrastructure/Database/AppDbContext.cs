using Domain;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Plano> Planos => Set<Plano>();

    public DbSet<Assinatura> Assinaturas => Set<Assinatura>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var planos = modelBuilder.Entity<Plano>();
        planos.ToTable("planos");
        planos.HasKey(p => p.Id);
        planos.Property(p => p.Nome).HasMaxLength(Plano.NomeMaxLength).IsRequired();
        planos.Property(p => p.MaxUploadMbMes).IsRequired();
        planos.Property(p => p.MaxVideoMb).IsRequired();
        planos.Property(p => p.MaxZipsRetidosMb).IsRequired();
        planos.Property(p => p.MaxRetencaoDias).IsRequired();
        planos.Property(p => p.ClassePrioridade).IsRequired();
        planos.HasIndex(p => p.Nome).IsUnique();
        planos.HasData(
            new
            {
                Id = PlanosPadrao.MinimoId,
                Nome = PlanosPadrao.NomeMinimo,
                MaxUploadMbMes = 2048,
                MaxVideoMb = 500,
                MaxZipsRetidosMb = 1024,
                MaxRetencaoDias = 7,
                ClassePrioridade = 2
            },
            new
            {
                Id = PlanosPadrao.PadraoId,
                Nome = PlanosPadrao.NomePadrao,
                MaxUploadMbMes = 20480,
                MaxVideoMb = 1024,
                MaxZipsRetidosMb = 10240,
                MaxRetencaoDias = 30,
                ClassePrioridade = 1
            },
            new
            {
                Id = PlanosPadrao.MaximoId,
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
        assinaturas.Property(a => a.PlanoId).IsRequired();
        assinaturas.Property(a => a.CriadaEm).IsRequired();
        assinaturas.Property(a => a.AtualizadaEm).IsRequired();
        assinaturas.HasOne<Plano>().WithMany().HasForeignKey(a => a.PlanoId).OnDelete(DeleteBehavior.Restrict);
    }
}
