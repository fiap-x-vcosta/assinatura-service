using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Commands.AtualizarPlano;
using Domain;
using Domain.Exceptions;
using Moq;
using PlanoEntity = Domain.Entities.Plano;

namespace UnitTests.Application.UseCases.Assinatura.Commands.AtualizarPlano;

public sealed class AtualizarPlanoCommandHandlerTests
{
    [Fact]
    public async Task Handle_QuandoExiste_AtualizaLimites()
    {
        // Arrange
        var plano = PlanoEntity.Criar(PlanosPadrao.NomeMinimo, 2048, 500, 1024, 7, 2);
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.GetByNomeAsync(PlanosPadrao.NomeMinimo, It.IsAny<CancellationToken>()))
            .ReturnsAsync(plano);

        var handler = new AtualizarPlanoCommandHandler(planos.Object);

        // Act
        var result = await handler.Handle(
            new AtualizarPlanoCommand
            {
                Nome = PlanosPadrao.NomeMinimo,
                MaxUploadMbMes = 3000,
                MaxVideoMb = 600,
                MaxZipsRetidosMb = 1500,
                MaxRetencaoDias = 8,
                ClassePrioridade = 1
            },
            CancellationToken.None);

        // Assert
        Assert.Equal(3000, result.MaxUploadMbMes);
        Assert.Equal(600, result.MaxVideoMb);
        Assert.Equal(1, result.ClassePrioridade);
        planos.Verify(g => g.UpdateAsync(plano, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_QuandoNaoExiste_Lanca()
    {
        // Arrange
        var planos = new Mock<IPlanoGateway>();
        planos.Setup(g => g.GetByNomeAsync("inexistente", It.IsAny<CancellationToken>()))
            .ReturnsAsync((PlanoEntity?)null);

        var handler = new AtualizarPlanoCommandHandler(planos.Object);

        // Act / Assert
        await Assert.ThrowsAsync<DomainNotFoundException>(() =>
            handler.Handle(
                new AtualizarPlanoCommand
                {
                    Nome = "inexistente",
                    MaxUploadMbMes = 1,
                    MaxVideoMb = 1,
                    MaxZipsRetidosMb = 1,
                    MaxRetencaoDias = 1,
                    ClassePrioridade = 0
                },
                CancellationToken.None));
    }
}
