// ============================================================
//  FormEntrenadores.cs — CRUD completo de Entrenadores
//  Carpeta: Presentacion/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using GymManagerPro.AccesoDatos;
using GymManagerPro.Clases;

namespace GymManagerPro.Presentacion;

public class FormEntrenadores : Form
{
    private readonly EntrenadorRepository _repo = new();
    private Entrenador? _seleccionado;
    private bool _modoEdicion;

    private DataGridView dgv = null!;
    private TextBox txtBuscar = null!, txtNombre = null!, txtApellido = null!,
                    txtEspecialidad = null!, txtTelefono = null!, txtHorario = null!;
    private NumericUpDown nudSueldo = null!;
    private ComboBox cmbEstado = null!;
    private Button btnNuevo = null!, btnGuardar = null!, btnEditar = null!,
                   btnEliminar = null!, btnCancelar = null!;
    private Panel panelForm = null!;

    public FormEntrenadores()
    {
        InicializarComponentes();
        CargarGrilla(null);
    }

    private void InicializarComponentes()
    {
        Text = "GymManager Pro — Entrenadores";
        Size = new Size(1100, 660);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 18, 30);
        Font = new Font("Segoe UI", 9.5f);

        // Barra superior
        var panelTop = CrearBarra("🏋️ Gestión de Entrenadores",
            out txtBuscar, out btnNuevo, out btnEditar, out btnEliminar);
        btnNuevo.Click += (s, e) => ModoNuevo();
        btnEditar.Click += (s, e) => ModoEditar();
        btnEliminar.Click += (s, e) => Eliminar();
        txtBuscar.TextChanged += (s, e) => CargarGrilla(txtBuscar.Text);

        // DataGridView
        dgv = CrearDgv();
        dgv.SelectionChanged += (s, e) => { btnEditar.Enabled = btnEliminar.Enabled = dgv.SelectedRows.Count > 0; };
        dgv.CellDoubleClick += (s, e) => ModoEditar();

        // Panel formulario
        panelForm = new Panel
        {
            Location = new Point(760, 60),
            Size = new Size(320, 560),
            BackColor = Color.FromArgb(25, 25, 42)
        };
        ConstruirFormulario();

