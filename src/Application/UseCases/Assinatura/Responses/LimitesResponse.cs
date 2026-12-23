namespace Application.UseCases.Assinatura.Responses;

public sealed class LimitesResponse
{
    public required Guid UserId { get; init; }

    public required Guid PlanoId { get; init; }

    public required string Plano { get; init; }

    public required int MaxUploadMbMes { get; init; }

    public required int MaxVideoMb { get; init; }

    public required int MaxZipsRetidosMb { get; init; }

    public required int MaxRetencaoDias { get; init; }

    public required int ClassePrioridade { get; init; }
}
