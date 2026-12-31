using Application.Abstractions.Gateways;
using Domain.Entities;
using Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database.Gateways;

public sealed class PlanoGateway(AppDbContext dbContext) : IPlanoGateway
{
    public Task<Plano?> GetByNomeAsync(string nome, CancellationToken cancellationToken)
    {
        var normalizado = Plano.NormalizarNome(nome);
        return dbContext.Planos.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Nome == normalizado, cancellationToken);
    }

    public async Task<IReadOnlyList<Plano>> ListAsync(CancellationToken cancellationToken) =>
        await dbContext.Planos.AsNoTracking()
            .OrderBy(p => p.Nome)
            .ToListAsync(cancellationToken);

    public async Task<bool> TryAddAsync(Plano plano, CancellationToken cancellationToken)
    {
        var existe = await dbContext.Planos.AsNoTracking()
            .AnyAsync(p => p.Nome == plano.Nome, cancellationToken);
        if (existe)
        {
            return false;
        }

        dbContext.Planos.Add(plano);
        dbContext.PlanoVigencias.Add(PlanoVigencia.De(plano, DateTime.UtcNow));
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

    public async Task UpdateAsync(Plano plano, CancellationToken cancellationToken)
    {
        var atual = await dbContext.Planos
            .FirstOrDefaultAsync(p => p.Nome == plano.Nome, cancellationToken)
            ?? throw new DomainNotFoundException("Plano não encontrado.");

        atual.AtualizarLimites(
            plano.MaxUploadMbMes,
            plano.MaxVideoMb,
            plano.MaxZipsRetidosMb,
            plano.MaxRetencaoDias,
            plano.ClassePrioridade);

        if (dbContext.Entry(atual).State == EntityState.Modified)
        {
            dbContext.PlanoVigencias.Add(PlanoVigencia.De(atual, DateTime.UtcNow));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> TryDeleteAsync(string nome, CancellationToken cancellationToken)
    {
        var normalizado = Plano.NormalizarNome(nome);
        var plano = await dbContext.Planos
            .FirstOrDefaultAsync(p => p.Nome == normalizado, cancellationToken);
        if (plano is null)
        {
            return false;
        }

        dbContext.Planos.Remove(plano);
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            dbContext.ChangeTracker.Clear();
            throw new BusinessRuleException(
                "Plano possui assinantes e não pode ser excluído.");
        }
    }
}
