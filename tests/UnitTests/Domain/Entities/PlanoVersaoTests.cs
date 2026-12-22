using Domain.Entities;

namespace UnitTests.Domain.Entities;

public sealed class PlanoVersaoTests
{
    private static readonly Guid PlanoId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    [Fact]
    public void Criar_ComLimitesValidos_PersisteCampos()
    {
        // Arrange / Act
        var versao = PlanoVersao.Criar(PlanoId, 1, 2048, 500, 1024, 7, 2);

        // Assert
        Assert.Equal(PlanoId, versao.PlanoId);
        Assert.Equal(1, versao.Numero);
        Assert.Equal(2048, versao.MaxUploadMbMes);
        Assert.Equal(500, versao.MaxVideoMb);
        Assert.Equal(1024, versao.MaxZipsRetidosMb);
        Assert.Equal(7, versao.MaxRetencaoDias);
        Assert.Equal(2, versao.ClassePrioridade);
        Assert.NotEqual(Guid.Empty, versao.Id);
        Assert.True(versao.CriadaEm <= DateTime.UtcNow);
    }

    [Fact]
    public void Criar_ComPlanoIdVazio_Lanca()
    {
        // Arrange / Act / Assert
        Assert.Throws<ArgumentException>(() => PlanoVersao.Criar(Guid.Empty, 1, 1, 1, 1, 1, 0));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Criar_ComNumeroInvalido_Lanca(int numero)
    {
        // Arrange / Act / Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => PlanoVersao.Criar(PlanoId, numero, 1, 1, 1, 1, 0));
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
            () => PlanoVersao.Criar(PlanoId, 1, upload, video, zips, retencao, 0));
    }

    [Fact]
    public void Criar_ComMaxVideoMbAcimaDoTetoTecnico_Lanca()
    {
        // Arrange / Act / Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => PlanoVersao.Criar(PlanoId, 1, 1, PlanoVersao.MaxVideoMbTetoTecnico + 1, 1, 1, 0));
    }

    [Fact]
    public void Criar_ComClassePrioridadeNegativa_Lanca()
    {
        // Arrange / Act / Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => PlanoVersao.Criar(PlanoId, 1, 1, 1, 1, 1, -1));
    }
}
