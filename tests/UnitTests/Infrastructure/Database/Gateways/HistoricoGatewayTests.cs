using Domain;
using Domain.Entities;
using Infrastructure.Database;
using Infrastructure.Database.Gateways;
using Microsoft.EntityFrameworkCore;

namespace UnitTests.Infrastructure.Database.Gateways;

public sealed class HistoricoGatewayTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        var db = new AppDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    [Fact]
    public async Task Assinatura_RegistraVigenciaSoQuandoOPlanoMuda()
    {
        // Arrange
        await using var db = CreateDb();
        var assinaturas = new AssinaturaGateway(db);
        var historico = new HistoricoGateway(db);
        var assinatura = Assinatura.Criar(Guid.NewGuid(), PlanosPadrao.NomeMinimo);

        // Act
        await assinaturas.TryAddAsync(assinatura, CancellationToken.None);
        await assinaturas.UpdateAsync(assinatura, CancellationToken.None);
        var troca = await assinaturas.GetByUserIdAsync(assinatura.UserId, CancellationToken.None);
        Assert.NotNull(troca);
        troca.TrocarPlano(PlanosPadrao.NomePadrao);
        await assinaturas.UpdateAsync(troca, CancellationToken.None);
        var vigencias = await historico.ListarPorUserIdAsync(assinatura.UserId, CancellationToken.None);

        // Assert
        Assert.Equal([PlanosPadrao.NomeMinimo, PlanosPadrao.NomePadrao], vigencias.Select(v => v.Plano));
        Assert.Equal(assinatura.CriadaEm, vigencias[0].Desde);
        Assert.True(vigencias[1].Desde >= vigencias[0].Desde);
    }

    [Fact]
    public async Task Plano_RegistraVigenciaSoQuandoOsLimitesMudam_EMantemAposExclusao()
    {
        // Arrange
        await using var db = CreateDb();
        var planos = new PlanoGateway(db);
        var historico = new HistoricoGateway(db);
        var plano = Plano.Criar("enterprise", 100, 50, 80, 10, 3);

        // Act
        await planos.TryAddAsync(plano, CancellationToken.None);
        await planos.UpdateAsync(Plano.Criar("enterprise", 100, 50, 80, 10, 3), CancellationToken.None);
        await planos.UpdateAsync(Plano.Criar("enterprise", 200, 60, 90, 11, 1), CancellationToken.None);
        await planos.TryDeleteAsync("enterprise", CancellationToken.None);
        var vigencias = await historico.ListarPorPlanosAsync(["enterprise"], CancellationToken.None);

        // Assert
        Assert.Equal([100, 200], vigencias.Select(v => v.MaxUploadMbMes));
        Assert.Equal([50, 60], vigencias.Select(v => v.MaxVideoMb));
        Assert.Equal([80, 90], vigencias.Select(v => v.MaxZipsRetidosMb));
        Assert.Equal([10, 11], vigencias.Select(v => v.MaxRetencaoDias));
        Assert.Equal([3, 1], vigencias.Select(v => v.ClassePrioridade));
    }
}
