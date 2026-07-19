// ============================================================
//  FormReportes.cs — Generación de reportes PDF
//  Carpeta: Presentacion/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using GymManagerPro.AccesoDatos;
using GymManagerPro.LogicaNegocio;

namespace GymManagerPro.Presentacion;

public class FormReportes : Form
{
    private readonly ClienteRepository _repoCliente = new();
    private readonly PagoRepository _repoPago = new();
    private readonly MembresiaRepository _repoMem = new();
    private readonly ClienteMembresiaRepository _repoCM = new();
    private readonly ReporteService _reporteService = new();

    public FormReportes()
    {
        InicializarComponentes();
    }

    private void InicializarComponentes()
    {
        Text = "GymManager Pro — Reportes";
        Size = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 18, 30);
        Font = new Font("Segoe UI", 9.5f);

        var lblTitulo = new Label
        {
            Text = "📊 Generación de Reportes PDF",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(30, 25),
            AutoSize = true
        };
        var lblSub = new Label
        {
            Text = "Selecciona el tipo de reporte y genera el PDF automáticamente.",
            ForeColor = Color.FromArgb(150, 150, 190),
            Location = new Point(30, 60),
            AutoSize = true
        };

        Controls.AddRange(new Control[] { lblTitulo, lblSub });

        // Tarjetas de reportes
        int startY = 110, gap = 130;
        AgregarTarjetaReporte(
            "👥 Reporte de Clientes",
            "Lista completa de todos los clientes registrados con sus datos personales y estado.",
            Color.FromArgb(50, 100, 200),
            new Point(30, startY),
            () => GenerarReporteClientes()
        );
        AgregarTarjetaReporte(
            "💰 Reporte de Ingresos del Mes",
            "Detalle de todos los pagos realizados en el mes actual con totales.",
            Color.FromArgb(40, 150, 80),
            new Point(30, startY + gap),
            () => GenerarReportePagosMes()
        );
        AgregarTarjetaReporte(
            "⚠️ Membresías por Vencer",
            "Clientes cuya membresía vence en los próximos 7 días (requiere renovación).",
            Color.FromArgb(200, 130, 20),
            new Point(30, startY + gap * 2),
            () => GenerarReportePorVencer()
        );
        AgregarTarjetaReporte(
            "❌ Membresías Vencidas",
            "Clientes con membresía vencida que no han renovado.",
            Color.FromArgb(180, 50, 50),
            new Point(30, startY + gap * 3),
            () => GenerarReporteVencidas()
        );
    }

    private void AgregarTarjetaReporte(string titulo, string descripcion, Color color, Point ubicacion, Action accion)
    {
        var card = new Panel
        {
            Location = ubicacion,
            Size = new Size(830, 115),
            BackColor = Color.FromArgb(28, 28, 45)
        };
        card.Paint += (s, e) =>
        {
            using var brush = new SolidBrush(color);
            e.Graphics.FillRectangle(brush, 0, 0, 6, card.Height);
        };

        var icon = new Label
        {
            Text = titulo.Split(' ')[0],
            Font = new Font("Segoe UI", 22),
            Location = new Point(20, 20),
            AutoSize = true,
            ForeColor = color
        };
        var lblTit = new Label
        {
            Text = string.Join(" ", titulo.Split(' ').Skip(1)),
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(65, 18),
            AutoSize = true
        };
        var lblDesc = new Label
        {
            Text = descripcion,
            ForeColor = Color.FromArgb(150, 155, 190),
            Font = new Font("Segoe UI", 9),
            Location = new Point(65, 45),
            Size = new Size(560, 40)
        };

        var btnGen = new Button
        {
            Text = "📄 Generar PDF",
            Location = new Point(640, 35),
            Size = new Size(150, 40),
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnGen.FlatAppearance.BorderSize = 0;
        btnGen.Click += (s, e) => accion();

        card.Controls.AddRange(new Control[] { icon, lblTit, lblDesc, btnGen });
        Controls.Add(card);
    }

    // ──────────────────────────────────────────────────────────
    //  GENERADORES DE REPORTE
    // ──────────────────────────────────────────────────────────

    private void GenerarReporteClientes()
    {
        string ruta = ObtenerRutaGuardado("Reporte_Clientes");
        if (ruta == null!) return;

        var clientes = _repoCliente.ObtenerTodos();
        _reporteService.GenerarReporteClientes(clientes, ruta);
        AbrirPdf(ruta);
    }

    private void GenerarReportePagosMes()
    {
        string ruta = ObtenerRutaGuardado("Reporte_Ingresos_Mes");
        if (ruta == null!) return;

        var pagos = _repoPago.ObtenerTodos()
            .Where(p => p.Fecha.Month == DateTime.Today.Month && p.Fecha.Year == DateTime.Today.Year)
            .ToList();
        var clientes = _repoCliente.ObtenerTodos();
        string periodo = DateTime.Today.ToString("MMMM yyyy", new System.Globalization.CultureInfo("es-ES"));
        _reporteService.GenerarReportePagos(pagos, clientes, periodo, ruta);
        AbrirPdf(ruta);
    }

    private void GenerarReportePorVencer()
    {
        string ruta = ObtenerRutaGuardado("Reporte_Membresias_PorVencer");
        if (ruta == null!) return;

        var membresias = _repoCM.ObtenerPorVencer(7);
        var clientes = _repoCliente.ObtenerTodos();
        var tipos = _repoMem.ObtenerTodos();
        _reporteService.GenerarReporteMembresias(membresias, clientes, tipos,
            "Membresías por Vencer (próximos 7 días)", ruta);
        AbrirPdf(ruta);
    }

    private void GenerarReporteVencidas()
    {
        string ruta = ObtenerRutaGuardado("Reporte_Membresias_Vencidas");
        if (ruta == null!) return;

        var membresias = _repoCM.ObtenerTodos().Where(m => m.Estado == "Vencida").ToList();
        var clientes = _repoCliente.ObtenerTodos();
        var tipos = _repoMem.ObtenerTodos();
        _reporteService.GenerarReporteMembresias(membresias, clientes, tipos,
            "Membresías Vencidas", ruta);
        AbrirPdf(ruta);
    }

    // ──────────────────────────────────────────────────────────
    //  HELPERS
    // ──────────────────────────────────────────────────────────

    private string ObtenerRutaGuardado(string nombreBase)
    {
        using var dlg = new SaveFileDialog
        {
            Title = "Guardar reporte PDF",
            Filter = "PDF|*.pdf",
            FileName = $"{nombreBase}_{DateTime.Now:yyyyMMdd_HHmm}.pdf",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        return dlg.ShowDialog() == DialogResult.OK ? dlg.FileName : null!;
    }

    private void AbrirPdf(string ruta)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(ruta) { UseShellExecute = true });
            MessageBox.Show($"✅ Reporte generado exitosamente.\n\n📄 {ruta}", "PDF Generado",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch
        {
            MessageBox.Show($"PDF generado en:\n{ruta}", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
