using Api.Presenters;
using Application.UseCases.Assinatura.Queries.ObterLimitesPorUserId;
using BuildingBlocks.Http.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.SystemApi.Limites;

[ApiController]
[AllowAnonymous]
[ServiceKeyAuthorize]
[Route("system/assinatura/limites")]
public sealed class LimitesController(IMediator mediator, LimitesPresenter presenter) : ControllerBase
{
    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> Get(Guid userId, CancellationToken cancellationToken)
    {
        var limites = await mediator.Send(
            new ObterLimitesPorUserIdQuery { UserId = userId },
            cancellationToken);

        if (limites is null)
        {
            return NotFound();
        }

        return Ok(presenter.Present(limites));
    }
}
