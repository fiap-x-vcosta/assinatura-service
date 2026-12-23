using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Queries.ObterLimitesPorUserId;
using Domain;
using Domain.Exceptions;
using Moq;
using AssinaturaEntity = Domain.Entities.Assinatura;
using PlanoEntity = Domain.Entities.Plano;

namespace UnitTests.Application.UseCases.Assinatura.Queries.ObterLimitesPorUserId;

public sealed class ObterLimitesPorUserIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_QuandoExiste_RetornaLimitesDoPlano()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var plano = PlanoEntity.Criar(PlanosPadrao.NomeMaximo, 1048576, 1024, 524288, 365, 0);
        var assinatura = AssinaturaEntity.Criar(userId, plano.Nome);
        var assinaturas = new Mock<IAssinaturaGateway>();
        var planos = new Mock<IPlanoGateway>();

        assinaturas.Setup(g => g.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(assinatura);
        planos.Setup(g => g.GetByNomeAsync(plano.Nome, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);

        var handler = new ObterLimitesPorUserIdQueryHandler(assinaturas.Object, planos.Object);

        // Act
        var limites = await handler.Handle(
            new ObterLimitesPorUserIdQuery { UserId = userId },
            CancellationToken.None);

        // Assert
        Assert.NotNull(limites);
        Assert.Equal(userId, limites.UserId);
        Assert.Equal(PlanosPadrao.NomeMaximo, limites.Plano);
        Assert.Equal(0, limites.ClassePrioridade);
        Assert.Equal(1024, limites.MaxVideoMb);
    }

    [Fact]
    public async Task Handle_QuandoNaoExiste_RetornaNull()
    {
        // Arrange
        var assinaturas = new Mock<IAssinaturaGateway>();
        assinaturas.Setup(g => g.GetByUserIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AssinaturaEntity?)null);

        var handler = new ObterLimitesPorUserIdQueryHandler(
            assinaturas.Object,
            Mock.Of<IPlanoGateway>());

        // Act
        var limites = await handler.Handle(
            new ObterLimitesPorUserIdQuery { UserId = Guid.NewGuid() },
            CancellationToken.None);

        // Assert
        Assert.Null(limites);
    }

    [Fact]
    public async Task Handle_QuandoPlanoAusente_Lanca()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var assinatura = AssinaturaEntity.Criar(userId, "inexistente");
        var assinaturas = new Mock<IAssinaturaGateway>();
        var planos = new Mock<IPlanoGateway>();
        assinaturas.Setup(g => g.GetByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(assinatura);
        planos.Setup(g => g.GetByNomeAsync(assinatura.Plano, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PlanoEntity?)null);

        var handler = new ObterLimitesPorUserIdQueryHandler(assinaturas.Object, planos.Object);

        // Act / Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() =>
            handler.Handle(new ObterLimitesPorUserIdQuery { UserId = userId }, CancellationToken.None));
    }
}
