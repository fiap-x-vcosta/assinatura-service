using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Queries.ListarPlanos;
using Domain;
using Moq;
using PlanoEntity = Domain.Entities.Plano;

namespace UnitTests.Application.UseCases.Assinatura.Queries.ListarPlanos;

public sealed class ListarPlanosQueryHandlerTests
{
    [Fact]
    public async Task Handle_RetornaPlanosMapeados()
    {
        // Arrange
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.ListAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                PlanoEntity.Criar(PlanosPadrao.NomeMinimo, 2048, 500, 1024, 7, 2)
            ]);

        var handler = new ListarPlanosQueryHandler(planos.Object);

        // Act
        var result = await handler.Handle(new ListarPlanosQuery(), CancellationToken.None);

        // Assert
        var plano = Assert.Single(result);
        Assert.Equal(PlanosPadrao.NomeMinimo, plano.Nome);
        Assert.Equal(500, plano.MaxVideoMb);
    }
}
