using Domain;
using Infrastructure.Database;
using Infrastructure.Database.Gateways;
using Microsoft.EntityFrameworkCore;

namespace UnitTests.Infrastructure.Database.Gateways;

public sealed class PlanoGatewayTests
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
    public async Task GetById_E_GetByNome_RetornamSeed()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new PlanoGateway(db);

        // Act
        var byId = await gateway.GetByIdAsync(PlanosPadrao.MinimoId, CancellationToken.None);
        var byNome = await gateway.GetByNomeAsync("  MINIMO  ", CancellationToken.None);
        var missing = await gateway.GetByNomeAsync("inexistente", CancellationToken.None);

        // Assert
        Assert.NotNull(byId);
        Assert.Equal(PlanosPadrao.NomeMinimo, byId.Nome);
        Assert.NotNull(byNome);
        Assert.Equal(PlanosPadrao.MinimoId, byNome.Id);
        Assert.Null(missing);
    }
}
