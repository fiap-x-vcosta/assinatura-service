using Domain;
using Infrastructure.Database;
using IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace IntegrationTests.Database;

[Collection(nameof(IntegrationFixture))]
public sealed class HistoricoVigenciaMigrationTests(CustomWebApplicationFactory factory)
{
    private const string MigrationAnterior = "20261223041252_PlanoNomeComoPk";

    [Fact]
    public async Task Migrate_ComAssinaturaExistente_PreencheVigenciasDesdeACriacao()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var criadaEm = new DateTime(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc);
        await using var db = CreateDbIsolado();
        await db.GetService<IMigrator>().MigrateAsync(MigrationAnterior);
        await db.Database.ExecuteSqlAsync(
            $"""
             INSERT INTO assinaturas ("UserId", "Plano", "CriadaEm", "AtualizadaEm")
             VALUES ({userId}, {PlanosPadrao.NomePadrao}, {criadaEm}, {criadaEm.AddDays(20)})
             """);

        // Act
        await db.Database.MigrateAsync();

        // Assert
        var assinatura = await db.AssinaturaVigencias.SingleAsync();
        Assert.Equal(userId, assinatura.UserId);
        Assert.Equal(PlanosPadrao.NomePadrao, assinatura.Plano);
        Assert.Equal(criadaEm, assinatura.Desde);

        var planos = await db.PlanoVigencias.ToListAsync();
        Assert.Equal(3, planos.Count);
        Assert.All(planos, p => Assert.Equal(criadaEm, p.Desde));
        Assert.Contains(planos, p => p is { Plano: PlanosPadrao.NomeMinimo, MaxUploadMbMes: 2048 });
    }

    private AppDbContext CreateDbIsolado()
    {
        using var scope = factory.Services.CreateScope();
        var principal = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var connectionString = new NpgsqlConnectionStringBuilder(principal.Database.GetConnectionString())
        {
            Database = $"migration_{Guid.NewGuid():N}",
            Password = "postgres"
        };

        return new AppDbContext(
            new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(connectionString.ConnectionString).Options);
    }
}
