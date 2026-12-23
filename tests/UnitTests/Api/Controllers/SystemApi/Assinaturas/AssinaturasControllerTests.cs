using Api.Controllers.SystemApi.Assinaturas;
using Api.Presenters;
using Application.UseCases.Assinatura.Commands.CriarAssinatura;
using Application.UseCases.Assinatura.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTests.Api.Controllers.SystemApi.Assinaturas;

public sealed class AssinaturasControllerTests
{
    private static LimitesResponse Limites(Guid userId) =>
        new()
        {
            UserId = userId,
            PlanoId = Guid.NewGuid(),
            Plano = "minimo",
            MaxUploadMbMes = 2048,
            MaxVideoMb = 500,
            MaxZipsRetidosMb = 1024,
            MaxRetencaoDias = 7,
            ClassePrioridade = 2
        };

    [Fact]
    public async Task Criar_QuandoNova_Retorna201()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<CriarAssinaturaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CriarAssinaturaResult { Limites = Limites(userId), Criada = true });

        var controller = new AssinaturasController(mediator.Object, new LimitesPresenter());

        // Act
        var result = await controller.Criar(
            new CriarAssinaturaRequest { UserId = userId },
            CancellationToken.None);

        // Assert
        var created = Assert.IsType<ObjectResult>(result);
        Assert.Equal(201, created.StatusCode);
    }

    [Fact]
    public async Task Criar_QuandoJaExiste_Retorna200()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<CriarAssinaturaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CriarAssinaturaResult { Limites = Limites(userId), Criada = false });

        var controller = new AssinaturasController(mediator.Object, new LimitesPresenter());

        // Act
        var result = await controller.Criar(
            new CriarAssinaturaRequest { UserId = userId },
            CancellationToken.None);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }
}
