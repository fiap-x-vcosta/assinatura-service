using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Responses;
using Domain.Exceptions;
using MediatR;
using AssinaturaEntity = Domain.Entities.Assinatura;

namespace Application.UseCases.Assinatura.Commands.AtribuirPlano;

public sealed class AtribuirPlanoCommandHandler(
    IAssinaturaGateway assinaturaGateway,
    IPlanoGateway planoGateway) : IRequestHandler<AtribuirPlanoCommand, AtribuirPlanoResult>
{
    public async Task<AtribuirPlanoResult> Handle(
        AtribuirPlanoCommand request,
        CancellationToken cancellationToken)
    {
        if (request.UserId == Guid.Empty)
        {
            throw new ArgumentException("UserId é obrigatório.", nameof(request));
        }

        var plano = await planoGateway.GetByNomeAsync(request.Plano, cancellationToken)
            ?? throw new DomainNotFoundException("Plano não encontrado.");

        var existente = await assinaturaGateway.GetByUserIdAsync(request.UserId, cancellationToken);
        if (existente is null)
        {
            var criada = AssinaturaEntity.Criar(request.UserId, plano.Nome);
            var inserida = await assinaturaGateway.TryAddAsync(criada, cancellationToken);
            if (inserida)
            {
                return new AtribuirPlanoResult
                {
                    Limites = LimitesDoPlano.From(criada, plano),
                    Criada = true
                };
            }

            existente = await assinaturaGateway.GetByUserIdAsync(request.UserId, cancellationToken)
                ?? throw new DomainNotFoundException("Assinatura não encontrada após conflito de criação.");
        }

        existente.TrocarPlano(plano.Nome);
        await assinaturaGateway.UpdateAsync(existente, cancellationToken);

        return new AtribuirPlanoResult
        {
            Limites = LimitesDoPlano.From(existente, plano),
            Criada = false
        };
    }
}
