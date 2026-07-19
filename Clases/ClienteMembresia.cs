// ============================================================
//  ClienteMembresia.cs — Relación entre Cliente y Membresía
//  Carpeta: Clases/
//  GymManager Pro | Proyecto Universitario
// ============================================================
// Esta clase conecta un Cliente con un tipo de Membresía.
// Guarda las fechas de inicio/fin para controlar vencimientos.
// Es la tabla "intermedia" equivalente a una FK en bases de datos.
// ============================================================

namespace GymManagerPro.Clases;

public class ClienteMembresia
{
    public int Id { get; set; }
    public int IdCliente { get; set; }
    public int IdMembresia { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }

    // "Activa" / "Vencida" / "Cancelada"
    public string Estado { get; set; } = "Activa";

    // --- Propiedades calculadas ---
    // Días restantes antes del vencimiento
    public int DiasRestantes => (FechaFin - DateTime.Today).Days;

    // Verdadero si vence en los próximos 7 días
    public bool PorVencer => DiasRestantes is >= 0 and <= 7;
}
