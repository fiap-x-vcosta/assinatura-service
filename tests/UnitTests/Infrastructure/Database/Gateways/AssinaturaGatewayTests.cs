using Domain;
using Domain.Entities;
using Domain.Exceptions;
using Infrastructure.Database;
using Infrastructure.Database.Gateways;
using Microsoft.EntityFrameworkCore;

namespace UnitTests.Infrastructure.Database.Gateways;

public sealed class AssinaturaGatewayTests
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
    public async Task TryAdd_GetByUserId_RoundTrip()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new AssinaturaGateway(db);
        var userId = Guid.NewGuid();
        var assinatura = Assinatura.Criar(userId, PlanosPadrao.NomeMinimo);

        // Act
        var criada = await gateway.TryAddAsync(assinatura, CancellationToken.None);
        var loaded = await gateway.GetByUserIdAsync(userId, CancellationToken.None);
        var missing = await gateway.GetByUserIdAsync(Guid.NewGuid(), CancellationToken.None);
        var duplicada = await gateway.TryAddAsync(
            Assinatura.Criar(userId, PlanosPadrao.NomeMinimo),
            CancellationToken.None);

        // Assert
        Assert.True(criada);
        Assert.NotNull(loaded);
        Assert.Equal(PlanosPadrao.NomeMinimo, loaded.Plano);
        Assert.Null(missing);
        Assert.False(duplicada);
    }

    [Fact]
    public async Task Update_EExistePorPlano()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new AssinaturaGateway(db);
        var userId = Guid.NewGuid();
        var assinatura = Assinatura.Criar(userId, PlanosPadrao.NomeMinimo);
        await gateway.TryAddAsync(assinatura, CancellationToken.None);

        // Act
        var loaded = await gateway.GetByUserIdAsync(userId, CancellationToken.None);
        Assert.NotNull(loaded);
        loaded.TrocarPlano(PlanosPadrao.NomePadrao);
        await gateway.UpdateAsync(loaded, CancellationToken.None);
        var atualizada = await gateway.GetByUserIdAsync(userId, CancellationToken.None);
        var temMinimo = await gateway.ExistePorPlanoAsync(PlanosPadrao.NomeMinimo, CancellationToken.None);
        var temPadrao = await gateway.ExistePorPlanoAsync("  PADRAO  ", CancellationToken.None);

        // Assert
        Assert.NotNull(atualizada);
        Assert.Equal(PlanosPadrao.NomePadrao, atualizada.Plano);
        Assert.False(temMinimo);
        Assert.True(temPadrao);
    }

    [Fact]
    public async Task Update_QuandoNaoExiste_Lanca()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new AssinaturaGateway(db);
        var assinatura = Assinatura.Criar(Guid.NewGuid(), PlanosPadrao.NomeMinimo);

        // Act / Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() =>
            gateway.UpdateAsync(assinatura, CancellationToken.None));
    }
}
