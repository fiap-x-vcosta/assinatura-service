using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Queries.ObterPlanoPorNome;
using Domain;
using Moq;
using PlanoEntity = Domain.Entities.Plano;

namespace UnitTests.Application.UseCases.Assinatura.Queries.ObterPlanoPorNome;

public sealed class ObterPlanoPorNomeQueryHandlerTests
{
    [Fact]
    public async Task Handle_QuandoExiste_RetornaPlano()
    {
        // Arrange
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.GetByNomeAsync("minimo", It.IsAny<CancellationToken>()))
            .ReturnsAsync(PlanoEntity.Criar(PlanosPadrao.NomeMinimo, 2048, 500, 1024, 7, 2));

        var handler = new ObterPlanoPorNomeQueryHandler(planos.Object);

        // Act
        var result = await handler.Handle(
            new ObterPlanoPorNomeQuery { Nome = "minimo" },
            CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(PlanosPadrao.NomeMinimo, result.Nome);
        Assert.Equal(2, result.ClassePrioridade);
    }

    [Fact]
    public async Task Handle_QuandoNaoExiste_RetornaNulo()
    {
        // Arrange
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.GetByNomeAsync("inexistente", It.IsAny<CancellationToken>()))
            .ReturnsAsync((PlanoEntity?)null);

        var handler = new ObterPlanoPorNomeQueryHandler(planos.Object);

        // Act
        var result = await handler.Handle(
            new ObterPlanoPorNomeQuery { Nome = "inexistente" },
            CancellationToken.None);

        // Assert
        Assert.Null(result);
    }
}
