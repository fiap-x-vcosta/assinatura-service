using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Commands.AtribuirPlano;
using Domain;
using Domain.Exceptions;
using Moq;
using AssinaturaEntity = Domain.Entities.Assinatura;
using PlanoEntity = Domain.Entities.Plano;

namespace UnitTests.Application.UseCases.Assinatura.Commands.AtribuirPlano;

public sealed class AtribuirPlanoCommandHandlerTests
{
    private static PlanoEntity PlanoPadrao() =>
        PlanoEntity.Criar(PlanosPadrao.NomePadrao, 20480, 1024, 10240, 30, 1);

    [Fact]
    public async Task Handle_SemAssinatura_CriaNoPlanoPedido()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var plano = PlanoPadrao();
        var assinaturas = new Mock<IAssinaturaGateway>();
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.GetByNomeAsync(PlanosPadrao.NomePadrao, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);
        assinaturas.Setup(g => g.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AssinaturaEntity?)null);
        assinaturas.Setup(g => g.TryAddAsync(It.IsAny<AssinaturaEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new AtribuirPlanoCommandHandler(assinaturas.Object, planos.Object);

        // Act
        var result = await handler.Handle(
            new AtribuirPlanoCommand { UserId = userId, Plano = PlanosPadrao.NomePadrao },
            CancellationToken.None);

        // Assert
        Assert.True(result.Criada);
        Assert.Equal(PlanosPadrao.NomePadrao, result.Limites.Plano);
        Assert.Equal(1024, result.Limites.MaxVideoMb);
    }

    [Fact]
    public async Task Handle_ComAssinatura_TrocaPlano()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var plano = PlanoPadrao();
        var existente = AssinaturaEntity.Criar(userId, PlanosPadrao.NomeMinimo);
        var assinaturas = new Mock<IAssinaturaGateway>();
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.GetByNomeAsync(PlanosPadrao.NomePadrao, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);
        assinaturas.Setup(g => g.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);

        var handler = new AtribuirPlanoCommandHandler(assinaturas.Object, planos.Object);

        // Act
        var result = await handler.Handle(
            new AtribuirPlanoCommand { UserId = userId, Plano = PlanosPadrao.NomePadrao },
            CancellationToken.None);

        // Assert
        Assert.False(result.Criada);
        Assert.Equal(PlanosPadrao.NomePadrao, result.Limites.Plano);
        assinaturas.Verify(g => g.UpdateAsync(existente, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ComUserIdVazio_Lanca()
    {
        // Arrange
        var handler = new AtribuirPlanoCommandHandler(
            Mock.Of<IAssinaturaGateway>(),
            Mock.Of<IPlanoGateway>());

        // Act / Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            handler.Handle(
                new AtribuirPlanoCommand { UserId = Guid.Empty, Plano = PlanosPadrao.NomePadrao },
                CancellationToken.None));
    }

    [Fact]
    public async Task Handle_PlanoInexistente_Lanca()
    {
        // Arrange
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.GetByNomeAsync("inexistente", It.IsAny<CancellationToken>()))
            .ReturnsAsync((PlanoEntity?)null);
        var handler = new AtribuirPlanoCommandHandler(Mock.Of<IAssinaturaGateway>(), planos.Object);

        // Act / Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() =>
            handler.Handle(
                new AtribuirPlanoCommand { UserId = Guid.NewGuid(), Plano = "inexistente" },
                CancellationToken.None));
    }

    [Fact]
    public async Task Handle_QuandoConflitoNaInsercao_AtualizaExistente()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var plano = PlanoPadrao();
        var existente = AssinaturaEntity.Criar(userId, PlanosPadrao.NomeMinimo);
        var assinaturas = new Mock<IAssinaturaGateway>();
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.GetByNomeAsync(PlanosPadrao.NomePadrao, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);
        assinaturas.SetupSequence(g => g.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AssinaturaEntity?)null)
            .ReturnsAsync(existente);
        assinaturas.Setup(g => g.TryAddAsync(It.IsAny<AssinaturaEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = new AtribuirPlanoCommandHandler(assinaturas.Object, planos.Object);

        // Act
        var result = await handler.Handle(
            new AtribuirPlanoCommand { UserId = userId, Plano = PlanosPadrao.NomePadrao },
            CancellationToken.None);

        // Assert
        Assert.False(result.Criada);
        Assert.Equal(PlanosPadrao.NomePadrao, existente.Plano);
    }

    [Fact]
    public async Task Handle_QuandoConflitoSemAssinatura_Lanca()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var plano = PlanoPadrao();
        var assinaturas = new Mock<IAssinaturaGateway>();
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.GetByNomeAsync(PlanosPadrao.NomePadrao, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);
        assinaturas.Setup(g => g.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AssinaturaEntity?)null);
        assinaturas.Setup(g => g.TryAddAsync(It.IsAny<AssinaturaEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = new AtribuirPlanoCommandHandler(assinaturas.Object, planos.Object);

        // Act / Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() =>
            handler.Handle(
                new AtribuirPlanoCommand { UserId = userId, Plano = PlanosPadrao.NomePadrao },
                CancellationToken.None));
    }
}
