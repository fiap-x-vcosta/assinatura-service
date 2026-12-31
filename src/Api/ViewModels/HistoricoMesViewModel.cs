namespace Api.ViewModels;

public sealed record HistoricoMesViewModel
{
    public required string Mes { get; init; }

    public required string Plano { get; init; }

    public required int MaxUploadMbMes { get; init; }
}
