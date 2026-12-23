using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Responses;
using MediatR;

namespace Application.UseCases.Assinatura.Queries.ListarPlanos;

public sealed class ListarPlanosQueryHandler(IPlanoGateway planoGateway)
    : IRequestHandler<ListarPlanosQuery, IReadOnlyList<PlanoResponse>>
{
    public async Task<IReadOnlyList<PlanoResponse>> Handle(
        ListarPlanosQuery request,
        CancellationToken cancellationToken)
    {
        var planos = await planoGateway.ListAsync(cancellationToken);
        return planos.Select(PlanoDoCatalogo.From).ToList();
    }
}
