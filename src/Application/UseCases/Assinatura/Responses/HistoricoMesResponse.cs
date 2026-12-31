namespace Application.UseCases.Assinatura.Responses;

public sealed class HistoricoMesResponse
{
    public required DateOnly Mes { get; init; }

    public required string Plano { get; init; }

    public required int MaxUploadMbMes { get; init; }
}
