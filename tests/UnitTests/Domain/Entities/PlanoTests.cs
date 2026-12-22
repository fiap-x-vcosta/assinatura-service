using Domain.Entities;

namespace UnitTests.Domain.Entities;

public sealed class PlanoTests
{
    [Fact]
    public void Criar_NormalizaNome_EGeraId()
    {
        // Arrange / Act
        var plano = Plano.Criar("  Minimo  ");

        // Assert
        Assert.Equal("minimo", plano.Nome);
        Assert.NotEqual(Guid.Empty, plano.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_ComNomeVazio_Lanca(string nome)
    {
        // Arrange / Act / Assert
        Assert.ThrowsAny<ArgumentException>(() => Plano.Criar(nome));
    }

    [Fact]
    public void Criar_ComNomeAcimaDoLimite_Lanca()
    {
        // Arrange
        var nome = new string('a', Plano.NomeMaxLength + 1);

        // Act / Assert
        Assert.Throws<ArgumentException>(() => Plano.Criar(nome));
    }
}
