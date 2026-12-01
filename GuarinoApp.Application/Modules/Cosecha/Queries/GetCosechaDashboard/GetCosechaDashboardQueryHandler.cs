using GuarinoApp.Application.Common.Interfaces;
using GuarinoApp.Application.Modules.Cosecha.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GuarinoApp.Application.Modules.Cosecha.Queries.GetCosechaDashboard;

public sealed class GetCosechaDashboardQueryHandler : IRequestHandler<GetCosechaDashboardQuery, IReadOnlyList<CosechaResumenDto>>
{
    private readonly IApplicationDbContext _db;
    public GetCosechaDashboardQueryHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<CosechaResumenDto>> Handle(GetCosechaDashboardQuery request, CancellationToken ct)
    {
        var plans = await _db.PlanificacionesCosecha.AsNoTracking()
            .Where(p => !p.IsDeleted && (string.IsNullOrWhiteSpace(request.Campania) || p.Campania == request.Campania))
            .Include(p => p.Lote).ThenInclude(l => l.Quinta)
            .Include(p => p.Lote).ThenInclude(l => l.Variedad)
            .OrderBy(p => p.FechaInicioEstimada)
            .ToListAsync(ct);

        var lotIds = plans.Select(p => p.LoteId).Distinct().ToArray();
        if (lotIds.Length == 0) return Array.Empty<CosechaResumenDto>();

        var actual = await _db.LotesEmboquille.AsNoTracking()
            .Where(x => lotIds.Contains(x.LoteId) && !x.Lote.IsDeleted)
            .GroupBy(x => x.LoteId)
            .Select(g => new { LoteId = g.Key, Kilos = g.Sum(x => x.KilosNetos) })
            .ToDictionaryAsync(x => x.LoteId, x => x.Kilos, ct);

        var observations = await _db.ObservacionesTeledeteccion.AsNoTracking()
            .Where(x => lotIds.Contains(x.LoteId) && !x.IsDeleted && x.EstadoValidacion == "Validada")
            .GroupBy(x => x.LoteId)
            .Select(g => g.OrderByDescending(x => x.CapturadaEnUtc).FirstOrDefault())
            .ToListAsync(ct);

        var latest = observations.Where(x => x != null).ToDictionary(x => x!.LoteId, x => x!);
        return plans.Select(p =>
        {
            latest.TryGetValue(p.LoteId, out var obs);
            actual.TryGetValue(p.LoteId, out var harvested);
            return new CosechaResumenDto
            {
                LoteId = p.LoteId,
                CodigoLote = p.Lote.Codigo,
                Quinta = p.Lote.Quinta.Nombre,
                Variedad = p.Lote.Variedad.Nombre,
                Campania = p.Campania,
                FechaInicioEstimada = p.FechaInicioEstimada,
                FechaFinEstimada = p.FechaFinEstimada,
                KilosPlanificados = p.KilosEstimados,
                KilosCosechados = harvested,
                UltimoNdvi = obs?.Indice == "NDVI" ? obs.ValorIndice : null,
                UltimaObservacionUtc = obs?.CapturadaEnUtc,
                DiagnosticoTeledeteccion = obs?.Diagnostico,
                EstadoPlan = p.Estado
            };
        }).ToList();
    }
}
