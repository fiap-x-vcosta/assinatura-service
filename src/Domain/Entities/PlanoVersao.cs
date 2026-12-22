namespace Domain.Entities;

public sealed class PlanoVersao
{
    public const int MaxVideoMbTetoTecnico = 1024;

    public Guid Id { get; private set; }

    public Guid PlanoId { get; private set; }

    public int Numero { get; private set; }

    public int MaxUploadMbMes { get; private set; }

    public int MaxVideoMb { get; private set; }

    public int MaxZipsRetidosMb { get; private set; }

    public int MaxRetencaoDias { get; private set; }

    public int ClassePrioridade { get; private set; }

    public DateTime CriadaEm { get; private set; }

    private PlanoVersao()
    {
    }

    public static PlanoVersao Criar(
        Guid planoId,
        int numero,
        int maxUploadMbMes,
        int maxVideoMb,
        int maxZipsRetidosMb,
        int maxRetencaoDias,
        int classePrioridade)
    {
        if (planoId == Guid.Empty)
        {
            throw new ArgumentException("PlanoId é obrigatório.", nameof(planoId));
        }

        if (numero < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(numero), "Número da versão deve ser ≥ 1.");
        }

        EnsureLimitePositivo(maxUploadMbMes, nameof(maxUploadMbMes));
        EnsureLimitePositivo(maxVideoMb, nameof(maxVideoMb));
        EnsureLimitePositivo(maxZipsRetidosMb, nameof(maxZipsRetidosMb));
        EnsureLimitePositivo(maxRetencaoDias, nameof(maxRetencaoDias));

        if (maxVideoMb > MaxVideoMbTetoTecnico)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxVideoMb),
                $"maxVideoMb não pode exceder o teto técnico de {MaxVideoMbTetoTecnico} MB.");
        }

        if (classePrioridade < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(classePrioridade), "classePrioridade deve ser ≥ 0.");
        }

        return new PlanoVersao
        {
            Id = Guid.NewGuid(),
            PlanoId = planoId,
            Numero = numero,
            MaxUploadMbMes = maxUploadMbMes,
            MaxVideoMb = maxVideoMb,
            MaxZipsRetidosMb = maxZipsRetidosMb,
            MaxRetencaoDias = maxRetencaoDias,
            ClassePrioridade = classePrioridade,
            CriadaEm = DateTime.UtcNow
        };
    }

    private static void EnsureLimitePositivo(int valor, string nome)
    {
        if (valor <= 0)
        {
            throw new ArgumentOutOfRangeException(nome, $"{nome} deve ser > 0.");
        }
    }
}
