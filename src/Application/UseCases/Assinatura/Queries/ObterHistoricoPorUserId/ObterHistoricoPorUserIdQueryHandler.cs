using Application.Abstractions.Gateways;
using Application.UseCases.Assinatura.Responses;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;

namespace Application.UseCases.Assinatura.Queries.ObterHistoricoPorUserId;

public sealed class ObterHistoricoPorUserIdQueryHandler(
    IAssinaturaGateway assinaturaGateway,
    IHistoricoGateway historicoGateway,
    TimeProvider timeProvider) : IRequestHandler<ObterHistoricoPorUserIdQuery, HistoricoResponse?>
{
    public async Task<HistoricoResponse?> Handle(
        ObterHistoricoPorUserIdQuery request,
        CancellationToken cancellationToken)
    {
        if (request.Meses is < 1 or > ObterHistoricoPorUserIdQuery.MesesMaximo)
        {
            throw new ArgumentException(
                $"meses deve estar entre 1 e {ObterHistoricoPorUserIdQuery.MesesMaximo}.",
                nameof(request));
        }

        var assinatura = await assinaturaGateway.GetByUserIdAsync(request.UserId, cancellationToken);
        if (assinatura is null)
        {
            return null;
        }

        var assinaturas = await historicoGateway.ListarPorUserIdAsync(request.UserId, cancellationToken);
        var nomes = assinaturas.Select(v => v.Plano).Distinct().ToList();
        var planos = (await historicoGateway.ListarPorPlanosAsync(nomes, cancellationToken))
            .ToLookup(v => v.Plano);

        var mesAtual = InicioDoMes(timeProvider.GetUtcNow().UtcDateTime);
        var mesDaCriacao = InicioDoMes(assinatura.CriadaEm);

        var meses = Enumerable.Range(0, request.Meses)
            .Select(i => mesAtual.AddMonths(-i))
            .Where(mes => mes == mesAtual || mes >= mesDaCriacao)
            .Select(mes => MontarMes(mes, assinaturas, planos))
            .ToList();

        return new HistoricoResponse { UserId = request.UserId, Meses = meses };
    }

    private static HistoricoMesResponse MontarMes(
        DateTime mes,
        IReadOnlyList<AssinaturaVigencia> assinaturas,
        ILookup<string, PlanoVigencia> planos)
    {
        var fim = mes.AddMonths(1);
        var assinatura = VigenteAoFim(assinaturas, v => v.Desde, fim);
        var plano = VigenteAoFim(planos[assinatura.Plano], v => v.Desde, fim);

        return new HistoricoMesResponse
        {
            Mes = DateOnly.FromDateTime(mes),
            Plano = plano.Plano,
            MaxUploadMbMes = plano.MaxUploadMbMes
        };
    }

    private static T VigenteAoFim<T>(IEnumerable<T> vigencias, Func<T, DateTime> desde, DateTime fim)
        where T : class
    {
        var ordenadas = vigencias.ToList();
        return ordenadas.LastOrDefault(v => desde(v) < fim)
            ?? ordenadas.FirstOrDefault()
            ?? throw new DomainNotFoundException("Histórico de vigência não encontrado.");
    }

    private static DateTime InicioDoMes(DateTime data) =>
        new(data.Year, data.Month, 1, 0, 0, 0, DateTimeKind.Utc);
}
