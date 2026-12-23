using Domain.Entities;

namespace UnitTests.Domain.Entities;

public sealed class PlanoTests
{
    [Fact]
    public void Criar_NormalizaNome_EPersisteLimites()
    {
        // Arrange / Act
        var plano = Plano.Criar("  Minimo  ", 2048, 500, 1024, 7, 2);

        // Assert
        Assert.Equal("minimo", plano.Nome);
        Assert.Equal(2048, plano.MaxUploadMbMes);
        Assert.Equal(500, plano.MaxVideoMb);
        Assert.Equal(1024, plano.MaxZipsRetidosMb);
        Assert.Equal(7, plano.MaxRetencaoDias);
        Assert.Equal(2, plano.ClassePrioridade);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_ComNomeVazio_Lanca(string nome)
    {
        // Arrange / Act / Assert
        Assert.ThrowsAny<ArgumentException>(() => Plano.Criar(nome, 1, 1, 1, 1, 0));
    }

    [Fact]
    public void Criar_ComNomeAcimaDoLimite_Lanca()
    {
        // Arrange
        var nome = new string('a', Plano.NomeMaxLength + 1);

        // Act / Assert
        Assert.Throws<ArgumentException>(() => Plano.Criar(nome, 1, 1, 1, 1, 0));
    }

    [Theory]
    [InlineData(0, 1, 1, 1)]
    [InlineData(1, 0, 1, 1)]
    [InlineData(1, 1, 0, 1)]
    [InlineData(1, 1, 1, 0)]
    public void Criar_ComLimiteNaoPositivo_Lanca(int upload, int video, int zips, int retencao)
    {
        // Arrange / Act / Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Plano.Criar("minimo", upload, video, zips, retencao, 0));
    }

    [Fact]
    public void Criar_ComMaxVideoMbAcimaDoTetoTecnico_Lanca()
    {
        // Arrange / Act / Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Plano.Criar("minimo", 1, Plano.MaxVideoMbTetoTecnico + 1, 1, 1, 0));
    }

    [Fact]
    public void Criar_ComClassePrioridadeNegativa_Lanca()
    {
        // Arrange / Act / Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Plano.Criar("minimo", 1, 1, 1, 1, -1));
    }

    [Fact]
    public void AtualizarLimites_SubstituiValores()
    {
        // Arrange
        var plano = Plano.Criar("minimo", 2048, 500, 1024, 7, 2);

        // Act
        plano.AtualizarLimites(4096, 800, 2048, 14, 1);

        // Assert
        Assert.Equal("minimo", plano.Nome);
        Assert.Equal(4096, plano.MaxUploadMbMes);
        Assert.Equal(800, plano.MaxVideoMb);
        Assert.Equal(2048, plano.MaxZipsRetidosMb);
        Assert.Equal(14, plano.MaxRetencaoDias);
        Assert.Equal(1, plano.ClassePrioridade);
    }

    [Fact]
    public void AtualizarLimites_ComValorInvalido_Lanca()
    {
        // Arrange
        var plano = Plano.Criar("minimo", 2048, 500, 1024, 7, 2);

        // Act / Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => plano.AtualizarLimites(0, 500, 1024, 7, 2));
    }
}
