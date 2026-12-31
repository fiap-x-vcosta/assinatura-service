using Api.Presenters;
using Application.UseCases.Assinatura.Queries.ObterHistoricoPorUserId;
using BuildingBlocks.Http.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.SystemApi.Historico;

[ApiController]
[AllowAnonymous]
[ServiceKeyAuthorize]
[Route("system/assinatura/historico")]
public sealed class HistoricoController(IMediator mediator, HistoricoPresenter presenter) : ControllerBase
{
    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> Get(
        Guid userId,
        CancellationToken cancellationToken,
        [FromQuery] int meses = ObterHistoricoPorUserIdQuery.MesesMaximo)
    {
        var historico = await mediator.Send(
            new ObterHistoricoPorUserIdQuery { UserId = userId, Meses = meses },
            cancellationToken);

        if (historico is null)
        {
            return NotFound();
        }

        return Ok(presenter.Present(historico));
    }
}
