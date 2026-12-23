using Domain;
using Domain.Entities;
using Domain.Exceptions;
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

    [Fact]
    public async Task List_TryAdd_Update_Delete_RoundTrip()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new PlanoGateway(db);
        var plano = Plano.Criar("enterprise", 100, 50, 80, 10, 3);

        // Act
        var criado = await gateway.TryAddAsync(plano, CancellationToken.None);
        var duplicado = await gateway.TryAddAsync(
            Plano.Criar("enterprise", 100, 50, 80, 10, 3),
            CancellationToken.None);
        var lista = await gateway.ListAsync(CancellationToken.None);
        var carregado = await gateway.GetByNomeAsync("enterprise", CancellationToken.None);
        Assert.NotNull(carregado);
        carregado.AtualizarLimites(200, 60, 90, 11, 1);
        await gateway.UpdateAsync(carregado, CancellationToken.None);
        var atualizado = await gateway.GetByNomeAsync("enterprise", CancellationToken.None);
        var excluido = await gateway.TryDeleteAsync("enterprise", CancellationToken.None);
        var missingDelete = await gateway.TryDeleteAsync("enterprise", CancellationToken.None);

        // Assert
        Assert.True(criado);
        Assert.False(duplicado);
        Assert.Contains(lista, p => p.Nome == "enterprise");
        Assert.NotNull(atualizado);
        Assert.Equal(200, atualizado.MaxUploadMbMes);
        Assert.Equal(60, atualizado.MaxVideoMb);
        Assert.True(excluido);
        Assert.False(missingDelete);
    }

    [Fact]
    public async Task Update_QuandoNaoExiste_Lanca()
    {
        // Arrange
        await using var db = CreateDb();
        var gateway = new PlanoGateway(db);
        var plano = Plano.Criar("inexistente", 100, 50, 80, 10, 3);

        // Act / Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() =>
            gateway.UpdateAsync(plano, CancellationToken.None));
    }
}
