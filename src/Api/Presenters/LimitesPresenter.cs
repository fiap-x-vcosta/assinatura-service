using Api.ViewModels;
using Application.UseCases.Assinatura.Responses;

namespace Api.Presenters;

public sealed class LimitesPresenter
{
    public LimitesViewModel Present(LimitesResponse limites) =>
        new()
        {
            UserId = limites.UserId,
            PlanoId = limites.PlanoId,
            Plano = limites.Plano,
            MaxUploadMbMes = limites.MaxUploadMbMes,
            MaxVideoMb = limites.MaxVideoMb,
            MaxZipsRetidosMb = limites.MaxZipsRetidosMb,
            MaxRetencaoDias = limites.MaxRetencaoDias,
            ClassePrioridade = limites.ClassePrioridade
        };
}
