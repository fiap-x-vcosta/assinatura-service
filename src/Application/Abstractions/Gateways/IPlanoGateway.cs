using Domain.Entities;

namespace Application.Abstractions.Gateways;

public interface IPlanoGateway
{
    Task<Plano?> GetByNomeAsync(string nome, CancellationToken cancellationToken);

    Task<IReadOnlyList<Plano>> ListAsync(CancellationToken cancellationToken);

    Task<bool> TryAddAsync(Plano plano, CancellationToken cancellationToken);

    Task UpdateAsync(Plano plano, CancellationToken cancellationToken);

    Task<bool> TryDeleteAsync(string nome, CancellationToken cancellationToken);
}
