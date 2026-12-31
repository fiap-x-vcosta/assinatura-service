using Api.Controllers.SystemApi.Historico;
using Api.Presenters;
using Api.ViewModels;
using Application.UseCases.Assinatura.Queries.ObterHistoricoPorUserId;
using Application.UseCases.Assinatura.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace UnitTests.Api.Controllers.SystemApi.Historico;

public sealed class HistoricoControllerTests
{
    [Fact]
    public async Task Get_QuandoExiste_RetornaOkComMesFormatado()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(
                It.Is<ObterHistoricoPorUserIdQuery>(q => q.UserId == userId && q.Meses == 2),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HistoricoResponse
            {
                UserId = userId,
                Meses =
                [
                    new HistoricoMesResponse
                    {
                        Mes = new DateOnly(2026, 3, 1),
                        Plano = "minimo",
                        MaxUploadMbMes = 2048
                    }
                ]
            });
        var controller = new HistoricoController(mediator.Object, new HistoricoPresenter());

        // Act
        var result = await controller.Get(userId, CancellationToken.None, 2);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var body = Assert.IsType<HistoricoViewModel>(ok.Value);
        var mes = Assert.Single(body.Meses);
        Assert.Equal(userId, body.UserId);
        Assert.Equal("2026-03", mes.Mes);
        Assert.Equal("minimo", mes.Plano);
        Assert.Equal(2048, mes.MaxUploadMbMes);
    }

    [Fact]
    public async Task Get_QuandoNaoExiste_RetornaNotFound()
    {
        // Arrange
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<ObterHistoricoPorUserIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((HistoricoResponse?)null);
        var controller = new HistoricoController(mediator.Object, new HistoricoPresenter());

        // Act
        var result = await controller.Get(Guid.NewGuid(), CancellationToken.None);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}
