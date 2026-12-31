using Application.Abstractions.Gateways;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database.Gateways;

public sealed class HistoricoGateway(AppDbContext dbContext) : IHistoricoGateway
{
    public async Task<IReadOnlyList<AssinaturaVigencia>> ListarPorUserIdAsync(
        Guid userId,
        CancellationToken cancellationToken) =>
        await dbContext.AssinaturaVigencias.AsNoTracking()
            .Where(v => v.UserId == userId)
            .OrderBy(v => v.Desde)
            .ThenBy(v => EF.Property<long>(v, AppDbContext.VigenciaId))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<PlanoVigencia>> ListarPorPlanosAsync(
        IReadOnlyCollection<string> planos,
        CancellationToken cancellationToken) =>
        await dbContext.PlanoVigencias.AsNoTracking()
            .Where(v => planos.Contains(v.Plano))
            .OrderBy(v => v.Desde)
            .ThenBy(v => EF.Property<long>(v, AppDbContext.VigenciaId))
            .ToListAsync(cancellationToken);
}
