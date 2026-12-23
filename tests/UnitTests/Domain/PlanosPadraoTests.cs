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
        Assert.NotEqual(PlanosPadrao.NomeMinimo, PlanosPadrao.NomePadrao);
        Assert.NotEqual(PlanosPadrao.NomePadrao, PlanosPadrao.NomeMaximo);
        Assert.False(string.IsNullOrWhiteSpace(PlanosPadrao.NomeMinimo));
    }
}
