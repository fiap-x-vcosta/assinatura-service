using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Queries.ObterHistoricoPorUserId;
using Domain;
using Domain.Entities;
using Domain.Exceptions;
using Moq;
using AssinaturaEntity = Domain.Entities.Assinatura;

namespace UnitTests.Application.UseCases.Assinatura.Queries.ObterHistoricoPorUserId;

public sealed class ObterHistoricoPorUserIdQueryHandlerTests
{
    private readonly Mock<IAssinaturaGateway> _assinaturas = new();

    private readonly Mock<IHistoricoGateway> _historico = new();

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public async Task Handle_ComMesesForaDaFaixa_Lanca(int meses)
    {
        // Arrange
        var handler = CreateHandler(DateTimeOffset.UtcNow);
        var query = new ObterHistoricoPorUserIdQuery { UserId = Guid.NewGuid(), Meses = meses };

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_SemAssinatura_RetornaNull()
    {
        // Arrange
        var handler = CreateHandler(DateTimeOffset.UtcNow);

        // Act
        var historico = await handler.Handle(
            new ObterHistoricoPorUserIdQuery { UserId = Guid.NewGuid() },
            CancellationToken.None);

        // Assert
        Assert.Null(historico);
    }

    [Fact]
    public async Task Handle_AssinaturaRecente_LimitaAoMesDaCriacao()
    {
        // Arrange
        var assinatura = AssinaturaEntity.Criar(Guid.NewGuid(), PlanosPadrao.NomeMinimo);
        SetupVigencias(assinatura);
        var handler = CreateHandler(PrimeiroDiaDoMes(assinatura.CriadaEm).AddMonths(2));

        // Act
        var historico = await handler.Handle(
            new ObterHistoricoPorUserIdQuery { UserId = assinatura.UserId },
            CancellationToken.None);

        // Assert
        Assert.NotNull(historico);
        var mesDaCriacao = DateOnly.FromDateTime(PrimeiroDiaDoMes(assinatura.CriadaEm).UtcDateTime);
        Assert.Equal(
            [mesDaCriacao.AddMonths(2), mesDaCriacao.AddMonths(1), mesDaCriacao],
            historico.Meses.Select(m => m.Mes));
        Assert.All(historico.Meses, m => Assert.Equal(PlanosPadrao.NomeMinimo, m.Plano));
        Assert.All(historico.Meses, m => Assert.Equal(2048, m.MaxUploadMbMes));
    }

    [Fact]
    public async Task Handle_AssinaturaAntiga_RespeitaQuantidadeDeMeses()
    {
        // Arrange
        var assinatura = AssinaturaEntity.Criar(Guid.NewGuid(), PlanosPadrao.NomeMinimo);
        SetupVigencias(assinatura);
        var handler = CreateHandler(PrimeiroDiaDoMes(assinatura.CriadaEm).AddMonths(20));

        // Act
        var padrao = await handler.Handle(
            new ObterHistoricoPorUserIdQuery { UserId = assinatura.UserId },
            CancellationToken.None);
        var tres = await handler.Handle(
            new ObterHistoricoPorUserIdQuery { UserId = assinatura.UserId, Meses = 3 },
            CancellationToken.None);

        // Assert
        Assert.NotNull(padrao);
        Assert.NotNull(tres);
        Assert.Equal(12, padrao.Meses.Count);
        Assert.Equal(3, tres.Meses.Count);
    }

    [Fact]
    public async Task Handle_VigenciaPosteriorAoMes_UsaAPrimeira()
    {
        // Arrange
        var assinatura = AssinaturaEntity.Criar(Guid.NewGuid(), PlanosPadrao.NomeMinimo);
        SetupVigencias(assinatura, assinatura.CriadaEm.AddMonths(1));
        var handler = CreateHandler(new DateTimeOffset(assinatura.CriadaEm));

        // Act
        var historico = await handler.Handle(
            new ObterHistoricoPorUserIdQuery { UserId = assinatura.UserId },
            CancellationToken.None);

        // Assert
        Assert.NotNull(historico);
        Assert.Equal(2048, Assert.Single(historico.Meses).MaxUploadMbMes);
    }

    [Fact]
    public async Task Handle_SemVigencias_Lanca()
    {
        // Arrange
        var assinatura = AssinaturaEntity.Criar(Guid.NewGuid(), PlanosPadrao.NomeMinimo);
        _assinaturas.Setup(g => g.GetByUserIdAsync(assinatura.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(assinatura);
        _historico.Setup(g => g.ListarPorUserIdAsync(assinatura.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _historico.Setup(g => g.ListarPorPlanosAsync(
                It.IsAny<IReadOnlyCollection<string>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        var handler = CreateHandler(DateTimeOffset.UtcNow);

        // Act / Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() => handler.Handle(
            new ObterHistoricoPorUserIdQuery { UserId = assinatura.UserId },
            CancellationToken.None));
    }

    private void SetupVigencias(AssinaturaEntity assinatura, DateTime? planoDesde = null)
    {
        var plano = Plano.Criar(PlanosPadrao.NomeMinimo, 2048, 500, 1024, 7, 2);
        _assinaturas.Setup(g => g.GetByUserIdAsync(assinatura.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(assinatura);
        _historico.Setup(g => g.ListarPorUserIdAsync(assinatura.UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([AssinaturaVigencia.De(assinatura)]);
        _historico.Setup(g => g.ListarPorPlanosAsync(
                It.IsAny<IReadOnlyCollection<string>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([PlanoVigencia.De(plano, planoDesde ?? assinatura.CriadaEm)]);
    }

    private ObterHistoricoPorUserIdQueryHandler CreateHandler(DateTimeOffset agora)
    {
        var relogio = new Mock<TimeProvider>();
        relogio.Setup(t => t.GetUtcNow()).Returns(agora);
        return new ObterHistoricoPorUserIdQueryHandler(_assinaturas.Object, _historico.Object, relogio.Object);
    }

    private static DateTimeOffset PrimeiroDiaDoMes(DateTime data) =>
        new(data.Year, data.Month, 1, 0, 0, 0, TimeSpan.Zero);
}
