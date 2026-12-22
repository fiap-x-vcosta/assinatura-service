namespace Domain.Entities;

public sealed class Assinatura
{
    public Guid UserId { get; private set; }

    public Guid PlanoId { get; private set; }

    public DateTime CriadaEm { get; private set; }

    public DateTime AtualizadaEm { get; private set; }

    private Assinatura()
    {
    }

    public static Assinatura Criar(Guid userId, Guid planoId)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("UserId é obrigatório.", nameof(userId));
        }

        if (planoId == Guid.Empty)
        {
            throw new ArgumentException("PlanoId é obrigatório.", nameof(planoId));
        }

        var agora = DateTime.UtcNow;
        return new Assinatura
        {
            UserId = userId,
            PlanoId = planoId,
            CriadaEm = agora,
            AtualizadaEm = agora
        };
    }

    public void TrocarPlano(Guid planoId)
    {
        if (planoId == Guid.Empty)
        {
            throw new ArgumentException("PlanoId é obrigatório.", nameof(planoId));
        }

        PlanoId = planoId;
        AtualizadaEm = DateTime.UtcNow;
    }
}
