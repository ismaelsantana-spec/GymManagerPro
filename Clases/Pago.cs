// ============================================================
//  Pago.cs — Registro de pagos realizados
//  Carpeta: Clases/
//  GymManager Pro | Proyecto Universitario
// ============================================================

namespace GymManagerPro.Clases;

public class Pago
{
    public int IdPago { get; set; }
    public int IdCliente { get; set; }
    public int IdClienteMembresia { get; set; }   // Qué membresía se está pagando
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Today;

    // "Efectivo" / "Tarjeta" / "Transferencia"
    public string MetodoPago { get; set; } = "Efectivo";

    public string Observaciones { get; set; } = string.Empty;
}
