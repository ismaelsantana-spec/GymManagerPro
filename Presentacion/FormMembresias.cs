// ============================================================
//  FormMembresias.cs — CRUD de Membresías y Asignación a Clientes
//  Carpeta: Presentacion/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using GymManagerPro.AccesoDatos;
using GymManagerPro.Clases;

namespace GymManagerPro.Presentacion;

public class FormMembresias : Form
{
    private readonly MembresiaRepository _repoMem = new();
    private readonly ClienteMembresiaRepository _repoCM = new();
    private readonly ClienteRepository _repoCliente = new();

    private TabControl tabs = null!;

    public FormMembresias()
    {
        InicializarComponentes();
    }

    private void InicializarComponentes()
    {
        Text = "GymManager Pro — Membresías";
        Size = new Size(1100, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 18, 30);
        Font = new Font("Segoe UI", 9.5f);

        var lblTitulo = new Label
        {
            Text = "🎫 Gestión de Membresías",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(15, 12),
            AutoSize = true
        };

        tabs = new TabControl
        {
            Location = new Point(10, 50),
            Size = new Size(1065, 590),
            DrawMode = TabDrawMode.OwnerDrawFixed,
            ItemSize = new Size(200, 36),
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        tabs.DrawItem += Tabs_DrawItem;

        tabs.TabPages.Add(CrearTabCatalogo());
        tabs.TabPages.Add(CrearTabAsignaciones());

        Controls.AddRange(new Control[] { lblTitulo, tabs });
    }

    // ──────────────────────────────────────────────────────────
    //  TAB 1: Catálogo de tipos de membresía
    // ──────────────────────────────────────────────────────────
    private TabPage CrearTabCatalogo()
    {
        var tab = new TabPage("📋  Catálogo de Membresías") { BackColor = Color.FromArgb(22, 22, 38) };

        var dgv = CrearDgv();
        dgv.Location = new Point(5, 50);
        dgv.Size = new Size(700, 500);

        var panelForm = new Panel
        {
            Location = new Point(715, 5),
            Size = new Size(330, 550),
            BackColor = Color.FromArgb(28, 28, 45)
        };

        // Campos
        TextBox txtNombre = null!, txtDescripcion = null!;
        NumericUpDown nudPrecio = null!, nudDuracion = null!;

        var lTit = new Label { Text = "📝 Datos de la Membresía", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(100, 160, 255), Location = new Point(10, 10), AutoSize = true };

        txtNombre = Campo("Nombre *", 10, 50, panelForm, 310);
        var lPrecio = Etiqueta("Precio ($)", 10, 108);
        nudPrecio = new NumericUpDown { Location = new Point(10, 126), Size = new Size(140, 28), Minimum = 0, Maximum = 9999, DecimalPlaces = 2, BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White };
        var lDur = Etiqueta("Duración (días)", 160, 108);
        nudDuracion = new NumericUpDown { Location = new Point(160, 126), Size = new Size(140, 28), Minimum = 1, Maximum = 365, BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White };
        nudDuracion.Value = 30;
        txtDescripcion = Campo("Descripción", 10, 163, panelForm, 310);

        Membresia? seleccionada = null;
        bool modoEdit = false;

        var btnNuevo = Boton("➕ Nuevo", Color.FromArgb(50, 160, 80), new Point(10, 230), new Size(140, 34));
        var btnGuardar = Boton("💾 Guardar", Color.FromArgb(50, 100, 200), new Point(160, 230), new Size(140, 34));

        void CargarDgv()
        {
            dgv.DataSource = _repoMem.ObtenerTodos().Select(m => new
            {
                m.IdMembresia, m.Nombre, Precio = $"${m.Precio:N2}",
                Duracion = $"{m.Duracion} días", m.Descripcion
            }).ToList();
        }

        btnNuevo.Click += (s, e) =>
        {
            seleccionada = null; modoEdit = false;
            txtNombre.Clear(); nudPrecio.Value = 0; nudDuracion.Value = 30; txtDescripcion.Clear();
        };

        btnGuardar.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { MessageBox.Show("El nombre es obligatorio."); return; }
            var m = new Membresia
            {
                Nombre = txtNombre.Text.Trim(), Precio = nudPrecio.Value,
                Duracion = (int)nudDuracion.Value, Descripcion = txtDescripcion.Text.Trim()
            };
            if (modoEdit && seleccionada != null) { m.IdMembresia = seleccionada.IdMembresia; _repoMem.Actualizar(m); }
            else _repoMem.Agregar(m);
            CargarDgv();
            MessageBox.Show("Membresía guardada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        dgv.SelectionChanged += (s, e) =>
        {
            if (dgv.SelectedRows.Count == 0) return;
            int id = (int)dgv.SelectedRows[0].Cells["IdMembresia"].Value;
            seleccionada = _repoMem.ObtenerPorId(id);
            if (seleccionada == null) return;
            modoEdit = true;
            txtNombre.Text = seleccionada.Nombre;
            nudPrecio.Value = seleccionada.Precio;
            nudDuracion.Value = seleccionada.Duracion;
            txtDescripcion.Text = seleccionada.Descripcion;
        };

        // Botón eliminar
        var btnBuscar = new TextBox { PlaceholderText = "🔍 Buscar...", Location = new Point(5, 10), Size = new Size(250, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        var btnEliminar = Boton("🗑️ Eliminar", Color.FromArgb(180, 40, 40), new Point(260, 8), new Size(110, 30));
        btnEliminar.Click += (s, e) =>
        {
            if (dgv.SelectedRows.Count == 0) return;
            if (MessageBox.Show("¿Eliminar esta membresía?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            { _repoMem.Eliminar((int)dgv.SelectedRows[0].Cells["IdMembresia"].Value); CargarDgv(); }
        };

        panelForm.Controls.AddRange(new Control[] { lTit, lPrecio, nudPrecio, lDur, nudDuracion, btnNuevo, btnGuardar });
        tab.Controls.AddRange(new Control[] { btnBuscar, btnEliminar, dgv, panelForm });
        CargarDgv();
        return tab;
    }

    // ──────────────────────────────────────────────────────────
    //  TAB 2: Asignaciones de membresías a clientes
    // ──────────────────────────────────────────────────────────
    private TabPage CrearTabAsignaciones()
    {
        var tab = new TabPage("👥  Asignar Membresía a Cliente") { BackColor = Color.FromArgb(22, 22, 38) };

        var dgv = CrearDgv();
        dgv.Location = new Point(5, 50);
        dgv.Size = new Size(700, 500);

        var panelForm = new Panel { Location = new Point(715, 5), Size = new Size(330, 550), BackColor = Color.FromArgb(28, 28, 45) };

        var lTit = new Label { Text = "✅ Asignar Membresía", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(100, 160, 255), Location = new Point(10, 10), AutoSize = true };

        var lCliente = Etiqueta("Cliente *", 10, 50);
        var cmbCliente = new ComboBox { Location = new Point(10, 68), Size = new Size(310, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };

        var lMem = Etiqueta("Tipo de Membresía *", 10, 105);
        var cmbMembresia = new ComboBox { Location = new Point(10, 123), Size = new Size(310, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };

        var lInicio = Etiqueta("Fecha de inicio", 10, 160);
        var dtp = new DateTimePicker { Location = new Point(10, 178), Size = new Size(200, 28), Format = DateTimePickerFormat.Short };

        // Info calculada
        var lblInfo = new Label { Text = "", ForeColor = Color.FromArgb(100, 200, 120), Location = new Point(10, 215), Size = new Size(310, 40), Font = new Font("Segoe UI", 9) };

        // Cargar combos
        void CargarCombos()
        {
            cmbCliente.DataSource = _repoCliente.ObtenerActivos()
                .Select(c => new { c.IdCliente, Display = $"{c.NombreCompleto} ({c.Cedula})" }).ToList();
            cmbCliente.DisplayMember = "Display";
            cmbCliente.ValueMember = "IdCliente";

            cmbMembresia.DataSource = _repoMem.ObtenerTodos()
                .Select(m => new { m.IdMembresia, Display = $"{m.Nombre} — ${m.Precio:N2} ({m.Duracion} días)" }).ToList();
            cmbMembresia.DisplayMember = "Display";
            cmbMembresia.ValueMember = "IdMembresia";
        }

        void ActualizarInfo()
        {
            if (cmbMembresia.SelectedValue == null) return;
            int idMem = (int)cmbMembresia.SelectedValue;
            var mem = _repoMem.ObtenerPorId(idMem);
            if (mem == null) return;
            var fin = dtp.Value.AddDays(mem.Duracion);
            lblInfo.Text = $"✅ Vence el: {fin:dd/MM/yyyy}\n📅 Duración: {mem.Duracion} días";
        }

        cmbMembresia.SelectedIndexChanged += (s, e) => ActualizarInfo();
        dtp.ValueChanged += (s, e) => ActualizarInfo();

        void CargarDgvAsig()
        {
            var lista = _repoCM.ObtenerTodos();
            dgv.DataSource = lista.Select(cm => new
            {
                cm.Id,
                Cliente = _repoCliente.ObtenerPorId(cm.IdCliente)?.NombreCompleto ?? "-",
                Membresía = _repoMem.ObtenerPorId(cm.IdMembresia)?.Nombre ?? "-",
                Inicio = cm.FechaInicio.ToString("dd/MM/yyyy"),
                Vencimiento = cm.FechaFin.ToString("dd/MM/yyyy"),
                cm.DiasRestantes,
                cm.Estado
            }).ToList();
        }

        var btnAsignar = Boton("✅ Asignar", Color.FromArgb(50, 160, 80), new Point(10, 265), new Size(150, 36));
        btnAsignar.Click += (s, e) =>
        {
            if (cmbCliente.SelectedValue == null || cmbMembresia.SelectedValue == null) { MessageBox.Show("Selecciona cliente y membresía."); return; }
            int idCliente = (int)cmbCliente.SelectedValue;
            int idMem = (int)cmbMembresia.SelectedValue;
            var mem = _repoMem.ObtenerPorId(idMem);
            if (mem == null) return;

            var cm = new ClienteMembresia
            {
                IdCliente = idCliente, IdMembresia = idMem,
                FechaInicio = dtp.Value.Date,
                FechaFin = dtp.Value.Date.AddDays(mem.Duracion),
                Estado = "Activa"
            };
            _repoCM.Agregar(cm);
            CargarDgvAsig();
            MessageBox.Show($"Membresía '{mem.Nombre}' asignada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        var btnBuscarAsig = new TextBox { PlaceholderText = "🔍 Buscar...", Location = new Point(5, 10), Size = new Size(250, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

        panelForm.Controls.AddRange(new Control[] { lTit, lCliente, cmbCliente, lMem, cmbMembresia, lInicio, dtp, lblInfo, btnAsignar });
        tab.Controls.AddRange(new Control[] { btnBuscarAsig, dgv, panelForm });

        CargarCombos();
        CargarDgvAsig();
        return tab;
    }

    // ── Helpers ──────────────────────────────────────────────
    private void Tabs_DrawItem(object? sender, DrawItemEventArgs e)
    {
        var g = e.Graphics;
        var tab = tabs.TabPages[e.Index];
        bool sel = e.Index == tabs.SelectedIndex;
        g.FillRectangle(new SolidBrush(sel ? Color.FromArgb(50, 80, 160) : Color.FromArgb(28, 28, 45)), e.Bounds);
        g.DrawString(tab.Text, new Font("Segoe UI", 9, FontStyle.Bold), Brushes.White,
            e.Bounds, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
    }

    private DataGridView CrearDgv() => new()
    {
        BackgroundColor = Color.FromArgb(22, 22, 38), BorderStyle = BorderStyle.None,
        ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false, AllowUserToAddRows = false, RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(35, 35, 55), ForeColor = Color.FromArgb(150, 180, 255), Font = new Font("Segoe UI", 9, FontStyle.Bold), SelectionBackColor = Color.FromArgb(35, 35, 55) },
        DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(28, 28, 45), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(60, 90, 180), SelectionForeColor = Color.White },
        AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(32, 32, 50), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(60, 90, 180) }
    };

    private TextBox Campo(string etiqueta, int x, int y, Panel p, int ancho)
    {
        p.Controls.Add(Etiqueta(etiqueta, x, y));
        var t = new TextBox { Location = new Point(x, y + 18), Size = new Size(ancho, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        p.Controls.Add(t); return t;
    }

    private Label Etiqueta(string txt, int x, int y) => new() { Text = txt, ForeColor = Color.FromArgb(180, 180, 210), Location = new Point(x, y), AutoSize = true };
    private Button Boton(string txt, Color color, Point loc, Size size)
    {
        var b = new Button { Text = txt, Location = loc, Size = size, BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0; return b;
    }
}
