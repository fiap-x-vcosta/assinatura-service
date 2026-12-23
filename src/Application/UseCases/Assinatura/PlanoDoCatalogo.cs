using Application.UseCases.Assinatura.Responses;
using Domain.Entities;

namespace Application.UseCases.Assinatura;

internal static class PlanoDoCatalogo
{
    public static PlanoResponse From(Plano plano) =>
        new()
        {
            Nome = plano.Nome,
            MaxUploadMbMes = plano.MaxUploadMbMes,
            MaxVideoMb = plano.MaxVideoMb,
            MaxZipsRetidosMb = plano.MaxZipsRetidosMb,
            MaxRetencaoDias = plano.MaxRetencaoDias,
            ClassePrioridade = plano.ClassePrioridade
        };
}
