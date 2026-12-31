using Application.UseCases.Assinatura.Responses;
using MediatR;

namespace Application.UseCases.Assinatura.Queries.ObterHistoricoPorUserId;

public sealed class ObterHistoricoPorUserIdQuery : IRequest<HistoricoResponse?>
{
    public const int MesesMaximo = 12;

    public required Guid UserId { get; init; }

    public int Meses { get; init; } = MesesMaximo;
}
