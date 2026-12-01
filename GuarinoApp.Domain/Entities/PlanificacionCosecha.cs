using GuarinoApp.Domain.Shared;

namespace GuarinoApp.Domain.Entities;

/// <summary>Plan operativo de cosecha asociado a un lote y su campaña.</summary>
public sealed class PlanificacionCosecha : BaseEntity
{
    public int LoteId { get; set; }
    public string Campania { get; set; } = string.Empty;
    public DateTime FechaInicioEstimada { get; set; }
    public DateTime FechaFinEstimada { get; set; }
    public decimal KilosEstimados { get; set; }
    public string Estado { get; set; } = "Planificada";
    public string? Prioridad { get; set; }
    public string? RecomendacionAgronomica { get; set; }
    public string FuenteEstimacion { get; set; } = "Manual";
    public decimal? ConfianzaEstimacion { get; set; }
    public virtual Lote Lote { get; set; } = null!;
}
