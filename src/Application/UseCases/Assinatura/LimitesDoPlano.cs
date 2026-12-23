using Application.UseCases.Assinatura.Responses;
using Domain.Entities;

namespace Application.UseCases.Assinatura;

internal static class LimitesDoPlano
{
    public static LimitesResponse From(Domain.Entities.Assinatura assinatura, Plano plano) =>
        new()
        {
            UserId = assinatura.UserId,
            PlanoId = plano.Id,
            Plano = plano.Nome,
            MaxUploadMbMes = plano.MaxUploadMbMes,
            MaxVideoMb = plano.MaxVideoMb,
            MaxZipsRetidosMb = plano.MaxZipsRetidosMb,
            MaxRetencaoDias = plano.MaxRetencaoDias,
            ClassePrioridade = plano.ClassePrioridade
        };
}
