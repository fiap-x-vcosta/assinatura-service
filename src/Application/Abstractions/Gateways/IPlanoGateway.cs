using Domain.Entities;

namespace Application.Abstractions.Gateways;

public interface IPlanoGateway
{
    Task<Plano?> GetByNomeAsync(string nome, CancellationToken cancellationToken);
}
