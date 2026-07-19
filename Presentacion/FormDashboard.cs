// ============================================================
//  FormDashboard.cs — Pantalla principal del sistema
//  Carpeta: Presentacion/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using GymManagerPro.AccesoDatos;
using GymManagerPro.Clases;
using ScottPlot.WinForms;   // Solo FormsPlot — evita conflictos con Label, Font, etc.

namespace GymManagerPro.Presentacion;

public class FormDashboard : Form
{
    private readonly Usuario _usuarioActual;

    private readonly ClienteRepository            _clienteRepo    = new();
    private readonly PagoRepository               _pagoRepo       = new();
    private readonly ClienteMembresiaRepository   _cmRepo         = new();
    private readonly EntrenadorRepository         _entrenadorRepo = new();

    private FlowLayoutPanel panelTarjetas  = null!;
    private Panel           panelContenido = null!;
    private FormsPlot?      graficaIngresos;

    public FormDashboard(Usuario usuario)
    {
        _usuarioActual = usuario;
        _cmRepo.ActualizarEstadosVencidos();
        InicializarComponentes();
        CargarEstadisticas();
        CargarGrafica();
        VerificarAlertas();
    }

    // ──────────────────────────────────────────────────────────
    //  UI
    // ──────────────────────────────────────────────────────────
    private void InicializarComponentes()
    {
        Text            = $"GymManager Pro — Dashboard | {_usuarioActual.NombreCompleto} ({_usuarioActual.Rol})";
        Size            = new Size(1200, 750);
        StartPosition   = FormStartPosition.CenterScreen;
        BackColor       = Color.FromArgb(18, 18, 30);
        Font            = new Font("Segoe UI", 9.5f);
        MinimumSize     = new Size(1000, 650);

        // ── Panel lateral de navegación ──────────────────────
        var panelNav = new Panel
        {
            Dock      = DockStyle.Left,
            Width     = 210,
            BackColor = Color.FromArgb(22, 22, 38)
        };

        var lblLogo = new Label
        {
            Text      = "💪",
            Font      = new Font("Segoe UI", 28),
            ForeColor = Color.FromArgb(100, 160, 255),
            Location  = new Point(15, 15),
            AutoSize  = true
        };
        var lblAppName = new Label
        {
            Text      = "GymManager\nPro",
            Font      = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Color.White,
            Location  = new Point(55, 15),
            AutoSize  = true
        };
        var sepLine = new Panel
        {
            Location  = new Point(0, 68),
            Size      = new Size(210, 1),
            BackColor = Color.FromArgb(50, 50, 80)
        };
        panelNav.Controls.AddRange(new Control[] { lblLogo, lblAppName, sepLine });

        var lblUserInfo = new Label
        {
            Text      = $"👤 {_usuarioActual.NombreCompleto}\n🔑 {_usuarioActual.Rol}",
            Font      = new Font("Segoe UI", 8),
            ForeColor = Color.FromArgb(130, 140, 180),
            Location  = new Point(10, 75),
            Size      = new Size(190, 35)
        };
        var sep2 = new Panel
        {
            Location  = new Point(0, 113),
            Size      = new Size(210, 1),
            BackColor = Color.FromArgb(50, 50, 80)
        };
        panelNav.Controls.AddRange(new Control[] { lblUserInfo, sep2 });

        // Botones de navegación
        (string icono, string texto, Action accion)[] modulos =
        {
            ("🏠", "Dashboard",    () => { }),
            ("👥", "Clientes",     () => AbrirModulo(new FormClientes())),
            ("🏋️", "Entrenadores", () => AbrirModulo(new FormEntrenadores())),
            ("🎫", "Membresías",   () => AbrirModulo(new FormMembresias())),
            ("💳", "Pagos",        () => AbrirModulo(new FormPagos())),
            ("📋", "Rutinas",      () => AbrirModulo(new FormRutinas())),
            ("📊", "Reportes",     () => AbrirModulo(new FormReportes())),
            ("⚙️", "Configuración",() => AbrirModulo(new FormConfiguracion())),
        };

        for (int i = 0; i < modulos.Length; i++)
        {
            int idx = i;
            var (icono, texto, accion) = modulos[i];
            var btn = new Button
            {
                Text      = $"  {icono}  {texto}",
                Size      = new Size(210, 46),
                Location  = new Point(0, 120 + idx * 48),
                FlatStyle = FlatStyle.Flat,
                BackColor = idx == 0 ? Color.FromArgb(50, 80, 160) : Color.Transparent,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(10, 0, 0, 0),
                Cursor    = Cursors.Hand,
                Font      = new Font("Segoe UI", 10)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => { if (idx != 0) btn.BackColor = Color.FromArgb(40, 50, 100); };
            btn.MouseLeave += (s, e) => { if (idx != 0) btn.BackColor = Color.Transparent; };
            btn.Click      += (s, e) => accion();
            panelNav.Controls.Add(btn);
        }

        var btnSalir = new Button
        {
            Text      = "  🚪  Cerrar sesión",
            Size      = new Size(210, 44),
            Dock      = DockStyle.Bottom,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(140, 30, 30),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding   = new Padding(10, 0, 0, 0),
            Font      = new Font("Segoe UI", 10),
            Cursor    = Cursors.Hand
        };
        btnSalir.FlatAppearance.BorderSize = 0;
        btnSalir.Click += (s, e) => { new FormLogin().Show(); Close(); };
        panelNav.Controls.Add(btnSalir);

        // ── Área de contenido ────────────────────────────────
        panelContenido = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

        var lblBienvenida = new Label
        {
            Text      = $"Bienvenido, {_usuarioActual.NombreCompleto}",
            Font      = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.White,
            Location  = new Point(20, 18),
            AutoSize  = true
        };
        var lblFecha = new Label
        {
            Text      = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy",
                            new System.Globalization.CultureInfo("es-ES")),
            Font      = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(130, 140, 180),
            Location  = new Point(20, 52),
            AutoSize  = true
        };

        panelTarjetas = new FlowLayoutPanel
        {
            Location      = new Point(20, 80),
            Size          = new Size(950, 160),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents  = false
        };

        var lblGraf = new Label
        {
            Text      = "📈 Ingresos de los últimos 6 meses",
            Font      = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.FromArgb(150, 180, 255),
            Location  = new Point(20, 248),
            AutoSize  = true
        };

        graficaIngresos = new FormsPlot
        {
            Location = new Point(20, 275),
            Size     = new Size(950, 300)
        };

        panelContenido.Controls.AddRange(new Control[]
            { lblBienvenida, lblFecha, panelTarjetas, lblGraf, graficaIngresos });

        Controls.AddRange(new Control[] { panelContenido, panelNav });
    }

