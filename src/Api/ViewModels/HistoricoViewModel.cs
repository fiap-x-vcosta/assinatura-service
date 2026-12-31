namespace Api.ViewModels;

public sealed record HistoricoViewModel
{
    public required Guid UserId { get; init; }

    public required IReadOnlyList<HistoricoMesViewModel> Meses { get; init; }
}
