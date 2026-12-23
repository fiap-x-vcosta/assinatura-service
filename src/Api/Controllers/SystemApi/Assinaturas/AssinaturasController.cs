using Api.Presenters;
using Application.UseCases.Assinatura.Commands.CriarAssinatura;
using BuildingBlocks.Http.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.SystemApi.Assinaturas;

[ApiController]
[AllowAnonymous]
[ServiceKeyAuthorize]
[Route("system/assinatura/assinaturas")]
public sealed class AssinaturasController(IMediator mediator, LimitesPresenter presenter) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] CriarAssinaturaRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CriarAssinaturaCommand { UserId = request.UserId },
            cancellationToken);

        var body = presenter.Present(result.Limites);
        return result.Criada
            ? StatusCode(StatusCodes.Status201Created, body)
            : Ok(body);
    }
}
