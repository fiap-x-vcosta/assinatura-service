using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Commands.CriarPlano;
using Domain.Exceptions;
using Moq;
using PlanoEntity = Domain.Entities.Plano;

namespace UnitTests.Application.UseCases.Assinatura.Commands.CriarPlano;

public sealed class CriarPlanoCommandHandlerTests
{
    private static CriarPlanoCommand Command(string nome = "enterprise") =>
        new()
        {
            Nome = nome,
            MaxUploadMbMes = 100,
            MaxVideoMb = 50,
            MaxZipsRetidosMb = 80,
            MaxRetencaoDias = 10,
            ClassePrioridade = 3
        };

    [Fact]
    public async Task Handle_QuandoNomeLivre_Cria()
    {
        // Arrange
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.TryAddAsync(It.IsAny<PlanoEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new CriarPlanoCommandHandler(planos.Object);

        // Act
        var result = await handler.Handle(Command("  Enterprise  "), CancellationToken.None);

        // Assert
        Assert.Equal("enterprise", result.Nome);
        Assert.Equal(50, result.MaxVideoMb);
        Assert.Equal(3, result.ClassePrioridade);
    }

    [Fact]
    public async Task Handle_QuandoNomeDuplicado_Lanca()
    {
        // Arrange
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.TryAddAsync(It.IsAny<PlanoEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var handler = new CriarPlanoCommandHandler(planos.Object);

        // Act / Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            handler.Handle(Command(), CancellationToken.None));
    }
}
