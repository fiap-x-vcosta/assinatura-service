using Domain;
using Domain.Entities;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace UnitTests.Infrastructure.Database;

public sealed class AppDbContextTests
{
    [Fact]
    public void Model_ConfiguraPlanosEAssinaturas()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        // Act
        using var db = new AppDbContext(options);
        db.Database.EnsureCreated();

        // Assert
        Assert.NotNull(db.Model.FindEntityType(typeof(Plano)));
        Assert.NotNull(db.Model.FindEntityType(typeof(Assinatura)));
        Assert.Equal(3, db.Planos.Count());
        Assert.Contains(db.Planos, p => p.Nome == PlanosPadrao.NomeMinimo && p.MaxVideoMb == 500);
        Assert.Contains(db.Planos, p => p.Nome == PlanosPadrao.NomeMaximo && p.ClassePrioridade == 0);
    }
}
