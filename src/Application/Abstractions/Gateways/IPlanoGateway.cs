using Domain.Entities;

namespace Application.Abstractions.Gateways;

public interface IPlanoGateway
{
    Task<Plano?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Plano?> GetByNomeAsync(string nome, CancellationToken cancellationToken);
}