        Controls.AddRange(new Control[] { panelTop, dgv, panelForm });
        MostrarPanel(false);
    }

    private void ConstruirFormulario()
    {
        int x = 15, y = 15, g = 55;

        var lbl = new Label { Text = "👤 Datos del Entrenador", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(100, 160, 255), Location = new Point(x, y), AutoSize = true };
        panelForm.Controls.Add(lbl);

        txtNombre = Campo("Nombre *", x, y + 40, panelForm, 290);
        txtApellido = Campo("Apellido *", x, y + 40 + g, panelForm, 290);
        txtEspecialidad = Campo("Especialidad", x, y + 40 + g * 2, panelForm, 290);
        txtTelefono = Campo("Teléfono", x, y + 40 + g * 3, panelForm, 290);
        txtHorario = Campo("Horario (ej: L-V 6am-2pm)", x, y + 40 + g * 4, panelForm, 290);

        var lSueldo = Etiqueta("Sueldo ($)", x, y + 40 + g * 5);
        nudSueldo = new NumericUpDown { Location = new Point(x, y + 58 + g * 5), Size = new Size(150, 28), Minimum = 0, Maximum = 9999, DecimalPlaces = 2, BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White };

        var lEstado = Etiqueta("Estado", x, y + 40 + g * 6);
        cmbEstado = new ComboBox { Location = new Point(x, y + 58 + g * 6), Size = new Size(150, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbEstado.Items.AddRange(new object[] { "Activo", "Inactivo" });
        cmbEstado.SelectedIndex = 0;

        btnGuardar = Boton("💾 Guardar", Color.FromArgb(50, 160, 80), new Point(x, y + 58 + g * 7), new Size(130, 36));
        btnCancelar = Boton("❌ Cancelar", Color.FromArgb(120, 40, 40), new Point(x + 140, y + 58 + g * 7), new Size(130, 36));
        btnGuardar.Click += (s, e) => Guardar();
        btnCancelar.Click += (s, e) => MostrarPanel(false);

        panelForm.Controls.AddRange(new Control[] { lSueldo, nudSueldo, lEstado, cmbEstado, btnGuardar, btnCancelar });
    }

    private void CargarGrilla(string? filtro)
    {
        var lista = string.IsNullOrWhiteSpace(filtro) ? _repo.ObtenerTodos() : _repo.Buscar(filtro);
        dgv.DataSource = lista.Select(e => new
        {
            e.IdEntrenador, e.Nombre, e.Apellido, e.Especialidad, e.Telefono, e.Horario,
            Sueldo = $"${e.Sueldo:N2}", e.Estado
        }).ToList();
    }

    private void ModoNuevo() { _seleccionado = null; _modoEdicion = false; LimpiarForm(); MostrarPanel(true); }

    private void ModoEditar()
    {
        if (dgv.SelectedRows.Count == 0) return;
        int id = (int)dgv.SelectedRows[0].Cells["IdEntrenador"].Value;
        _seleccionado = _repo.ObtenerPorId(id);
        if (_seleccionado == null) return;
        _modoEdicion = true;
        txtNombre.Text = _seleccionado.Nombre;
        txtApellido.Text = _seleccionado.Apellido;
        txtEspecialidad.Text = _seleccionado.Especialidad;
        txtTelefono.Text = _seleccionado.Telefono;
        txtHorario.Text = _seleccionado.Horario;
        nudSueldo.Value = _seleccionado.Sueldo;
        cmbEstado.SelectedItem = _seleccionado.Estado;
        MostrarPanel(true);
    }

    private void Guardar()
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
        { MessageBox.Show("Nombre y Apellido son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        var e = new Entrenador
        {
            Nombre = txtNombre.Text.Trim(), Apellido = txtApellido.Text.Trim(),
            Especialidad = txtEspecialidad.Text.Trim(), Telefono = txtTelefono.Text.Trim(),
            Horario = txtHorario.Text.Trim(), Sueldo = nudSueldo.Value,
            Estado = cmbEstado.SelectedItem?.ToString() ?? "Activo"
        };

        if (_modoEdicion && _seleccionado != null) { e.IdEntrenador = _seleccionado.IdEntrenador; _repo.Actualizar(e); }
        else _repo.Agregar(e);

        CargarGrilla(txtBuscar.Text);
        MostrarPanel(false);
        MessageBox.Show("Entrenador guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Eliminar()
    {
        if (dgv.SelectedRows.Count == 0) return;
        string nombre = $"{dgv.SelectedRows[0].Cells["Nombre"].Value} {dgv.SelectedRows[0].Cells["Apellido"].Value}";
        if (MessageBox.Show($"¿Eliminar al entrenador {nombre}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            _repo.Eliminar((int)dgv.SelectedRows[0].Cells["IdEntrenador"].Value);
            CargarGrilla(txtBuscar.Text);
            MostrarPanel(false);
        }
    }

    private void LimpiarForm() { txtNombre.Clear(); txtApellido.Clear(); txtEspecialidad.Clear(); txtTelefono.Clear(); txtHorario.Clear(); nudSueldo.Value = 0; cmbEstado.SelectedIndex = 0; }
    private void MostrarPanel(bool v) { panelForm.Visible = v; dgv.Width = v ? 740 : 1070; }

    // ── Helpers de UI ────────────────────────────────────────
    private Panel CrearBarra(string titulo, out TextBox buscar, out Button nuevo, out Button editar, out Button eliminar)
    {
        var p = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.FromArgb(25, 25, 42) };
        p.Controls.Add(new Label { Text = titulo, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White, Location = new Point(15, 16), AutoSize = true });
        buscar = new TextBox { PlaceholderText = "🔍 Buscar...", Location = new Point(300, 16), Size = new Size(280, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        nuevo = Boton("➕ Nuevo", Color.FromArgb(50, 160, 80), new Point(610, 14), new Size(100, 30));
        editar = Boton("✏️ Editar", Color.FromArgb(50, 100, 200), new Point(718, 14), new Size(100, 30));
        eliminar = Boton("🗑️ Eliminar", Color.FromArgb(200, 50, 50), new Point(826, 14), new Size(110, 30));
        p.Controls.AddRange(new Control[] { buscar, nuevo, editar, eliminar });
        return p;
    }

    private DataGridView CrearDgv() => new()
    {
        Location = new Point(10, 68), Size = new Size(740, 552),
        BackgroundColor = Color.FromArgb(22, 22, 38), BorderStyle = BorderStyle.None,
        ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false, AllowUserToAddRows = false, RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(35, 35, 55), ForeColor = Color.FromArgb(150, 180, 255), Font = new Font("Segoe UI", 9, FontStyle.Bold), SelectionBackColor = Color.FromArgb(35, 35, 55) },
        DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(28, 28, 45), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(60, 90, 180), SelectionForeColor = Color.White },
        AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(32, 32, 50), ForeColor = Color.White, SelectionBackColor = Color.FromArgb(60, 90, 180) }
    };

    private TextBox Campo(string etiqueta, int x, int y, Panel p, int ancho = 200)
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
