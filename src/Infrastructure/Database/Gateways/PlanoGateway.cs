using Application.Abstractions.Gateways;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database.Gateways;

public sealed class PlanoGateway(AppDbContext dbContext) : IPlanoGateway
{
    public Task<Plano?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Planos.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<Plano?> GetByNomeAsync(string nome, CancellationToken cancellationToken)
    {
        var normalizado = Plano.NormalizarNome(nome);
        return dbContext.Planos.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Nome == normalizado, cancellationToken);
    }
}
