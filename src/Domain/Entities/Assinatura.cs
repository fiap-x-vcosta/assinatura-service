namespace Domain.Entities;

public sealed class Assinatura
{
    public Guid UserId { get; private set; }

    public string Plano { get; private set; } = string.Empty;

    public DateTime CriadaEm { get; private set; }

    public DateTime AtualizadaEm { get; private set; }

    private Assinatura()
    {
    }

    public static Assinatura Criar(Guid userId, string plano)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("UserId é obrigatório.", nameof(userId));
        }

        var agora = DateTime.UtcNow;
        return new Assinatura
        {
            UserId = userId,
            Plano = PlanoNormalizado(plano),
            CriadaEm = agora,
            AtualizadaEm = agora
        };
    }

    public void TrocarPlano(string plano)
    {
        Plano = PlanoNormalizado(plano);
        AtualizadaEm = DateTime.UtcNow;
    }

    private static string PlanoNormalizado(string plano) =>
        Domain.Entities.Plano.NormalizarNome(plano);
}
