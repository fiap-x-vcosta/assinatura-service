using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Responses;
using Domain.Exceptions;
using MediatR;

namespace Application.UseCases.Assinatura.Commands.AtualizarPlano;

public sealed class AtualizarPlanoCommandHandler(IPlanoGateway planoGateway)
    : IRequestHandler<AtualizarPlanoCommand, PlanoResponse>
{
    public async Task<PlanoResponse> Handle(
        AtualizarPlanoCommand request,
        CancellationToken cancellationToken)
    {
        var plano = await planoGateway.GetByNomeAsync(request.Nome, cancellationToken)
            ?? throw new DomainNotFoundException("Plano não encontrado.");

        plano.AtualizarLimites(
            request.MaxUploadMbMes,
            request.MaxVideoMb,
            request.MaxZipsRetidosMb,
            request.MaxRetencaoDias,
            request.ClassePrioridade);

        await planoGateway.UpdateAsync(plano, cancellationToken);
        return PlanoDoCatalogo.From(plano);
    }
}
