using GuarinoApp.Application.Modules.Cosecha.Dtos;
using MediatR;

namespace GuarinoApp.Application.Modules.Cosecha.Queries.GetCosechaDashboard;

public sealed record GetCosechaDashboardQuery(string? Campania = null) : IRequest<IReadOnlyList<CosechaResumenDto>>;
