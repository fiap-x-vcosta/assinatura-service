using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Commands.CriarAssinatura;
using Domain;
using Domain.Exceptions;
using Moq;
using AssinaturaEntity = Domain.Entities.Assinatura;
using PlanoEntity = Domain.Entities.Plano;

namespace UnitTests.Application.UseCases.Assinatura.Commands.CriarAssinatura;

public sealed class CriarAssinaturaCommandHandlerTests
{
    private static PlanoEntity PlanoMinimo() =>
        PlanoEntity.Criar(PlanosPadrao.NomeMinimo, 2048, 500, 1024, 7, 2);

    [Fact]
    public async Task Handle_QuandoNaoExiste_CriaNoMinimo()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var plano = PlanoMinimo();
        var assinaturas = new Mock<IAssinaturaGateway>();
        var planos = new Mock<IPlanoGateway>();

        assinaturas.Setup(g => g.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AssinaturaEntity?)null);
        planos.Setup(g => g.GetByNomeAsync(PlanosPadrao.NomeMinimo, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);
        assinaturas.Setup(g => g.TryAddAsync(It.IsAny<AssinaturaEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new CriarAssinaturaCommandHandler(assinaturas.Object, planos.Object);

        // Act
        var result = await handler.Handle(
            new CriarAssinaturaCommand { UserId = userId },
            CancellationToken.None);

        // Assert
        Assert.True(result.Criada);
        Assert.Equal(userId, result.Limites.UserId);
        Assert.Equal(plano.Id, result.Limites.PlanoId);
        Assert.Equal(PlanosPadrao.NomeMinimo, result.Limites.Plano);
        Assert.Equal(500, result.Limites.MaxVideoMb);
        Assert.Equal(2, result.Limites.ClassePrioridade);
    }

    [Fact]
    public async Task Handle_QuandoJaExiste_RetornaIdempotente()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var plano = PlanoMinimo();
        var existente = AssinaturaEntity.Criar(userId, plano.Id);
        var assinaturas = new Mock<IAssinaturaGateway>();
        var planos = new Mock<IPlanoGateway>();

        assinaturas.Setup(g => g.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);
        planos.Setup(g => g.GetByIdAsync(plano.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);

        var handler = new CriarAssinaturaCommandHandler(assinaturas.Object, planos.Object);

        // Act
        var result = await handler.Handle(
            new CriarAssinaturaCommand { UserId = userId },
            CancellationToken.None);

        // Assert
        Assert.False(result.Criada);
        Assert.Equal(userId, result.Limites.UserId);
        assinaturas.Verify(
            g => g.TryAddAsync(It.IsAny<AssinaturaEntity>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_QuandoConflitoNaInsercao_RetornaExistente()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var plano = PlanoMinimo();
        var existente = AssinaturaEntity.Criar(userId, plano.Id);
        var assinaturas = new Mock<IAssinaturaGateway>();
        var planos = new Mock<IPlanoGateway>();

        assinaturas.SetupSequence(g => g.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AssinaturaEntity?)null)
            .ReturnsAsync(existente);
        planos.Setup(g => g.GetByNomeAsync(PlanosPadrao.NomeMinimo, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);
        planos.Setup(g => g.GetByIdAsync(plano.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);
        assinaturas.Setup(g => g.TryAddAsync(It.IsAny<AssinaturaEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = new CriarAssinaturaCommandHandler(assinaturas.Object, planos.Object);

        // Act
        var result = await handler.Handle(
            new CriarAssinaturaCommand { UserId = userId },
            CancellationToken.None);

        // Assert
        Assert.False(result.Criada);
        Assert.Equal(userId, result.Limites.UserId);
    }

    [Fact]
    public async Task Handle_ComUserIdVazio_Lanca()
    {
        // Arrange
        var handler = new CriarAssinaturaCommandHandler(
            Mock.Of<IAssinaturaGateway>(),
            Mock.Of<IPlanoGateway>());

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            handler.Handle(new CriarAssinaturaCommand { UserId = Guid.Empty }, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_SemPlanoMinimo_Lanca()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var assinaturas = new Mock<IAssinaturaGateway>();
        var planos = new Mock<IPlanoGateway>();
        assinaturas.Setup(g => g.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AssinaturaEntity?)null);
        planos.Setup(g => g.GetByNomeAsync(PlanosPadrao.NomeMinimo, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PlanoEntity?)null);

        var handler = new CriarAssinaturaCommandHandler(assinaturas.Object, planos.Object);

        // Act / Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() =>
            handler.Handle(new CriarAssinaturaCommand { UserId = userId }, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_QuandoJaExisteSemPlano_Lanca()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var existente = AssinaturaEntity.Criar(userId, Guid.NewGuid());
        var assinaturas = new Mock<IAssinaturaGateway>();
        var planos = new Mock<IPlanoGateway>();
        assinaturas.Setup(g => g.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);
        planos.Setup(g => g.GetByIdAsync(existente.PlanoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PlanoEntity?)null);

        var handler = new CriarAssinaturaCommandHandler(assinaturas.Object, planos.Object);

        // Act / Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() =>
            handler.Handle(new CriarAssinaturaCommand { UserId = userId }, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_QuandoConflitoSemAssinatura_Lanca()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var plano = PlanoMinimo();
        var assinaturas = new Mock<IAssinaturaGateway>();
        var planos = new Mock<IPlanoGateway>();

        assinaturas.Setup(g => g.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AssinaturaEntity?)null);
        planos.Setup(g => g.GetByNomeAsync(PlanosPadrao.NomeMinimo, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);
        assinaturas.Setup(g => g.TryAddAsync(It.IsAny<AssinaturaEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = new CriarAssinaturaCommandHandler(assinaturas.Object, planos.Object);

        // Act / Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() =>
            handler.Handle(new CriarAssinaturaCommand { UserId = userId }, CancellationToken.None));
    }
}
