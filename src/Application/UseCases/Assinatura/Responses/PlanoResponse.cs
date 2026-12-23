namespace Application.UseCases.Assinatura.Responses;

public sealed class PlanoResponse
{
    public required string Nome { get; init; }

    public required int MaxUploadMbMes { get; init; }

    public required int MaxVideoMb { get; init; }

    public required int MaxZipsRetidosMb { get; init; }

    public required int MaxRetencaoDias { get; init; }

    public required int ClassePrioridade { get; init; }
}
