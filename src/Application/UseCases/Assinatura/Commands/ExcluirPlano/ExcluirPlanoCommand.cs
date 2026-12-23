using MediatR;

namespace Application.UseCases.Assinatura.Commands.ExcluirPlano;

public sealed class ExcluirPlanoCommand : IRequest
{
    public required string Nome { get; init; }
}
