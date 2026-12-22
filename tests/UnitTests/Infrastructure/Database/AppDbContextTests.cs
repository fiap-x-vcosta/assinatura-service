using Domain;
using Domain.Entities;
using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace UnitTests.Infrastructure.Database;

public sealed class AppDbContextTests
{
    [Fact]
    public void Model_ConfiguraPlanosVersoesEAssinaturas()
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
        Assert.NotNull(db.Model.FindEntityType(typeof(PlanoVersao)));
        Assert.NotNull(db.Model.FindEntityType(typeof(Assinatura)));
        Assert.Equal(3, db.Planos.Count());
        Assert.Equal(3, db.PlanoVersoes.Count());
        Assert.Contains(db.Planos, p => p.Nome == PlanosPadrao.NomeMinimo);
        Assert.Contains(db.PlanoVersoes, v => v.Id == PlanosPadrao.MaximoVersaoId && v.ClassePrioridade == 0);
    }
}
