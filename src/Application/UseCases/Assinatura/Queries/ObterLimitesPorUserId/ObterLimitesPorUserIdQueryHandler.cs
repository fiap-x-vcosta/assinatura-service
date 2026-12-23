using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Responses;
using Domain.Exceptions;
using MediatR;

namespace Application.UseCases.Assinatura.Queries.ObterLimitesPorUserId;

public sealed class ObterLimitesPorUserIdQueryHandler(
    IAssinaturaGateway assinaturaGateway,
    IPlanoGateway planoGateway) : IRequestHandler<ObterLimitesPorUserIdQuery, LimitesResponse?>
{
    public async Task<LimitesResponse?> Handle(
        ObterLimitesPorUserIdQuery request,
        CancellationToken cancellationToken)
    {
        var assinatura = await assinaturaGateway.GetByUserIdAsync(request.UserId, cancellationToken);
        if (assinatura is null)
        {
            return null;
        }

        var plano = await planoGateway.GetByIdAsync(assinatura.PlanoId, cancellationToken)
            ?? throw new DomainNotFoundException("Plano da assinatura não encontrado.");

        return LimitesDoPlano.From(assinatura, plano);
    }
}
