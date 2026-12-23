using Application.Abstractions.Gateways;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database.Gateways;

public sealed class AssinaturaGateway(AppDbContext dbContext) : IAssinaturaGateway
{
    public Task<Assinatura?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken) =>
        dbContext.Assinaturas.AsNoTracking()
            .FirstOrDefaultAsync(a => a.UserId == userId, cancellationToken);

    public async Task<bool> TryAddAsync(Assinatura assinatura, CancellationToken cancellationToken)
    {
        var existe = await dbContext.Assinaturas.AsNoTracking()
            .AnyAsync(a => a.UserId == assinatura.UserId, cancellationToken);
        if (existe)
        {
            return false;
        }

        dbContext.Assinaturas.Add(assinatura);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            dbContext.ChangeTracker.Clear();
            return false;
        }
    }

    public async Task UpdateAsync(Assinatura assinatura, CancellationToken cancellationToken)
    {
        var atual = await dbContext.Assinaturas
            .FirstOrDefaultAsync(a => a.UserId == assinatura.UserId, cancellationToken)
            ?? throw new DomainNotFoundException("Assinatura não encontrada.");

        atual.TrocarPlano(assinatura.Plano);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExistePorPlanoAsync(string plano, CancellationToken cancellationToken)
    {
        var normalizado = Plano.NormalizarNome(plano);
        return dbContext.Assinaturas.AsNoTracking()
            .AnyAsync(a => a.Plano == normalizado, cancellationToken);
    }
}
