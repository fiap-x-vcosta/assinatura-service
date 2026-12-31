namespace Domain.Entities;

public sealed class PlanoVigencia
{
    public string Plano { get; private set; } = string.Empty;

    public int MaxUploadMbMes { get; private set; }

    public int MaxVideoMb { get; private set; }

    public int MaxZipsRetidosMb { get; private set; }

    public int MaxRetencaoDias { get; private set; }

    public int ClassePrioridade { get; private set; }

    public DateTime Desde { get; private set; }

    private PlanoVigencia()
    {
    }

    public static PlanoVigencia De(Plano plano, DateTime desde) =>
        new()
        {
            Plano = plano.Nome,
            MaxUploadMbMes = plano.MaxUploadMbMes,
            MaxVideoMb = plano.MaxVideoMb,
            MaxZipsRetidosMb = plano.MaxZipsRetidosMb,
            MaxRetencaoDias = plano.MaxRetencaoDias,
            ClassePrioridade = plano.ClassePrioridade,
            Desde = desde
        };
}
