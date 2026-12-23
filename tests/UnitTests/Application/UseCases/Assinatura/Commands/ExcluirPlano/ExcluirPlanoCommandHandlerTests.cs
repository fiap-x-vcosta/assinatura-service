using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Commands.ExcluirPlano;
using Domain.Exceptions;
using Moq;
using PlanoEntity = Domain.Entities.Plano;

namespace UnitTests.Application.UseCases.Assinatura.Commands.ExcluirPlano;

public sealed class ExcluirPlanoCommandHandlerTests
{
    [Fact]
    public async Task Handle_SemAssinantes_Exclui()
    {
        // Arrange
        var plano = PlanoEntity.Criar("enterprise", 100, 50, 80, 10, 3);
        var planos = new Mock<IPlanoGateway>();
        var assinaturas = new Mock<IAssinaturaGateway>();
        planos.Setup(g => g.GetByNomeAsync("enterprise", It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);
        assinaturas.Setup(g => g.ExistePorPlanoAsync(plano.Nome, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        planos.Setup(g => g.TryDeleteAsync(plano.Nome, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new ExcluirPlanoCommandHandler(planos.Object, assinaturas.Object);

        // Act
        await handler.Handle(new ExcluirPlanoCommand { Nome = "enterprise" }, CancellationToken.None);

        // Assert
        planos.Verify(g => g.TryDeleteAsync(plano.Nome, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_QuandoNaoExiste_Lanca()
    {
        // Arrange
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.GetByNomeAsync("inexistente", It.IsAny<CancellationToken>()))
            .ReturnsAsync((PlanoEntity?)null);

        var handler = new ExcluirPlanoCommandHandler(planos.Object, Mock.Of<IAssinaturaGateway>());

        // Act / Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() =>
            handler.Handle(new ExcluirPlanoCommand { Nome = "inexistente" }, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ComAssinantes_Lanca()
    {
        // Arrange
        var plano = PlanoEntity.Criar("enterprise", 100, 50, 80, 10, 3);
        var planos = new Mock<IPlanoGateway>();
        var assinaturas = new Mock<IAssinaturaGateway>();
        planos.Setup(g => g.GetByNomeAsync("enterprise", It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);
        assinaturas.Setup(g => g.ExistePorPlanoAsync(plano.Nome, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new ExcluirPlanoCommandHandler(planos.Object, assinaturas.Object);

        // Act / Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            handler.Handle(new ExcluirPlanoCommand { Nome = "enterprise" }, CancellationToken.None));
        planos.Verify(g => g.TryDeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_QuandoDeleteFalha_Lanca()
    {
        // Arrange
        var plano = PlanoEntity.Criar("enterprise", 100, 50, 80, 10, 3);
        var planos = new Mock<IPlanoGateway>();
        var assinaturas = new Mock<IAssinaturaGateway>();
        planos.Setup(g => g.GetByNomeAsync("enterprise", It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);
        assinaturas.Setup(g => g.ExistePorPlanoAsync(plano.Nome, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        planos.Setup(g => g.TryDeleteAsync(plano.Nome, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = new ExcluirPlanoCommandHandler(planos.Object, assinaturas.Object);

        // Act / Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() =>
            handler.Handle(new ExcluirPlanoCommand { Nome = "enterprise" }, CancellationToken.None));
    }
}
