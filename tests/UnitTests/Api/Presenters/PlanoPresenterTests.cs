using Api.Presenters;
using Application.UseCases.Assinatura.Responses;

namespace UnitTests.Api.Presenters;

public sealed class PlanoPresenterTests
{
    [Fact]
    public void Present_MapeiaCampos()
    {
        // Arrange
        var plano = new PlanoResponse
        {
            Nome = "minimo",
            MaxUploadMbMes = 2048,
            MaxVideoMb = 500,
            MaxZipsRetidosMb = 1024,
            MaxRetencaoDias = 7,
            ClassePrioridade = 2
        };

        // Act
        var vm = new PlanoPresenter().Present(plano);

        // Assert
        Assert.Equal("minimo", vm.Nome);
        Assert.Equal(2048, vm.MaxUploadMbMes);
        Assert.Equal(500, vm.MaxVideoMb);
        Assert.Equal(1024, vm.MaxZipsRetidosMb);
        Assert.Equal(7, vm.MaxRetencaoDias);
        Assert.Equal(2, vm.ClassePrioridade);
    }

    [Fact]
    public void Present_Lista_MapeiaItens()
    {
        // Arrange
        IReadOnlyList<PlanoResponse> planos =
        [
            new()
            {
                Nome = "padrao",
                MaxUploadMbMes = 20480,
                MaxVideoMb = 1024,
                MaxZipsRetidosMb = 10240,
                MaxRetencaoDias = 30,
                ClassePrioridade = 1
            }
        ];

        // Act
        var vms = new PlanoPresenter().Present(planos);

        // Assert
        var vm = Assert.Single(vms);
        Assert.Equal("padrao", vm.Nome);
    }
}