    // ──────────────────────────────────────────────────────────
    //  ESTADÍSTICAS
    // ──────────────────────────────────────────────────────────
    private void CargarEstadisticas()
    {
        panelTarjetas.Controls.Clear();

        int     totalClientes     = _clienteRepo.ObtenerActivos().Count;
        int     membresiasActivas = _cmRepo.TotalActivas();
        decimal ingresosMes       = _pagoRepo.IngresosMes(DateTime.Today.Month, DateTime.Today.Year);
        int     totalEntrenadores = _entrenadorRepo.ObtenerActivos().Count;
        int     porVencer         = _cmRepo.ObtenerPorVencer(7).Count;

        AgregarTarjeta("👥", "Clientes Activos",   totalClientes.ToString(),     Color.FromArgb(60,  100, 200), "clientes registrados");
        AgregarTarjeta("🎫", "Membresías Activas", membresiasActivas.ToString(), Color.FromArgb(40,  160, 100), $"{porVencer} por vencer");
        AgregarTarjeta("💰", "Ingresos del Mes",   $"${ingresosMes:N2}",         Color.FromArgb(200, 130, 30),  $"Hoy: ${_pagoRepo.IngresosHoy():N2}");
        AgregarTarjeta("🏋️", "Entrenadores",       totalEntrenadores.ToString(), Color.FromArgb(140, 60,  180), "activos en el sistema");
    }

