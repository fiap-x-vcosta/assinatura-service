using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Responses;
using Domain;
using Domain.Exceptions;
using MediatR;

namespace Application.UseCases.Assinatura.Commands.CriarAssinatura;

public sealed class CriarAssinaturaCommandHandler(
    IAssinaturaGateway assinaturaGateway,
    IPlanoGateway planoGateway) : IRequestHandler<CriarAssinaturaCommand, CriarAssinaturaResult>
{
    public async Task<CriarAssinaturaResult> Handle(
        CriarAssinaturaCommand request,
        CancellationToken cancellationToken)
    {
        if (request.UserId == Guid.Empty)
        {
            throw new ArgumentException("UserId é obrigatório.", nameof(request));
        }

        var existente = await assinaturaGateway.GetByUserIdAsync(request.UserId, cancellationToken);
        if (existente is not null)
        {
            return new CriarAssinaturaResult
            {
                Limites = await LimitesDaAssinaturaAsync(existente, cancellationToken),
                Criada = false
            };
        }

        var planoMinimo = await planoGateway.GetByNomeAsync(PlanosPadrao.NomeMinimo, cancellationToken)
            ?? throw new DomainNotFoundException("Plano default minimo não encontrado.");

        var assinatura = Domain.Entities.Assinatura.Criar(request.UserId, planoMinimo.Nome);
        var criada = await assinaturaGateway.TryAddAsync(assinatura, cancellationToken);
        if (!criada)
        {
            var concorrente = await assinaturaGateway.GetByUserIdAsync(request.UserId, cancellationToken)
                ?? throw new DomainNotFoundException("Assinatura não encontrada após conflito de criação.");

            return new CriarAssinaturaResult
            {
                Limites = await LimitesDaAssinaturaAsync(concorrente, cancellationToken),
                Criada = false
            };
        }

        return new CriarAssinaturaResult
        {
            Limites = LimitesDoPlano.From(assinatura, planoMinimo),
            Criada = true
        };
    }

    private async Task<LimitesResponse> LimitesDaAssinaturaAsync(
        Domain.Entities.Assinatura assinatura,
        CancellationToken cancellationToken)
    {
        var plano = await planoGateway.GetByNomeAsync(assinatura.Plano, cancellationToken)
            ?? throw new DomainNotFoundException("Plano da assinatura não encontrado.");

        return LimitesDoPlano.From(assinatura, plano);
    }
}
