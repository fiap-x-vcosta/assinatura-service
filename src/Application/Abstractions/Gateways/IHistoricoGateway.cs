using Domain.Entities;

namespace Application.Abstractions.Gateways;

public interface IHistoricoGateway
{
    Task<IReadOnlyList<AssinaturaVigencia>> ListarPorUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlanoVigencia>> ListarPorPlanosAsync(
        IReadOnlyCollection<string> planos,
        CancellationToken cancellationToken);
}
