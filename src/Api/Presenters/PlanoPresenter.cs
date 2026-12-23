using Api.ViewModels;
using Application.UseCases.Assinatura.Responses;

namespace Api.Presenters;

public sealed class PlanoPresenter
{
    public PlanoViewModel Present(PlanoResponse plano) =>
        new()
        {
            Nome = plano.Nome,
            MaxUploadMbMes = plano.MaxUploadMbMes,
            MaxVideoMb = plano.MaxVideoMb,
            MaxZipsRetidosMb = plano.MaxZipsRetidosMb,
            MaxRetencaoDias = plano.MaxRetencaoDias,
            ClassePrioridade = plano.ClassePrioridade
        };

    public IReadOnlyList<PlanoViewModel> Present(IReadOnlyList<PlanoResponse> planos) =>
        planos.Select(Present).ToList();
}
