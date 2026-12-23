using Api.Controllers.SystemApi.Planos;
using Api.Presenters;
using Application.UseCases.Assinatura.Commands.AtualizarPlano;
using Application.UseCases.Assinatura.Commands.CriarPlano;
using Application.UseCases.Assinatura.Commands.ExcluirPlano;
using Application.UseCases.Assinatura.Queries.ListarPlanos;
using Application.UseCases.Assinatura.Queries.ObterPlanoPorNome;
using Application.UseCases.Assinatura.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTests.Api.Controllers.SystemApi.Planos;

public sealed class PlanosControllerTests
{
    private static PlanoResponse Plano() =>
        new()
        {
            Nome = "enterprise",
            MaxUploadMbMes = 100,
            MaxVideoMb = 50,
            MaxZipsRetidosMb = 80,
            MaxRetencaoDias = 10,
            ClassePrioridade = 3
        };

    [Fact]
    public async Task Listar_RetornaOk()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<ListarPlanosQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([Plano()]);
        var controller = new PlanosController(mediator.Object, new PlanoPresenter());

        // Act
        var result = await controller.Listar(CancellationToken.None);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Obter_QuandoExiste_RetornaOk()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<ObterPlanoPorNomeQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Plano());
        var controller = new PlanosController(mediator.Object, new PlanoPresenter());

        // Act
        var result = await controller.Obter("enterprise", CancellationToken.None);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Obter_QuandoNaoExiste_RetornaNotFound()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<ObterPlanoPorNomeQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PlanoResponse?)null);
        var controller = new PlanosController(mediator.Object, new PlanoPresenter());

        // Act
        var result = await controller.Obter("inexistente", CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Criar_Retorna201()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<CriarPlanoCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Plano());
        var controller = new PlanosController(mediator.Object, new PlanoPresenter());

        // Act
        var result = await controller.Criar(
            new CriarPlanoRequest
            {
                Nome = "enterprise",
                MaxUploadMbMes = 100,
                MaxVideoMb = 50,
                MaxZipsRetidosMb = 80,
                MaxRetencaoDias = 10,
                ClassePrioridade = 3
            },
            CancellationToken.None);

        // Assert
        var created = Assert.IsType<ObjectResult>(result);
        Assert.Equal(201, created.StatusCode);
    }

    [Fact]
    public async Task Atualizar_RetornaOk()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<AtualizarPlanoCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Plano());
        var controller = new PlanosController(mediator.Object, new PlanoPresenter());

        // Act
        var result = await controller.Atualizar(
            "enterprise",
            new AtualizarPlanoRequest
            {
                MaxUploadMbMes = 100,
                MaxVideoMb = 50,
                MaxZipsRetidosMb = 80,
                MaxRetencaoDias = 10,
                ClassePrioridade = 3
            },
            CancellationToken.None);

        // Assert
        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task Excluir_RetornaNoContent()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        mediator.Setup(m => m.Send(It.IsAny<ExcluirPlanoCommand>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var controller = new PlanosController(mediator.Object, new PlanoPresenter());

        // Act
        var result = await controller.Excluir("enterprise", CancellationToken.None);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }
}
