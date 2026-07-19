// ============================================================
//  FormPagos.cs — Registro y consulta de pagos
//  Carpeta: Presentacion/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using GymManagerPro.AccesoDatos;
using GymManagerPro.Clases;

namespace GymManagerPro.Presentacion;

public class FormPagos : Form
{
    private readonly PagoRepository _repoPago = new();
    private readonly ClienteRepository _repoCliente = new();
    private readonly MembresiaRepository _repoMem = new();
    private readonly ClienteMembresiaRepository _repoCM = new();

    private DataGridView dgv = null!;
    private TextBox txtBuscar = null!;
    private Label lblResumen = null!;

    public FormPagos()
    {
        InicializarComponentes();
        CargarGrilla();
    }

    private void InicializarComponentes()
    {
        Text = "GymManager Pro — Pagos";
        Size = new Size(1150, 700);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 18, 30);
        Font = new Font("Segoe UI", 9.5f);

        // Barra superior
        var panelTop = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(25, 25, 42) };
        panelTop.Controls.Add(new Label { Text = "💳 Registro de Pagos", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White, Location = new Point(15, 18), AutoSize = true });

        txtBuscar = new TextBox { PlaceholderText = "🔍 Buscar cliente...", Location = new Point(310, 17), Size = new Size(240, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        txtBuscar.TextChanged += (s, e) => CargarGrilla();

        var btnNuevo = Boton("➕ Nuevo Pago", Color.FromArgb(50, 160, 80), new Point(570, 15), new Size(130, 30));
        var btnEliminar = Boton("🗑️ Anular", Color.FromArgb(200, 50, 50), new Point(708, 15), new Size(100, 30));
        btnNuevo.Click += (s, e) => AbrirFormNuevoPago();
        btnEliminar.Click += (s, e) => EliminarPago();
        panelTop.Controls.AddRange(new Control[] { txtBuscar, btnNuevo, btnEliminar });

        // Panel de resumen de ingresos
        var panelResumen = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(22, 22, 38), Padding = new Padding(10) };
        lblResumen = new Label { Font = new Font("Segoe UI", 10), ForeColor = Color.White, Location = new Point(10, 10), AutoSize = true };
        panelResumen.Controls.Add(lblResumen);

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

        Controls.AddRange(new Control[] { dgv, panelResumen, panelTop });
    }

    private void CargarGrilla()
    {
        string filtro = txtBuscar?.Text ?? "";
        var pagos = _repoPago.ObtenerTodos();
        var clientes = _repoCliente.ObtenerTodos();

        var resultado = pagos.Select(p => new
        {
            p.IdPago,
            NRecibo = $"#{p.IdPago:D6}",
            Cliente = clientes.FirstOrDefault(c => c.IdCliente == p.IdCliente)?.NombreCompleto ?? $"#{p.IdCliente}",
            Monto = $"${p.Monto:N2}",
            p.MetodoPago,
            Fecha = p.Fecha.ToString("dd/MM/yyyy"),
            p.Observaciones
        }).ToList();

        if (!string.IsNullOrWhiteSpace(filtro))
            resultado = resultado.Where(r => r.Cliente.ToLower().Contains(filtro.ToLower())).ToList();

        dgv.DataSource = resultado;

        // Actualizar resumen
        decimal hoy = _repoPago.IngresosHoy();
        decimal semana = _repoPago.IngresosSemana();
        decimal mes = _repoPago.IngresosMes(DateTime.Today.Month, DateTime.Today.Year);
        if (lblResumen != null)
            lblResumen.Text = $"💰 Hoy: ${hoy:N2}   |   📅 Esta semana: ${semana:N2}   |   🗓️ Este mes: ${mes:N2}   |   📊 Total registros: {pagos.Count}";
    }

    private void AbrirFormNuevoPago()
    {
        var dlg = new Form
        {
            Text = "Registrar Nuevo Pago",
            Size = new Size(420, 380),
            StartPosition = FormStartPosition.CenterParent,
            BackColor = Color.FromArgb(25, 25, 42),
            Font = new Font("Segoe UI", 9.5f),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false
        };

        int x = 20, y = 15, g = 55;
        dlg.Controls.Add(new Label { Text = "💳 Nuevo Pago", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(100, 160, 255), Location = new Point(x, y), AutoSize = true });

        // Cliente
        dlg.Controls.Add(Etiqueta("Cliente *", x, y + 35));
        var cmbCliente = new ComboBox { Location = new Point(x, y + 53), Size = new Size(360, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbCliente.DataSource = _repoCliente.ObtenerActivos().Select(c => new { c.IdCliente, Display = $"{c.NombreCompleto} ({c.Cedula})" }).ToList();
        cmbCliente.DisplayMember = "Display"; cmbCliente.ValueMember = "IdCliente";
        dlg.Controls.Add(cmbCliente);

        // Monto
        dlg.Controls.Add(Etiqueta("Monto ($) *", x, y + 35 + g));
        var nudMonto = new NumericUpDown { Location = new Point(x, y + 53 + g), Size = new Size(160, 28), Minimum = 0, Maximum = 99999, DecimalPlaces = 2, BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White };
        dlg.Controls.Add(nudMonto);

        // Método
        dlg.Controls.Add(Etiqueta("Método de pago", x + 180, y + 35 + g));
        var cmbMetodo = new ComboBox { Location = new Point(x + 180, y + 53 + g), Size = new Size(180, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, DropDownStyle = ComboBoxStyle.DropDownList };
        cmbMetodo.Items.AddRange(new object[] { "Efectivo", "Tarjeta", "Transferencia" });
        cmbMetodo.SelectedIndex = 0;
        dlg.Controls.Add(cmbMetodo);

        // Fecha
        dlg.Controls.Add(Etiqueta("Fecha", x, y + 35 + g * 2));
        var dtp = new DateTimePicker { Location = new Point(x, y + 53 + g * 2), Size = new Size(200, 28), Format = DateTimePickerFormat.Short };
        dlg.Controls.Add(dtp);

        // Observaciones
        dlg.Controls.Add(Etiqueta("Observaciones", x, y + 35 + g * 3));
        var txtObs = new TextBox { Location = new Point(x, y + 53 + g * 3), Size = new Size(360, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        dlg.Controls.Add(txtObs);

        var btnOk = Boton("💾 Guardar", Color.FromArgb(50, 160, 80), new Point(x, y + 53 + g * 4), new Size(150, 36));
        var btnCan = Boton("❌ Cancelar", Color.FromArgb(120, 40, 40), new Point(x + 160, y + 53 + g * 4), new Size(150, 36));
        btnCan.Click += (s, e) => dlg.Close();
        btnOk.Click += (s, e) =>
        {
            if (cmbCliente.SelectedValue == null || nudMonto.Value == 0) { MessageBox.Show("Completa los campos obligatorios."); return; }
            var pago = new Pago
            {
                IdCliente = (int)cmbCliente.SelectedValue,
                Monto = nudMonto.Value,
                MetodoPago = cmbMetodo.SelectedItem?.ToString() ?? "Efectivo",
                Fecha = dtp.Value.Date,
                Observaciones = txtObs.Text.Trim()
            };
            _repoPago.Agregar(pago);
            CargarGrilla();
            dlg.Close();
            MessageBox.Show("Pago registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        dlg.Controls.AddRange(new Control[] { btnOk, btnCan });
        dlg.ShowDialog(this);
    }

    private void EliminarPago()
    {
        if (dgv.SelectedRows.Count == 0) return;
        if (MessageBox.Show("¿Anular este pago?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            _repoPago.Eliminar((int)dgv.SelectedRows[0].Cells["IdPago"].Value);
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
