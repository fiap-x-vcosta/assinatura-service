namespace Domain.Entities;

public sealed class Plano
{
    public const int NomeMaxLength = 64;

    public Guid Id { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    private Plano()
    {
    }

    public static Plano Criar(string nome)
    {
        return new Plano
        {
            Id = Guid.NewGuid(),
            Nome = NormalizarNome(nome)
        };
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
}
