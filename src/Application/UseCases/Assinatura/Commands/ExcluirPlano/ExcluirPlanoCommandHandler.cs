using Application.Abstractions.Gateways;
using Domain.Exceptions;
using MediatR;

namespace Application.UseCases.Assinatura.Commands.ExcluirPlano;

public sealed class ExcluirPlanoCommandHandler(
    IPlanoGateway planoGateway,
    IAssinaturaGateway assinaturaGateway) : IRequestHandler<ExcluirPlanoCommand>
{
    public async Task Handle(ExcluirPlanoCommand request, CancellationToken cancellationToken)
    {
        var plano = await planoGateway.GetByNomeAsync(request.Nome, cancellationToken)
            ?? throw new DomainNotFoundException("Plano não encontrado.");

        if (await assinaturaGateway.ExistePorPlanoAsync(plano.Nome, cancellationToken))
        {
            throw new BusinessRuleException("Plano possui assinantes e não pode ser excluído.");
        }

        var excluido = await planoGateway.TryDeleteAsync(plano.Nome, cancellationToken);
        if (!excluido)
        {
            throw new DomainNotFoundException("Plano não encontrado.");
        }
    }
}
