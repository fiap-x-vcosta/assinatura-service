using Domain.Entities;

namespace Application.Abstractions.Gateways;

public interface IAssinaturaGateway
{
    Task<Assinatura?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);

    Task<bool> TryAddAsync(Assinatura assinatura, CancellationToken cancellationToken);
}
