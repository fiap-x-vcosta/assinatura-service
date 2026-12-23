using Domain.Entities;

namespace UnitTests.Domain.Entities;

public sealed class AssinaturaTests
{
    [Fact]
    public void Criar_ComDadosValidos_DefinePlanoEDatas()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var assinatura = Assinatura.Criar(userId, "  MINIMO  ");

        // Assert
        Assert.Equal(userId, assinatura.UserId);
        Assert.Equal("minimo", assinatura.Plano);
        Assert.Equal(assinatura.CriadaEm, assinatura.AtualizadaEm);
        Assert.True(assinatura.CriadaEm <= DateTime.UtcNow);
    }

    [Fact]
    public void Criar_ComUserIdVazio_Lanca()
    {
        // Arrange / Act / Assert
        Assert.Throws<ArgumentException>(() => Assinatura.Criar(Guid.Empty, "minimo"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Criar_ComPlanoVazio_Lanca(string plano)
    {
        // Arrange / Act / Assert
        Assert.ThrowsAny<ArgumentException>(() => Assinatura.Criar(Guid.NewGuid(), plano));
    }

    [Fact]
    public void TrocarPlano_AtualizaPlanoEData()
    {
        // Arrange
        var assinatura = Assinatura.Criar(Guid.NewGuid(), "minimo");
        var criadaEm = assinatura.CriadaEm;

        // Act
        assinatura.TrocarPlano("  MAXIMO  ");

        // Assert
        Assert.Equal("maximo", assinatura.Plano);
        Assert.Equal(criadaEm, assinatura.CriadaEm);
        Assert.True(assinatura.AtualizadaEm >= criadaEm);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void TrocarPlano_ComPlanoVazio_Lanca(string plano)
    {
        // Arrange
        var assinatura = Assinatura.Criar(Guid.NewGuid(), "minimo");

        // Act / Assert
        Assert.ThrowsAny<ArgumentException>(() => assinatura.TrocarPlano(plano));
    }
}
