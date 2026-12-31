namespace Domain.Entities;

public sealed class AssinaturaVigencia
{
    public Guid UserId { get; private set; }

    public string Plano { get; private set; } = string.Empty;

    public DateTime Desde { get; private set; }

    private AssinaturaVigencia()
    {
    }

    public static AssinaturaVigencia De(Assinatura assinatura) =>
        new()
        {
            UserId = assinatura.UserId,
            Plano = assinatura.Plano,
            Desde = assinatura.AtualizadaEm
        };
}
