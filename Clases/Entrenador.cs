// ============================================================
//  Entrenador.cs — Modelo de datos del Entrenador
//  Carpeta: Clases/
//  GymManager Pro | Proyecto Universitario
// ============================================================

namespace GymManagerPro.Clases;

public class Entrenador
{
    public int IdEntrenador { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;  // Ej: "Crossfit", "Yoga", "Musculación"
    public string Telefono { get; set; } = string.Empty;
    public string Horario { get; set; } = string.Empty;        // Ej: "Lunes a Viernes 6am-2pm"
    public decimal Sueldo { get; set; }
    public string Estado { get; set; } = "Activo";

    public string NombreCompleto => $"{Nombre} {Apellido}";
}
