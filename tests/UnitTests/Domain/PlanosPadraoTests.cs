using Domain;

namespace UnitTests.Domain;

public sealed class PlanosPadraoTests
{
    [Fact]
    public void Constantes_SaoDistintasENaoVazias()
    {
        // Arrange / Act / Assert
        Assert.Equal("minimo", PlanosPadrao.NomeMinimo);
        Assert.Equal("padrao", PlanosPadrao.NomePadrao);
        Assert.Equal("maximo", PlanosPadrao.NomeMaximo);
        Assert.NotEqual(PlanosPadrao.MinimoId, PlanosPadrao.PadraoId);
        Assert.NotEqual(PlanosPadrao.PadraoId, PlanosPadrao.MaximoId);
        Assert.NotEqual(PlanosPadrao.MinimoVersaoId, PlanosPadrao.PadraoVersaoId);
        Assert.Equal(DateTimeKind.Utc, PlanosPadrao.SeedCriadaEm.Kind);
    }
}
