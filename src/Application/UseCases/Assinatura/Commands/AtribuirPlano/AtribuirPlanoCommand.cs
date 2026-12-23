using Application.UseCases.Assinatura.Responses;
using MediatR;

namespace Application.UseCases.Assinatura.Commands.AtribuirPlano;

public sealed class AtribuirPlanoCommand : IRequest<AtribuirPlanoResult>
{
    public required Guid UserId { get; init; }

    public required string Plano { get; init; }
}
