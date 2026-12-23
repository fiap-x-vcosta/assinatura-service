namespace Domain.Entities;

public sealed class Plano
{
    public const int NomeMaxLength = 64;

    public const int MaxVideoMbTetoTecnico = 1024;

    public string Nome { get; private set; } = string.Empty;

    public int MaxUploadMbMes { get; private set; }

    public int MaxVideoMb { get; private set; }

    public int MaxZipsRetidosMb { get; private set; }

    public int MaxRetencaoDias { get; private set; }

    public int ClassePrioridade { get; private set; }

    private Plano()
    {
    }

    public static Plano Criar(
        string nome,
        int maxUploadMbMes,
        int maxVideoMb,
        int maxZipsRetidosMb,
        int maxRetencaoDias,
        int classePrioridade)
    {
        EnsureLimites(maxUploadMbMes, maxVideoMb, maxZipsRetidosMb, maxRetencaoDias, classePrioridade);

        return new Plano
        {
            Nome = NormalizarNome(nome),
            MaxUploadMbMes = maxUploadMbMes,
            MaxVideoMb = maxVideoMb,
            MaxZipsRetidosMb = maxZipsRetidosMb,
            MaxRetencaoDias = maxRetencaoDias,
            ClassePrioridade = classePrioridade
        };
    }

    public void AtualizarLimites(
        int maxUploadMbMes,
        int maxVideoMb,
        int maxZipsRetidosMb,
        int maxRetencaoDias,
        int classePrioridade)
    {
        EnsureLimites(maxUploadMbMes, maxVideoMb, maxZipsRetidosMb, maxRetencaoDias, classePrioridade);

        MaxUploadMbMes = maxUploadMbMes;
        MaxVideoMb = maxVideoMb;
        MaxZipsRetidosMb = maxZipsRetidosMb;
        MaxRetencaoDias = maxRetencaoDias;
        ClassePrioridade = classePrioridade;
    }

    public static string NormalizarNome(string nome)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nome);
        var normalizado = nome.Trim().ToLowerInvariant();
        if (normalizado.Length > NomeMaxLength)
        {
            throw new ArgumentException($"Nome do plano deve ter no máximo {NomeMaxLength} caracteres.", nameof(nome));
        }

        return normalizado;
    }

    private static void EnsureLimites(
        int maxUploadMbMes,
        int maxVideoMb,
        int maxZipsRetidosMb,
        int maxRetencaoDias,
        int classePrioridade)
    {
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
    }

    private static void EnsureLimitePositivo(int valor, string nome)
    {
        if (valor <= 0)
        {
            throw new ArgumentOutOfRangeException(nome, $"{nome} deve ser > 0.");
        }
    }
}
