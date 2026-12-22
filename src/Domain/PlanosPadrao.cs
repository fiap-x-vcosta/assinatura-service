namespace Domain;

public static class PlanosPadrao
{
    public const string NomeMinimo = "minimo";

    public const string NomePadrao = "padrao";

    public const string NomeMaximo = "maximo";

    public static readonly Guid MinimoId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static readonly Guid PadraoId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static readonly Guid MaximoId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    public static readonly Guid MinimoVersaoId = Guid.Parse("a1111111-1111-1111-1111-111111111111");

    public static readonly Guid PadraoVersaoId = Guid.Parse("a2222222-2222-2222-2222-222222222222");

    public static readonly Guid MaximoVersaoId = Guid.Parse("a3333333-3333-3333-3333-333333333333");

    public static readonly DateTime SeedCriadaEm = new(2026, 12, 22, 0, 0, 0, DateTimeKind.Utc);
}
