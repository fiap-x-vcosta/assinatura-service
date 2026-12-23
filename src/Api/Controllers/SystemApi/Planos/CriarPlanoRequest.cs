namespace Api.Controllers.SystemApi.Planos;

public sealed class CriarPlanoRequest
{
    public string Nome { get; init; } = string.Empty;

    public int MaxUploadMbMes { get; init; }

    public int MaxVideoMb { get; init; }

    public int MaxZipsRetidosMb { get; init; }

    public int MaxRetencaoDias { get; init; }

    public int ClassePrioridade { get; init; }
}
