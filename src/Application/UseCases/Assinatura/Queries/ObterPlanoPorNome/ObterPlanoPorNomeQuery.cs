using Application.UseCases.Assinatura.Responses;
using MediatR;

namespace Application.UseCases.Assinatura.Queries.ObterPlanoPorNome;

public sealed class ObterPlanoPorNomeQuery : IRequest<PlanoResponse?>
{
    public required string Nome { get; init; }
}