    private void AgregarTarjeta(string icono, string titulo, string valor, Color color, string subtexto)
    {
        var card = new Panel
        {
            Size      = new Size(225, 140),
            Margin    = new Padding(0, 0, 16, 0),
            BackColor = Color.FromArgb(28, 28, 48),
            Cursor    = Cursors.Default
        };

        card.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                new Rectangle(0, 0, card.Width, 5), color, Color.Transparent,
                System.Drawing.Drawing2D.LinearGradientMode.Horizontal);
            g.FillRectangle(brush, 0, 0, card.Width, 4);
        };

        var lblIcn = new Label { Text = icono,    Font = new Font("Segoe UI", 22),              ForeColor = color,                          Location = new Point(12,  15), AutoSize = true };
        var lblTit = new Label { Text = titulo,   Font = new Font("Segoe UI", 8.5f),            ForeColor = Color.FromArgb(150, 155, 195),  Location = new Point(12,  58), AutoSize = true };
        var lblVal = new Label { Text = valor,    Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.White,                 Location = new Point(10,  75), AutoSize = true };
        var lblSub = new Label { Text = subtexto, Font = new Font("Segoe UI", 7.5f),            ForeColor = Color.FromArgb(120, 125, 165),  Location = new Point(12, 113), AutoSize = true };

        card.Controls.AddRange(new Control[] { lblIcn, lblTit, lblVal, lblSub });
        panelTarjetas.Controls.Add(card);
    }

    // ──────────────────────────────────────────────────────────
    //  GRÁFICA (ScottPlot 5.x)
    // ──────────────────────────────────────────────────────────
    private void CargarGrafica()
    {
        if (graficaIngresos == null) return;
        try
        {
            graficaIngresos.Plot.Clear();

            // Fondo oscuro — API ScottPlot 5.x
            graficaIngresos.Plot.FigureBackground.Color = new ScottPlot.Color(28, 28, 48);
            graficaIngresos.Plot.DataBackground.Color   = new ScottPlot.Color(22, 22, 38);

            var meses     = Enumerable.Range(0, 6).Select(i => DateTime.Today.AddMonths(-5 + i)).ToList();
            double[] posX = Enumerable.Range(0, 6).Select(i => (double)i).ToArray();
            double[] ingresos  = meses.Select(m => (double)_pagoRepo.IngresosMes(m.Month, m.Year)).ToArray();
            string[] etiquetas = meses.Select(m => m.ToString("MMM", new System.Globalization.CultureInfo("es-ES"))).ToArray();

            var barras  = graficaIngresos.Plot.Add.Bars(posX, ingresos);
            barras.Color = new ScottPlot.Color(70, 130, 255);

            graficaIngresos.Plot.Axes.Bottom.TickGenerator =
                new ScottPlot.TickGenerators.NumericManual(posX, etiquetas);

            graficaIngresos.Plot.XLabel("Mes");
            graficaIngresos.Plot.YLabel("Ingresos ($)");
            graficaIngresos.Plot.Title("Ingresos por Mes");
            graficaIngresos.Refresh();
        }
        catch { /* ScottPlot silenciado si hay error de render */ }
    }

    // ──────────────────────────────────────────────────────────
    //  ALERTAS AL INICIAR
    // ──────────────────────────────────────────────────────────
    private void VerificarAlertas()
    {
        var cumpleaneros = _clienteRepo.ObtenerCumpleanosHoy();
        if (cumpleaneros.Count > 0)
        {
            string nombres = string.Join(", ", cumpleaneros.Select(c => c.NombreCompleto));
            MessageBox.Show($"🎂 ¡Cumpleaños hoy!\n\n{nombres}",
                "Cumpleaños", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        var porVencer = _cmRepo.ObtenerPorVencer(7);
        if (porVencer.Count > 0)
            MessageBox.Show(
                $"⚠️ {porVencer.Count} membresía(s) vencen en los próximos 7 días.\n\nRevisa el módulo de Membresías.",
                "Membresías por vencer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void AbrirModulo(Form formulario)
    {
        formulario.StartPosition = FormStartPosition.CenterScreen;
        formulario.ShowDialog();
        CargarEstadisticas();
        CargarGrafica();
    }
}
