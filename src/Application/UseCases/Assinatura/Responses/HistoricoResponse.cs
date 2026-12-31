namespace Application.UseCases.Assinatura.Responses;

public sealed class HistoricoResponse
{
    public required Guid UserId { get; init; }

    public required IReadOnlyList<HistoricoMesResponse> Meses { get; init; }
}
