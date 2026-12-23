using Domain.Entities;

namespace UnitTests.Domain.Entities;

public sealed class AssinaturaTests
{
    [Fact]
    public void Criar_ComIdsValidos_DefinePlanoEDatas()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var planoId = Guid.NewGuid();

        // Act
        var assinatura = Assinatura.Criar(userId, planoId);

        // Assert
        Assert.Equal(userId, assinatura.UserId);
        Assert.Equal(planoId, assinatura.PlanoId);
        Assert.Equal(assinatura.CriadaEm, assinatura.AtualizadaEm);
        Assert.True(assinatura.CriadaEm <= DateTime.UtcNow);
    }

    [Fact]
    public void Criar_ComUserIdVazio_Lanca()
    {
        // Arrange / Act / Assert
        Assert.Throws<ArgumentException>(() => Assinatura.Criar(Guid.Empty, Guid.NewGuid()));
    }

    [Fact]
    public void Criar_ComPlanoIdVazio_Lanca()
    {
        // Arrange / Act / Assert
        Assert.Throws<ArgumentException>(() => Assinatura.Criar(Guid.NewGuid(), Guid.Empty));
    }

    [Fact]
    public void TrocarPlano_AtualizaPlanoEData()
    {
        // Arrange
        var assinatura = Assinatura.Criar(Guid.NewGuid(), Guid.NewGuid());
        var novoPlano = Guid.NewGuid();
        var criadaEm = assinatura.CriadaEm;

        // Act
        assinatura.TrocarPlano(novoPlano);

        // Assert
        Assert.Equal(novoPlano, assinatura.PlanoId);
        Assert.Equal(criadaEm, assinatura.CriadaEm);
        Assert.True(assinatura.AtualizadaEm >= criadaEm);
    }

    [Fact]
    public void TrocarPlano_ComPlanoIdVazio_Lanca()
    {
        // Arrange
        var assinatura = Assinatura.Criar(Guid.NewGuid(), Guid.NewGuid());

        // Act / Assert
        Assert.Throws<ArgumentException>(() => assinatura.TrocarPlano(Guid.Empty));
    }
}
