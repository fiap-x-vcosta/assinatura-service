using Application.UseCases.Assinatura.Responses;
using MediatR;

namespace Application.UseCases.Assinatura.Commands.CriarAssinatura;

public sealed class CriarAssinaturaCommand : IRequest<CriarAssinaturaResult>
{
    public required Guid UserId { get; init; }
}
