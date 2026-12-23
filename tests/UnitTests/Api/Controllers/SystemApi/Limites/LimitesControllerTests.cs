using Api.Controllers.SystemApi.Limites;
using Api.Presenters;
using Application.UseCases.Assinatura.Queries.ObterLimitesPorUserId;
using Application.UseCases.Assinatura.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTests.Api.Controllers.SystemApi.Limites;

public sealed class LimitesControllerTests
{
    [Fact]
    public async Task Get_QuandoExiste_RetornaOk()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<ObterLimitesPorUserIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LimitesResponse
            {
                UserId = userId,
                PlanoId = Guid.NewGuid(),
                Plano = "minimo",
                MaxUploadMbMes = 2048,
                MaxVideoMb = 500,
                MaxZipsRetidosMb = 1024,
                MaxRetencaoDias = 7,
                ClassePrioridade = 2
            });

        var controller = new LimitesController(mediator.Object, new LimitesPresenter());

        // Act
        var result = await controller.Get(userId, CancellationToken.None);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Get_QuandoNaoExiste_RetornaNotFound()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<ObterLimitesPorUserIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((LimitesResponse?)null);

        var controller = new LimitesController(mediator.Object, new LimitesPresenter());

        // Act
        var result = await controller.Get(Guid.NewGuid(), CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}
