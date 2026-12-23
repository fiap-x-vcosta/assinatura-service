using Application.UseCases.Assinatura.Responses;
using MediatR;

namespace Application.UseCases.Assinatura.Queries.ListarPlanos;

public sealed class ListarPlanosQuery : IRequest<IReadOnlyList<PlanoResponse>>
{
}
