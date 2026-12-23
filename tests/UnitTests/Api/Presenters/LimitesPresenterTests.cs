using Api.Presenters;
using Application.UseCases.Assinatura.Responses;

namespace UnitTests.Api.Presenters;

public sealed class LimitesPresenterTests
{
    [Fact]
    public void Present_MapeiaCampos()
    {
        // Arrange
        var limites = new LimitesResponse
        {
            UserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            PlanoId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Plano = "minimo",
            MaxUploadMbMes = 2048,
            MaxVideoMb = 500,
            MaxZipsRetidosMb = 1024,
            MaxRetencaoDias = 7,
            ClassePrioridade = 2
        };

        // Act
        var vm = new LimitesPresenter().Present(limites);

        // Assert
        Assert.Equal(limites.UserId, vm.UserId);
        Assert.Equal(limites.PlanoId, vm.PlanoId);
        Assert.Equal("minimo", vm.Plano);
        Assert.Equal(2048, vm.MaxUploadMbMes);
        Assert.Equal(500, vm.MaxVideoMb);
        Assert.Equal(1024, vm.MaxZipsRetidosMb);
        Assert.Equal(7, vm.MaxRetencaoDias);
        Assert.Equal(2, vm.ClassePrioridade);
    }
}
