using Domain;
using Domain.Entities;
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
}
