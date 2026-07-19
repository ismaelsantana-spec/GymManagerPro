// ============================================================
//  Membresia.cs — Catálogo de tipos de membresía
//  Carpeta: Clases/
//  GymManager Pro | Proyecto Universitario
// ============================================================
// Representa los TIPOS de membresía disponibles (no la asignación a un cliente).
// Ejemplos: Mensual $30, Trimestral $80, Semestral $150, Anual $280.
// ============================================================

namespace GymManagerPro.Clases;

public class Membresia
{
    public int IdMembresia { get; set; }
    public string Nombre { get; set; } = string.Empty;     // "Mensual", "Trimestral", etc.
    public decimal Precio { get; set; }
    public int Duracion { get; set; }                       // Duración en días (30, 90, 180, 365)
    public string Descripcion { get; set; } = string.Empty;
}
