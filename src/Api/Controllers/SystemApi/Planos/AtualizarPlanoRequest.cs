namespace Api.Controllers.SystemApi.Planos;

public sealed class AtualizarPlanoRequest
{
    public int MaxUploadMbMes { get; init; }

    public int MaxVideoMb { get; init; }

    public int MaxZipsRetidosMb { get; init; }

    public int MaxRetencaoDias { get; init; }

    public int ClassePrioridade { get; init; }
}
