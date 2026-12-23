using Api.Presenters;
using Application.UseCases.Assinatura.Commands.AtualizarPlano;
using Application.UseCases.Assinatura.Commands.CriarPlano;
using Application.UseCases.Assinatura.Commands.ExcluirPlano;
using Application.UseCases.Assinatura.Queries.ListarPlanos;
using Application.UseCases.Assinatura.Queries.ObterPlanoPorNome;
using BuildingBlocks.Http.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.SystemApi.Planos;

[ApiController]
[AllowAnonymous]
[ServiceKeyAuthorize]
[Route("system/assinatura/planos")]
public sealed class PlanosController(IMediator mediator, PlanoPresenter presenter) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var planos = await mediator.Send(new ListarPlanosQuery(), cancellationToken);
        return Ok(presenter.Present(planos));
    }

    [HttpGet("{nome}")]
    public async Task<IActionResult> Obter(string nome, CancellationToken cancellationToken)
    {
        var plano = await mediator.Send(
            new ObterPlanoPorNomeQuery { Nome = nome },
            cancellationToken);

        if (plano is null)
        {
            return NotFound();
        }

        return Ok(presenter.Present(plano));
    }

    [HttpPost]
    public async Task<IActionResult> Criar(
        [FromBody] CriarPlanoRequest request,
        CancellationToken cancellationToken)
    {
        var plano = await mediator.Send(
            new CriarPlanoCommand
            {
                Nome = request.Nome,
                MaxUploadMbMes = request.MaxUploadMbMes,
                MaxVideoMb = request.MaxVideoMb,
                MaxZipsRetidosMb = request.MaxZipsRetidosMb,
                MaxRetencaoDias = request.MaxRetencaoDias,
                ClassePrioridade = request.ClassePrioridade
            },
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, presenter.Present(plano));
    }

    [HttpPut("{nome}")]
    public async Task<IActionResult> Atualizar(
        string nome,
        [FromBody] AtualizarPlanoRequest request,
        CancellationToken cancellationToken)
    {
        var plano = await mediator.Send(
            new AtualizarPlanoCommand
            {
                Nome = nome,
                MaxUploadMbMes = request.MaxUploadMbMes,
                MaxVideoMb = request.MaxVideoMb,
                MaxZipsRetidosMb = request.MaxZipsRetidosMb,
                MaxRetencaoDias = request.MaxRetencaoDias,
                ClassePrioridade = request.ClassePrioridade
            },
            cancellationToken);

        return Ok(presenter.Present(plano));
    }

    [HttpDelete("{nome}")]
    public async Task<IActionResult> Excluir(string nome, CancellationToken cancellationToken)
    {
        await mediator.Send(new ExcluirPlanoCommand { Nome = nome }, cancellationToken);
        return NoContent();
    }
}
