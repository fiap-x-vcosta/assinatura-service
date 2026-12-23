using Application.UseCases.Assinatura.Responses;
using MediatR;

namespace Application.UseCases.Assinatura.Queries.ObterLimitesPorUserId;

public sealed class ObterLimitesPorUserIdQuery : IRequest<LimitesResponse?>
{
    public required Guid UserId { get; init; }
}
