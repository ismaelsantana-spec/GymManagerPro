// ============================================================
//  FormRutinas.cs — Asignación de rutinas por cliente y día
//  Carpeta: Presentacion/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using GymManagerPro.AccesoDatos;
using GymManagerPro.Clases;

namespace GymManagerPro.Presentacion;

public class FormRutinas : Form
{
    private readonly RutinaRepository _repoRutina = new();
    private readonly ClienteRepository _repoCliente = new();
    private readonly EntrenadorRepository _repoEntrenador = new();

    private DataGridView dgv = null!;
    private ComboBox cmbFiltroCliente = null!, cmbFiltroDia = null!;

    public FormRutinas()
    {
        InicializarComponentes();
        CargarGrilla();
    }

    private void InicializarComponentes()
    {
        Text = "GymManager Pro — Rutinas de Entrenamiento";
        Size = new Size(1150, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 18, 30);
        Font = new Font("Segoe UI", 9.5f);

        // Barra superior
        var panelTop = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(25, 25, 42) };
        panelTop.Controls.Add(new Label { Text = "📋 Rutinas de Entrenamiento", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White, Location = new Point(15, 18), AutoSize = true });

        // Filtros
        panelTop.Controls.Add(Etiqueta("Cliente:", 310, 10));
        cmbFiltroCliente = new ComboBox { Location = new Point(360, 17), Size = new Size(200, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbFiltroCliente.SelectedIndexChanged += (s, e) => CargarGrilla();

        panelTop.Controls.Add(Etiqueta("Día:", 575, 10));
        cmbFiltroDia = new ComboBox { Location = new Point(605, 17), Size = new Size(130, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbFiltroDia.Items.Add("Todos");
        cmbFiltroDia.Items.AddRange(new object[] { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" });
        cmbFiltroDia.SelectedIndex = 0;
        cmbFiltroDia.SelectedIndexChanged += (s, e) => CargarGrilla();

        var btnNuevo = Boton("➕ Nueva Rutina", Color.FromArgb(50, 160, 80), new Point(750, 15), new Size(140, 30));
        var btnEliminar = Boton("🗑️ Eliminar", Color.FromArgb(200, 50, 50), new Point(898, 15), new Size(110, 30));
        btnNuevo.Click += (s, e) => AbrirFormNuevaRutina();
        btnEliminar.Click += (s, e) => EliminarRutina();

        panelTop.Controls.AddRange(new Control[] { cmbFiltroCliente, cmbFiltroDia, btnNuevo, btnEliminar });

        // DataGridView
        dgv = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.FromArgb(22, 22, 38), BorderStyle = BorderStyle.None,
            ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false, AllowUserToAddRows = false, RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(35, 35, 55), ForeColor = Color.FromArgb(150, 180, 255), Font = new Font("Segoe UI", 9, FontStyle.Bold), SelectionBackColor = Color.FromArgb(35, 35, 55) },
            DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(28, 28, 45), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(60, 90, 180), SelectionForeColor = Color.White },
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(32, 32, 50), ForeColor = Color.White }
        };

        Controls.AddRange(new Control[] { dgv, panelTop });

        // Cargar combo de clientes
        var clientesTodos = new List<object> { new { IdCliente = 0, Display = "— Todos los clientes —" } };
        clientesTodos.AddRange(_repoCliente.ObtenerActivos().Select(c => (object)new { c.IdCliente, Display = c.NombreCompleto }));
        cmbFiltroCliente.DataSource = clientesTodos;
        cmbFiltroCliente.DisplayMember = "Display";
        cmbFiltroCliente.ValueMember = "IdCliente";
    }

    private void CargarGrilla()
    {
        var todas = _repoRutina.ObtenerTodos();

        if (cmbFiltroCliente.SelectedValue is int idCliente && idCliente > 0)
            todas = todas.Where(r => r.IdCliente == idCliente).ToList();

        if (cmbFiltroDia.SelectedItem?.ToString() != "Todos")
            todas = todas.Where(r => r.Dia == cmbFiltroDia.SelectedItem?.ToString()).ToList();

        dgv.DataSource = todas.Select(r => new
        {
            r.IdRutina,
            Cliente = _repoCliente.ObtenerPorId(r.IdCliente)?.NombreCompleto ?? "-",
            Entrenador = _repoEntrenador.ObtenerPorId(r.IdEntrenador)?.NombreCompleto ?? "-",
            r.Dia, r.Ejercicio,
            r.Series, r.Repeticiones, r.Observaciones
        }).ToList();
    }

    private void AbrirFormNuevaRutina()
    {
        var dlg = new Form
        {
            Text = "Nueva Rutina de Entrenamiento",
            Size = new Size(430, 440),
            StartPosition = FormStartPosition.CenterParent,
            BackColor = Color.FromArgb(25, 25, 42),
            Font = new Font("Segoe UI", 9.5f),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false
        };

        int x = 20, y = 15, g = 55;
        dlg.Controls.Add(new Label { Text = "📋 Nueva Rutina", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(100, 160, 255), Location = new Point(x, y), AutoSize = true });

        dlg.Controls.Add(Etiqueta("Cliente *", x, y + 35));
        var cmbCliente = new ComboBox { Location = new Point(x, y + 53), Size = new Size(375, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbCliente.DataSource = _repoCliente.ObtenerActivos().Select(c => new { c.IdCliente, Display = c.NombreCompleto }).ToList();
        cmbCliente.DisplayMember = "Display"; cmbCliente.ValueMember = "IdCliente";
        dlg.Controls.Add(cmbCliente);

        dlg.Controls.Add(Etiqueta("Entrenador *", x, y + 35 + g));
        var cmbEnt = new ComboBox { Location = new Point(x, y + 53 + g), Size = new Size(375, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbEnt.DataSource = _repoEntrenador.ObtenerActivos().Select(e => new { e.IdEntrenador, Display = e.NombreCompleto }).ToList();
        cmbEnt.DisplayMember = "Display"; cmbEnt.ValueMember = "IdEntrenador";
        dlg.Controls.Add(cmbEnt);

        dlg.Controls.Add(Etiqueta("Día *", x, y + 35 + g * 2));
        var cmbDia = new ComboBox { Location = new Point(x, y + 53 + g * 2), Size = new Size(180, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbDia.Items.AddRange(new object[] { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" });
        cmbDia.SelectedIndex = 0;
        dlg.Controls.Add(cmbDia);

        dlg.Controls.Add(Etiqueta("Ejercicio *", x, y + 35 + g * 3));
        var txtEj = new TextBox { Location = new Point(x, y + 53 + g * 3), Size = new Size(375, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "Ej: Press de banca, Sentadilla..." };
        dlg.Controls.Add(txtEj);

        dlg.Controls.Add(Etiqueta("Series", x, y + 35 + g * 4));
        var nudSeries = new NumericUpDown { Location = new Point(x, y + 53 + g * 4), Size = new Size(90, 28), Minimum = 1, Maximum = 20, BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White };
        nudSeries.Value = 3;
        dlg.Controls.Add(nudSeries);

        dlg.Controls.Add(Etiqueta("Repeticiones", x + 110, y + 35 + g * 4));
        var nudReps = new NumericUpDown { Location = new Point(x + 110, y + 53 + g * 4), Size = new Size(90, 28), Minimum = 1, Maximum = 100, BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White };
        nudReps.Value = 12;
        dlg.Controls.Add(nudReps);

        dlg.Controls.Add(Etiqueta("Observaciones", x + 220, y + 35 + g * 4));
        var txtObs = new TextBox { Location = new Point(x + 220, y + 53 + g * 4), Size = new Size(155, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        dlg.Controls.Add(txtObs);

        var btnOk = Boton("💾 Guardar", Color.FromArgb(50, 160, 80), new Point(x, y + 55 + g * 5), new Size(150, 36));
        var btnCan = Boton("❌ Cancelar", Color.FromArgb(120, 40, 40), new Point(x + 160, y + 55 + g * 5), new Size(150, 36));
        btnCan.Click += (s, e) => dlg.Close();
        btnOk.Click += (s, e) =>
        {
            if (cmbCliente.SelectedValue == null || string.IsNullOrWhiteSpace(txtEj.Text)) { MessageBox.Show("Completa los campos obligatorios."); return; }
            var rutina = new Rutina
            {
                IdCliente = (int)cmbCliente.SelectedValue,
                IdEntrenador = cmbEnt.SelectedValue != null ? (int)cmbEnt.SelectedValue : 0,
                Dia = cmbDia.SelectedItem?.ToString() ?? "Lunes",
                Ejercicio = txtEj.Text.Trim(),
                Series = (int)nudSeries.Value,
                Repeticiones = (int)nudReps.Value,
                Observaciones = txtObs.Text.Trim()
            };
            _repoRutina.Agregar(rutina);
            CargarGrilla();
            dlg.Close();
            MessageBox.Show("Rutina agregada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        dlg.Controls.AddRange(new Control[] { btnOk, btnCan });
        dlg.ShowDialog(this);
    }

    private void EliminarRutina()
    {
        if (dgv.SelectedRows.Count == 0) return;
        if (MessageBox.Show("¿Eliminar esta rutina?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            _repoRutina.Eliminar((int)dgv.SelectedRows[0].Cells["IdRutina"].Value);
            CargarGrilla();
        }
    }

    private Label Etiqueta(string txt, int x, int y) => new() { Text = txt, ForeColor = Color.FromArgb(180, 180, 210), Location = new Point(x, y), AutoSize = true };
    private Button Boton(string txt, Color color, Point loc, Size size)
    {
        var b = new Button { Text = txt, Location = loc, Size = size, BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0; return b;
    }
}
