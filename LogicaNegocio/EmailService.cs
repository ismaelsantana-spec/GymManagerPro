// ============================================================
//  EmailService.cs — Servicio de envío de correos electrónicos
//  Carpeta: LogicaNegocio/
//  GymManager Pro | Proyecto Universitario
// ============================================================
// Usa System.Net.Mail que viene incluido en .NET 8.
// Envía correos vía SMTP (Gmail, Outlook, etc.)
//
// CONFIGURACIÓN GMAIL:
//   Servidor: smtp.gmail.com  Puerto: 587
//   Requiere "Contraseña de aplicación" (no la contraseña normal)
//   Actívala en: Cuenta Google → Seguridad → Verificación 2 pasos → Contraseñas de app
// ============================================================

using System.Net;
using System.Net.Mail;
using GymManagerPro.Clases;

namespace GymManagerPro.LogicaNegocio;

public class EmailService
{
    // ── Configuración SMTP (se carga desde ConfiguracionEmail.json) ──
    private ConfiguracionEmail _config;

    public EmailService(ConfiguracionEmail config)
    {
        _config = config;
    }

    // ──────────────────────────────────────────────────────────
    //  MÉTODO BASE: Enviar un correo
    // ──────────────────────────────────────────────────────────

    /// <summary>
    /// Envía un correo electrónico. Devuelve true si tuvo éxito.
    /// </summary>
    public bool EnviarCorreo(string destinatario, string asunto, string cuerpoHtml)
    {
        if (!_config.Habilitado)
            return false;

        try
        {
            using var cliente = new SmtpClient(_config.ServidorSmtp, _config.Puerto)
            {
                EnableSsl = _config.UsarSsl,
                Credentials = new NetworkCredential(_config.CorreoRemitente, _config.Contrasena),
                Timeout = 10000  // 10 segundos de timeout
            };

            using var mensaje = new MailMessage
            {
                From = new MailAddress(_config.CorreoRemitente, "GymManager Pro"),
                Subject = asunto,
                Body = cuerpoHtml,
                IsBodyHtml = true
            };
            mensaje.To.Add(destinatario);

            cliente.Send(mensaje);
            return true;
        }
        catch (Exception ex)
        {
            // En producción se podría guardar en un log
            Console.WriteLine($"Error al enviar correo: {ex.Message}");
            return false;
        }
    }

    // ──────────────────────────────────────────────────────────
    //  PLANTILLAS DE CORREO
    // ──────────────────────────────────────────────────────────

    /// <summary>
    /// Envía aviso de membresía por vencer a un cliente.
    /// </summary>
    public bool EnviarAvisoVencimiento(Cliente cliente, int diasRestantes, DateTime fechaVencimiento)
    {
        string asunto = $"⚠️ Tu membresía vence en {diasRestantes} día(s) — GymManager Pro";
        string cuerpo = PlantillaVencimiento(cliente.NombreCompleto, diasRestantes, fechaVencimiento);
        return EnviarCorreo(cliente.Correo, asunto, cuerpo);
    }

    /// <summary>
    /// Envía felicitación de cumpleaños al cliente.
    /// </summary>
    public bool EnviarFelicitacionCumpleanos(Cliente cliente)
    {
        string asunto = $"🎂 ¡Feliz Cumpleaños, {cliente.Nombre}! — GymManager Pro";
        string cuerpo = PlantillaCumpleanos(cliente.NombreCompleto);
        return EnviarCorreo(cliente.Correo, asunto, cuerpo);
    }

    /// <summary>
    /// Envía comprobante de pago al cliente.
    /// </summary>
    public bool EnviarComprobantePago(Cliente cliente, Pago pago, string nombreMembresia)
    {
        string asunto = "✅ Comprobante de pago — GymManager Pro";
        string cuerpo = PlantillaComprobantePago(cliente.NombreCompleto, pago, nombreMembresia);
        return EnviarCorreo(cliente.Correo, asunto, cuerpo);
    }

    // ──────────────────────────────────────────────────────────
    //  PLANTILLAS HTML
    // ──────────────────────────────────────────────────────────

