// ============================================================
//  ReporteService.cs — Servicio de generación de PDFs
//  Carpeta: LogicaNegocio/
//  GymManager Pro | Proyecto Universitario
// ============================================================
// Usa iText7 (NuGet: itext7) para crear PDFs profesionales.
// Genera: reporte de clientes, reporte de pagos/ingresos,
//         reporte de membresías vencidas.
// ============================================================

using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
using GymManagerPro.Clases;

namespace GymManagerPro.LogicaNegocio;

public class ReporteService
{
    // Colores corporativos del reporte
    private static readonly DeviceRgb ColorPrimario = new(70, 120, 255);
    private static readonly DeviceRgb ColorSecundario = new(30, 30, 48);
    private static readonly DeviceRgb ColorTexto = new(40, 40, 40);
    private static readonly DeviceRgb ColorFila = new(240, 243, 255);
    private static readonly DeviceRgb ColorFilaAlt = new(255, 255, 255);

    // ──────────────────────────────────────────────────────────
    //  REPORTE DE CLIENTES
    // ──────────────────────────────────────────────────────────

    /// <summary>
    /// Genera un PDF con la lista de clientes activos.
    /// Devuelve la ruta del archivo generado.
    /// </summary>
    public string GenerarReporteClientes(List<Cliente> clientes, string rutaDestino)
    {
        using var writer = new PdfWriter(rutaDestino);
        using var pdf = new PdfDocument(writer);
        var doc = new Document(pdf, iText.Kernel.Geom.PageSize.A4.Rotate());

        var fuenteTitulo = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
        var fuenteNormal = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

        // Encabezado
        AgregarEncabezado(doc, "Reporte de Clientes", fuenteTitulo);

        // Información del reporte
        doc.Add(new Paragraph($"Total de clientes: {clientes.Count}   |   Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}")
            .SetFont(fuenteNormal).SetFontSize(9).SetFontColor(ColorTextbar()));

        doc.Add(new Paragraph(" "));

        // Tabla
        var tabla = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3, 3, 3, 3, 2, 2, 2 }))
            .UseAllAvailableWidth();

        // Encabezados de tabla
        string[] headers = { "ID", "Nombre", "Apellido", "Cédula", "Teléfono", "Edad", "Sexo", "Estado" };
        foreach (var h in headers)
            tabla.AddHeaderCell(CrearCeldaHeader(h, fuenteTitulo));

        // Filas
        bool alterno = false;
        foreach (var c in clientes)
        {
            var colorFila = alterno ? ColorFila : ColorFilaAlt;
            tabla.AddCell(CrearCelda(c.IdCliente.ToString(), fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(c.Nombre, fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(c.Apellido, fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(c.Cedula, fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(c.Telefono, fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(c.Edad.ToString(), fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(c.Sexo, fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(c.Estado, fuenteNormal, colorFila,
                c.Estado == "Activo" ? new DeviceRgb(30, 160, 80) : new DeviceRgb(200, 50, 50)));
            alterno = !alterno;
        }

        doc.Add(tabla);
        AgregarPiePagina(doc, fuenteNormal);
        doc.Close();

        return rutaDestino;
    }

    // ──────────────────────────────────────────────────────────
    //  REPORTE DE PAGOS / INGRESOS
    // ──────────────────────────────────────────────────────────

    public string GenerarReportePagos(List<Pago> pagos, List<Cliente> clientes,
        string periodo, string rutaDestino)
    {
        using var writer = new PdfWriter(rutaDestino);
        using var pdf = new PdfDocument(writer);
        var doc = new Document(pdf, iText.Kernel.Geom.PageSize.A4.Rotate());

        var fuenteTitulo = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
        var fuenteNormal = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

        AgregarEncabezado(doc, $"Reporte de Ingresos — {periodo}", fuenteTitulo);

        decimal totalIngresos = pagos.Sum(p => p.Monto);

        // Resumen
        var tablResumen = new Table(UnitValue.CreatePercentArray(new float[] { 1, 1, 1 }))
            .UseAllAvailableWidth();
        tablResumen.AddCell(CrearCeldaResumen("Total de pagos", pagos.Count.ToString(), fuenteTitulo, fuenteNormal));
        tablResumen.AddCell(CrearCeldaResumen("Ingresos totales", $"${totalIngresos:N2}", fuenteTitulo, fuenteNormal));
        tablResumen.AddCell(CrearCeldaResumen("Promedio por pago",
            pagos.Count > 0 ? $"${totalIngresos / pagos.Count:N2}" : "$0.00", fuenteTitulo, fuenteNormal));
        doc.Add(tablResumen);
        doc.Add(new Paragraph(" "));

        // Tabla detalle
        var tabla = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3, 3, 2, 2, 3 }))
            .UseAllAvailableWidth();

        string[] headers = { "N° Recibo", "Cliente", "Monto", "Método", "Fecha", "Observaciones" };
        foreach (var h in headers)
            tabla.AddHeaderCell(CrearCeldaHeader(h, fuenteTitulo));

        bool alterno = false;
        foreach (var p in pagos)
        {
            var colorFila = alterno ? ColorFila : ColorFilaAlt;
            var cliente = clientes.FirstOrDefault(c => c.IdCliente == p.IdCliente);
            string nombreCliente = cliente?.NombreCompleto ?? $"Cliente #{p.IdCliente}";

            tabla.AddCell(CrearCelda($"#{p.IdPago:D6}", fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(nombreCliente, fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda($"${p.Monto:N2}", fuenteNormal, colorFila, new DeviceRgb(30, 140, 70)));
            tabla.AddCell(CrearCelda(p.MetodoPago, fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(p.Fecha.ToString("dd/MM/yyyy"), fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(p.Observaciones, fuenteNormal, colorFila));
            alterno = !alterno;
        }

        doc.Add(tabla);
        AgregarPiePagina(doc, fuenteNormal);
        doc.Close();
        return rutaDestino;
    }

    // ──────────────────────────────────────────────────────────
    //  REPORTE DE MEMBRESÍAS VENCIDAS / POR VENCER
    // ──────────────────────────────────────────────────────────

    public string GenerarReporteMembresias(List<ClienteMembresia> membresias,
        List<Cliente> clientes, List<Membresia> tiposMembresia,
        string titulo, string rutaDestino)
    {
        using var writer = new PdfWriter(rutaDestino);
        using var pdf = new PdfDocument(writer);
        var doc = new Document(pdf, iText.Kernel.Geom.PageSize.A4.Rotate());

        var fuenteTitulo = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
        var fuenteNormal = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

        AgregarEncabezado(doc, titulo, fuenteTitulo);

        var tabla = new Table(UnitValue.CreatePercentArray(new float[] { 3, 3, 3, 2, 2, 2 }))
            .UseAllAvailableWidth();

        string[] headers = { "Cliente", "Membresía", "Inicio", "Vencimiento", "Días restantes", "Estado" };
        foreach (var h in headers)
            tabla.AddHeaderCell(CrearCeldaHeader(h, fuenteTitulo));

        bool alterno = false;
        foreach (var cm in membresias)
        {
            var colorFila = alterno ? ColorFila : ColorFilaAlt;
            var cliente = clientes.FirstOrDefault(c => c.IdCliente == cm.IdCliente);
            var tipo = tiposMembresia.FirstOrDefault(m => m.IdMembresia == cm.IdMembresia);

            tabla.AddCell(CrearCelda(cliente?.NombreCompleto ?? "-", fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(tipo?.Nombre ?? "-", fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(cm.FechaInicio.ToString("dd/MM/yyyy"), fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(cm.FechaFin.ToString("dd/MM/yyyy"), fuenteNormal, colorFila));
            tabla.AddCell(CrearCelda(cm.DiasRestantes > 0 ? $"{cm.DiasRestantes} días" : "Vencida",
                fuenteNormal, colorFila,
                cm.DiasRestantes <= 7 ? new DeviceRgb(200, 80, 30) : new DeviceRgb(30, 140, 70)));
            tabla.AddCell(CrearCelda(cm.Estado, fuenteNormal, colorFila));
            alterno = !alterno;
        }

        doc.Add(tabla);
        AgregarPiePagina(doc, fuenteNormal);
        doc.Close();
        return rutaDestino;
    }

    // ──────────────────────────────────────────────────────────
    //  HELPERS DE DISEÑO PDF
    // ──────────────────────────────────────────────────────────

    private void AgregarEncabezado(Document doc, string titulo, PdfFont fuente)
    {
        // Barra de título
        var tabla = new Table(UnitValue.CreatePercentArray(new float[] { 1, 3 })).UseAllAvailableWidth();

        tabla.AddCell(new Cell()
            .Add(new Paragraph("💪\nGymManager\nPro")
                .SetFont(fuente).SetFontSize(11).SetFontColor(ColorNegro())
                .SetTextAlignment(TextAlignment.CENTER))
            .SetBackgroundColor(ColorPrimario)
            .SetPadding(10).SetBorder(iText.Layout.Borders.Border.NO_BORDER));

        tabla.AddCell(new Cell()
            .Add(new Paragraph(titulo)
                .SetFont(fuente).SetFontSize(18).SetFontColor(ColorBlanco()))
            .Add(new Paragraph($"Sistema de Gestión Integral para Gimnasios")
                .SetFont(fuente).SetFontSize(9).SetFontColor(new DeviceRgb(180, 200, 255)))
            .SetBackgroundColor(ColorSecundario)
            .SetPadding(12).SetBorder(iText.Layout.Borders.Border.NO_BORDER)
            .SetVerticalAlignment(VerticalAlignment.MIDDLE));

        doc.Add(tabla);
        doc.Add(new Paragraph($"Generado el {DateTime.Now:dd/MM/yyyy} a las {DateTime.Now:HH:mm}")
            .SetFont(fuente).SetFontSize(8)
            .SetFontColor(new DeviceRgb(120, 120, 140))
            .SetTextAlignment(TextAlignment.RIGHT));
        doc.Add(new Paragraph(" "));
    }

    private void AgregarPiePagina(Document doc, PdfFont fuente)
    {
        doc.Add(new Paragraph(" "));
        doc.Add(new Paragraph("GymManager Pro — Proyecto Universitario | Generado automáticamente")
            .SetFont(fuente).SetFontSize(8)
            .SetFontColor(new DeviceRgb(150, 150, 170))
            .SetTextAlignment(TextAlignment.CENTER));
    }

    private static Cell CrearCeldaHeader(string texto, PdfFont fuente) =>
        new Cell().Add(new Paragraph(texto).SetFont(fuente).SetFontSize(9).SetFontColor(ColorBlanco()))
            .SetBackgroundColor(ColorPrimario)
            .SetPadding(6)
            .SetBorder(iText.Layout.Borders.Border.NO_BORDER);

    private static Cell CrearCelda(string texto, PdfFont fuente, DeviceRgb bgColor,
        DeviceRgb? textColor = null) =>
        new Cell().Add(new Paragraph(texto ?? "")
            .SetFont(fuente).SetFontSize(8)
            .SetFontColor(textColor ?? ColorTexto))
            .SetBackgroundColor(bgColor)
            .SetPadding(5)
            .SetBorder(iText.Layout.Borders.Border.NO_BORDER);

    private static Cell CrearCeldaResumen(string titulo, string valor, PdfFont fuenteTitulo, PdfFont fuenteNormal)
    {
        var cel = new Cell()
            .SetBackgroundColor(ColorSecundario)
            .SetPadding(12)
            .SetBorder(iText.Layout.Borders.Border.NO_BORDER)
            .SetTextAlignment(TextAlignment.CENTER);
        cel.Add(new Paragraph(titulo).SetFont(fuenteNormal).SetFontSize(9).SetFontColor(new DeviceRgb(160, 170, 220)));
        cel.Add(new Paragraph(valor).SetFont(fuenteTitulo).SetFontSize(18).SetFontColor(new DeviceRgb(100, 180, 255)));
        return cel;
    }

    private static DeviceRgb ColorBlanco() => new(255, 255, 255);
    private static DeviceRgb ColorNegro() => new(255, 255, 255);
    private static DeviceRgb ColorTextbar() => new(100, 100, 130);
}
