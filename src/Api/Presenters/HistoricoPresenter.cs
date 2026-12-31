using System.Globalization;
using Api.ViewModels;
using Application.UseCases.Assinatura.Responses;

namespace Api.Presenters;

public sealed class HistoricoPresenter
{
    public HistoricoViewModel Present(HistoricoResponse historico) =>
        new()
        {
            UserId = historico.UserId,
            Meses = historico.Meses
                .Select(m => new HistoricoMesViewModel
                {
                    Mes = m.Mes.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                    Plano = m.Plano,
                    MaxUploadMbMes = m.MaxUploadMbMes
                })
                .ToList()
        };
}