    private static string PlantillaVencimiento(string nombre, int dias, DateTime fecha) => $@"
    <div style='font-family:Segoe UI,Arial;max-width:600px;margin:auto;background:#1a1a2e;color:#fff;border-radius:12px;overflow:hidden'>
      <div style='background:linear-gradient(135deg,#4a7cdc,#2d5aa0);padding:30px;text-align:center'>
        <h1 style='margin:0;font-size:28px'>💪 GymManager Pro</h1>
        <p style='margin:8px 0 0;opacity:.8'>Sistema de Gestión Integral</p>
      </div>
      <div style='padding:30px'>
        <h2 style='color:#f0b429'>⚠️ Membresía por vencer</h2>
        <p>Hola <strong>{nombre}</strong>,</p>
        <p>Te informamos que tu membresía en el gimnasio vencerá en <strong style='color:#f0b429'>{dias} día(s)</strong>, el día <strong>{fecha:dd/MM/yyyy}</strong>.</p>
        <p>Renueva tu membresía a tiempo para seguir disfrutando de todos nuestros servicios sin interrupciones.</p>
        <div style='background:#2a2a4a;border-radius:8px;padding:15px;margin:20px 0'>
          <p style='margin:0;color:#a0b4ff'>📞 Contáctanos para renovar tu membresía y continuar entrenando.</p>
        </div>
        <p style='color:#888;font-size:12px'>Este es un mensaje automático de GymManager Pro. Por favor no respondas a este correo.</p>
      </div>
    </div>";

    private static string PlantillaCumpleanos(string nombre) => $@"
    <div style='font-family:Segoe UI,Arial;max-width:600px;margin:auto;background:#1a1a2e;color:#fff;border-radius:12px;overflow:hidden'>
      <div style='background:linear-gradient(135deg,#f093fb,#f5576c);padding:30px;text-align:center'>
        <h1 style='margin:0;font-size:40px'>🎂</h1>
        <h2 style='margin:10px 0 0'>¡Feliz Cumpleaños!</h2>
      </div>
      <div style='padding:30px;text-align:center'>
        <p style='font-size:18px'>Hola <strong>{nombre}</strong>,</p>
        <p>Todo el equipo de <strong>GymManager Pro</strong> te desea un feliz cumpleaños lleno de salud, energía y metas alcanzadas. 💪</p>
        <p>¡Sigue esforzándote, hoy es tu día!</p>
        <p style='color:#888;font-size:12px'>Con cariño, tu equipo del gimnasio 🏋️</p>
      </div>
    </div>";

    private static string PlantillaComprobantePago(string nombre, Pago pago, string membresia) => $@"
    <div style='font-family:Segoe UI,Arial;max-width:600px;margin:auto;background:#1a1a2e;color:#fff;border-radius:12px;overflow:hidden'>
      <div style='background:linear-gradient(135deg,#43e97b,#38f9d7);padding:30px;text-align:center'>
        <h1 style='margin:0;color:#1a1a2e'>✅ Pago Confirmado</h1>
      </div>
      <div style='padding:30px'>
        <p>Hola <strong>{nombre}</strong>, recibimos tu pago correctamente.</p>
        <table style='width:100%;border-collapse:collapse;margin:20px 0'>
          <tr style='background:#2a2a4a'><td style='padding:10px'>Membresía</td><td style='padding:10px;text-align:right'>{membresia}</td></tr>
          <tr><td style='padding:10px'>Monto</td><td style='padding:10px;text-align:right;color:#43e97b;font-weight:bold'>${pago.Monto:N2}</td></tr>
          <tr style='background:#2a2a4a'><td style='padding:10px'>Método de pago</td><td style='padding:10px;text-align:right'>{pago.MetodoPago}</td></tr>
          <tr><td style='padding:10px'>Fecha</td><td style='padding:10px;text-align:right'>{pago.Fecha:dd/MM/yyyy}</td></tr>
          <tr style='background:#2a2a4a'><td style='padding:10px'>N° Recibo</td><td style='padding:10px;text-align:right'>#{pago.IdPago:D6}</td></tr>
        </table>
        <p style='color:#888;font-size:12px'>Comprobante generado automáticamente por GymManager Pro.</p>
      </div>
    </div>";
}

// ── Clase de configuración de email ─────────────────────────
public class ConfiguracionEmail
{
    public bool Habilitado { get; set; } = false;
    public string ServidorSmtp { get; set; } = "smtp.gmail.com";
    public int Puerto { get; set; } = 587;
    public bool UsarSsl { get; set; } = true;
    public string CorreoRemitente { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;    // Contraseña de aplicación
    public string NombreRemitente { get; set; } = "GymManager Pro";
}
