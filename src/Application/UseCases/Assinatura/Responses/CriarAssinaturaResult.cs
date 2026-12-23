namespace Application.UseCases.Assinatura.Responses;

public sealed class CriarAssinaturaResult
{
    public required LimitesResponse Limites { get; init; }

    public required bool Criada { get; init; }
}
