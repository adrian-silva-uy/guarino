using GuarinoApp.Domain.Shared;

namespace GuarinoApp.Domain.Entities;

/// <summary>Metadatos y métricas derivadas de una escena satelital o vuelo de dron.</summary>
public sealed class ObservacionTeledeteccion : BaseEntity
{
    public int LoteId { get; set; }
    public DateTime CapturadaEnUtc { get; set; }
    public string Fuente { get; set; } = string.Empty;
    public string Indice { get; set; } = "NDVI";
    public decimal ValorIndice { get; set; }
    public decimal? CoberturaNubesPorcentaje { get; set; }
    public decimal? ResolucionMetros { get; set; }
    public decimal? Confianza { get; set; }
    public string? RecursoUri { get; set; }
    public string? Diagnostico { get; set; }
    public string EstadoValidacion { get; set; } = "Pendiente";
    public virtual Lote Lote { get; set; } = null!;
}
