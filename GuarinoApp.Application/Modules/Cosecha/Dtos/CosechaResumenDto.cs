namespace GuarinoApp.Application.Modules.Cosecha.Dtos;

public sealed class CosechaResumenDto
{
    public int LoteId { get; init; }
    public string CodigoLote { get; init; } = string.Empty;
    public string Quinta { get; init; } = string.Empty;
    public string Variedad { get; init; } = string.Empty;
    public string Campania { get; init; } = string.Empty;
    public DateTime? FechaInicioEstimada { get; init; }
    public DateTime? FechaFinEstimada { get; init; }
    public decimal KilosPlanificados { get; init; }
    public decimal KilosCosechados { get; init; }
    public decimal AvancePorcentaje => KilosPlanificados <= 0 ? 0 : Math.Clamp(KilosCosechados / KilosPlanificados * 100m, 0m, 100m);
    public decimal? UltimoNdvi { get; init; }
    public DateTime? UltimaObservacionUtc { get; init; }
    public string? DiagnosticoTeledeteccion { get; init; }
    public string EstadoPlan { get; init; } = "Sin plan";
}
