using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Responses;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;

namespace Application.UseCases.Assinatura.Commands.CriarPlano;

public sealed class CriarPlanoCommandHandler(IPlanoGateway planoGateway)
    : IRequestHandler<CriarPlanoCommand, PlanoResponse>
{
    public async Task<PlanoResponse> Handle(CriarPlanoCommand request, CancellationToken cancellationToken)
    {
        var plano = Plano.Criar(
            request.Nome,
            request.MaxUploadMbMes,
            request.MaxVideoMb,
            request.MaxZipsRetidosMb,
            request.MaxRetencaoDias,
            request.ClassePrioridade);

        var criado = await planoGateway.TryAddAsync(plano, cancellationToken);
        if (!criado)
        {
            throw new BusinessRuleException("Já existe um plano com este nome.");
        }

        return PlanoDoCatalogo.From(plano);
    }
}
