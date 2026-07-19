// ============================================================
//  Rutina.cs — Rutina de ejercicio asignada a un cliente
//  Carpeta: Clases/
//  GymManager Pro | Proyecto Universitario
// ============================================================

namespace GymManagerPro.Clases;

public class Rutina
{
    public int IdRutina { get; set; }
    public int IdCliente { get; set; }
    public int IdEntrenador { get; set; }

    // Día de la semana: "Lunes", "Martes", etc.
    public string Dia { get; set; } = string.Empty;

    public string Ejercicio { get; set; } = string.Empty;   // Ej: "Press de banca"
    public int Series { get; set; }                          // Ej: 4
    public int Repeticiones { get; set; }                    // Ej: 12
    public string Observaciones { get; set; } = string.Empty;
}
