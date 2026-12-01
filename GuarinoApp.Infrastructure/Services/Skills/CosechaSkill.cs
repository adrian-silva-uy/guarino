using GuarinoApp.Application.Common;
using GuarinoApp.Application.Common.Interfaces;
using GuarinoApp.Application.Modules.Cosecha.Queries.GetCosechaDashboard;
using MediatR;
using System.Globalization;

namespace GuarinoApp.Infrastructure.Services.Skills;

public sealed class CosechaSkill : ISkill
{
    private readonly IMediator _mediator;
    public CosechaSkill(IMediator mediator) => _mediator = mediator;
    public string Name => "cosecha_inteligente";
    public string Description => "Planificación, avance real, ventanas de cosecha y observaciones satelitales validadas por lote.";
    public IReadOnlyCollection<string> Ejemplos => new[] { "¿Qué lotes conviene cosechar esta semana?", "Compará kilos planificados y cosechados", "¿Qué lotes tienen alertas satelitales?" };
    public IReadOnlyCollection<string> Keywords => new[] { "cosecha", "cosechar", "cosechado", "cosechados", "plan de cosecha", "planificacion de cosecha", "ndvi", "satelite", "satelital", "dron", "teledeteccion", "vigor vegetativo", "madurez de cultivo" };
    public IReadOnlyCollection<string> RolesPermitidos => RoleNames.Todos;
    public async Task<SkillOutput> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var rows = await _mediator.Send(new GetCosechaDashboardQuery(), cancellationToken);
        if (rows.Count == 0) return SkillOutput.Ok("No hay planificaciones de cosecha cargadas. No se estiman lotes ni rendimientos sin datos registrados.");
        var lines = rows.Take(30).Select(x =>
            $"- Lote {x.CodigoLote} · {x.Quinta} · {x.Variedad} · campaña {x.Campania}: plan {x.KilosPlanificados.ToString("N0", CultureInfo.InvariantCulture)} kg, real {x.KilosCosechados.ToString("N0", CultureInfo.InvariantCulture)} kg ({x.AvancePorcentaje.ToString("N1", CultureInfo.InvariantCulture)}% del plan), estado {x.EstadoPlan}, NDVI validado {(x.UltimoNdvi?.ToString("0.000", CultureInfo.InvariantCulture) ?? "sin dato")}, observación {x.DiagnosticoTeledeteccion ?? "sin diagnóstico"}");
        return SkillOutput.Ok("Estado de cosecha basado en registros reales:\n" + string.Join("\n", lines));
    }
}