using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Responses;
using MediatR;

namespace Application.UseCases.Assinatura.Queries.ObterPlanoPorNome;

public sealed class ObterPlanoPorNomeQueryHandler(IPlanoGateway planoGateway)
    : IRequestHandler<ObterPlanoPorNomeQuery, PlanoResponse?>
{
    public async Task<PlanoResponse?> Handle(
        ObterPlanoPorNomeQuery request,
        CancellationToken cancellationToken)
    {
        var plano = await planoGateway.GetByNomeAsync(request.Nome, cancellationToken);
        return plano is null ? null : PlanoDoCatalogo.From(plano);
    }
}
