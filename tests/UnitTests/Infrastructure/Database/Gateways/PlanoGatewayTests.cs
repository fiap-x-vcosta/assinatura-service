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
    public async Task GetByNome_RetornaSeed()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new PlanoGateway(db);

        // Act
        var byNome = await gateway.GetByNomeAsync("  MINIMO  ", CancellationToken.None);
        var missing = await gateway.GetByNomeAsync("inexistente", CancellationToken.None);

        // Assert
        Assert.NotNull(byNome);
        Assert.Equal(PlanosPadrao.NomeMinimo, byNome.Nome);
        Assert.Equal(500, byNome.MaxVideoMb);
        Assert.Null(missing);
    }
}
