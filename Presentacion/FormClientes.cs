// ============================================================
//  FormClientes.cs — CRUD completo de Clientes
//  Carpeta: Presentacion/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using GymManagerPro.AccesoDatos;
using GymManagerPro.Clases;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace GymManagerPro.Presentacion;

public class FormClientes : Form
{
    // ── Repositorio ──────────────────────────────────────────
    private readonly ClienteRepository _repo = new();

    // ── Estado interno ───────────────────────────────────────
    private Cliente? _clienteSeleccionado = null;
    private bool     _modoEdicion         = false;

    // ── Controles principales ────────────────────────────────
    private DataGridView dgvClientes  = null!;
    private TextBox      txtBuscar    = null!;
    private Panel        panelForm    = null!;
    private PictureBox   picFoto      = null!;
    private Button       btnNuevo     = null!, btnGuardar   = null!,
                         btnEditar    = null!, btnEliminar  = null!,
                         btnCancelar  = null!, btnCargarFoto= null!,
                         btnCamara    = null!;

    // ── Campos del formulario ────────────────────────────────
    private TextBox      txtNombre        = null!, txtApellido    = null!,
                         txtCedula        = null!, txtTelefono    = null!,
                         txtCorreo        = null!, txtDireccion   = null!,
                         txtPeso          = null!, txtEstatura    = null!,
                         txtObservaciones = null!;
    private DateTimePicker dtpFechaNacimiento = null!;
    private ComboBox       cmbSexo  = null!, cmbEstado = null!;
    private NumericUpDown  nudEdad  = null!;

    // ── Cámara ───────────────────────────────────────────────
    private Form?       _formCamara    = null;
    private PictureBox? _picPreview    = null;
    private System.Windows.Forms.Timer? _timerCamara = null;

    public FormClientes()
    {
        InicializarComponentes();
        CargarGrilla(null);
    }

    // ──────────────────────────────────────────────────────────
    //  DISEÑO DEL FORMULARIO
    // ──────────────────────────────────────────────────────────
    private void InicializarComponentes()
    {
        Text          = "GymManager Pro — Gestión de Clientes";
        Size          = new Size(1280, 760);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor     = Color.FromArgb(18, 18, 30);
        Font          = new Font("Segoe UI", 9.5f);
        MinimumSize   = new Size(1100, 650);

        // ── Barra superior ───────────────────────────────────
        var panelTop = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 62,
            BackColor = Color.FromArgb(25, 25, 42),
            Padding   = new Padding(15, 0, 15, 0)
        };

        var lblTitulo = new Label
        {
            Text      = "👥 Gestión de Clientes",
            Font      = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.White,
            Location  = new Point(15, 16),
            AutoSize  = true
        };

        txtBuscar = new TextBox
        {
            PlaceholderText = "🔍 Buscar por nombre, apellido o cédula...",
            Location        = new Point(310, 18),
            Size            = new Size(320, 28),
            BackColor       = Color.FromArgb(40, 40, 60),
            ForeColor       = Color.White,
            BorderStyle     = BorderStyle.FixedSingle
        };
        txtBuscar.TextChanged += (s, e) => CargarGrilla(txtBuscar.Text);

        btnNuevo   = CrearBoton("+ Nuevo",     Color.FromArgb(50, 160, 80),  new Point(660, 16), new Size(110, 30));
        btnEditar  = CrearBoton("✏ Editar",    Color.FromArgb(50, 100, 200), new Point(778, 16), new Size(110, 30));
        btnEliminar= CrearBoton("🗑 Eliminar", Color.FromArgb(200, 50, 50),  new Point(896, 16), new Size(120, 30));

        btnNuevo.Click    += BtnNuevo_Click;
        btnEditar.Click   += BtnEditar_Click;
        btnEliminar.Click += BtnEliminar_Click;

        panelTop.Controls.AddRange(new Control[] { lblTitulo, txtBuscar, btnNuevo, btnEditar, btnEliminar });

        // ── DataGridView ─────────────────────────────────────
        dgvClientes = new DataGridView
        {
            Location                        = new Point(10, 72),
            Size                            = new Size(760, 640),
            BackgroundColor                 = Color.FromArgb(22, 22, 38),
            BorderStyle                     = BorderStyle.None,
            ColumnHeadersHeightSizeMode     = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            ReadOnly                        = true,
            SelectionMode                   = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect                     = false,
            AllowUserToAddRows              = false,
            RowHeadersVisible               = false,
            AutoSizeColumnsMode             = DataGridViewAutoSizeColumnsMode.Fill,
            ColumnHeadersDefaultCellStyle   = new DataGridViewCellStyle
            {
                BackColor           = Color.FromArgb(35, 35, 55),
                ForeColor           = Color.FromArgb(150, 180, 255),
                Font                = new Font("Segoe UI", 9, FontStyle.Bold),
                SelectionBackColor  = Color.FromArgb(35, 35, 55)
            },
            DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor          = Color.FromArgb(28, 28, 45),
                ForeColor          = Color.White,
                SelectionBackColor = Color.FromArgb(60, 90, 180),
                SelectionForeColor = Color.White
            },
            AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor          = Color.FromArgb(32, 32, 50),
                ForeColor          = Color.White,
                SelectionBackColor = Color.FromArgb(60, 90, 180)
            }
        };
        dgvClientes.SelectionChanged += DgvClientes_SelectionChanged;
        dgvClientes.CellDoubleClick  += (s, e) => BtnEditar_Click(null, EventArgs.Empty);

        // ── Panel del formulario (derecha) con scroll ────────
        panelForm = new Panel
        {
            Location     = new Point(780, 72),
            Size         = new Size(480, 640),
            BackColor    = Color.FromArgb(25, 25, 42),
            AutoScroll   = true,       // ← scroll automático si el contenido no cabe
            Padding      = new Padding(15)
        };

        CrearFormularioCliente();

        Controls.AddRange(new Control[] { panelTop, dgvClientes, panelForm });
        MostrarFormulario(false);
    }

    private void CrearFormularioCliente()
    {
        const int x    = 15;
        const int gap  = 54;
        int y          = 10;

        // ── Título ───────────────────────────────────────────
        var lblForm = new Label
        {
            Text      = "📝 Datos del Cliente",
            Font      = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 160, 255),
            Location  = new Point(x, y),
            AutoSize  = true
        };

        // ── Foto ─────────────────────────────────────────────
        picFoto = new PictureBox
        {
            Size        = new Size(90, 90),
            Location    = new Point(350, y),
            BackColor   = Color.FromArgb(40, 40, 60),
            BorderStyle = BorderStyle.FixedSingle,
            SizeMode    = PictureBoxSizeMode.Zoom,
            Cursor      = Cursors.Hand
        };
        picFoto.Click += (s, e) => CargarFoto();

        // Botón galería
        btnCargarFoto = CrearBotonMini("📁 Galería", Color.FromArgb(60, 60, 100), new Point(350, y + 95));
        btnCargarFoto.Click += (s, e) => CargarFoto();

        // Botón cámara ← NUEVO
        btnCamara = CrearBotonMini("📷 Cámara", Color.FromArgb(40, 100, 150), new Point(350, y + 120));
        btnCamara.Click += (s, e) => AbrirCamara();

        y += 100; // espacio para la foto

        // ── Campos ───────────────────────────────────────────
        AgregarCampo("Nombre *",           ref txtNombre,    x, ref y, gap);
        AgregarCampo("Apellido *",         ref txtApellido,  x, ref y, gap);
        AgregarCampo("Cédula *",           ref txtCedula,    x, ref y, gap);
        AgregarCampo("Teléfono",           ref txtTelefono,  x, ref y, gap);
        AgregarCampo("Correo electrónico", ref txtCorreo,    x, ref y, gap);

        // ── Fecha nacimiento + Sexo (fila) ───────────────────
        var lFN = CrearLabel("Fecha Nacimiento", x, y);
        dtpFechaNacimiento = new DateTimePicker
        {
            Location = new Point(x, y + 20),
            Size     = new Size(185, 28),
            Format   = DateTimePickerFormat.Short
        };

        var lSexo = CrearLabel("Sexo", 220, y);
        cmbSexo = new ComboBox
        {
            Location      = new Point(220, y + 20),
            Size          = new Size(210, 28),
            BackColor     = Color.FromArgb(40, 40, 60),
            ForeColor     = Color.White,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbSexo.Items.AddRange(new object[] { "Masculino", "Femenino", "Otro" });
        cmbSexo.SelectedIndex = 0;
        panelForm.Controls.AddRange(new Control[] { lFN, dtpFechaNacimiento, lSexo, cmbSexo });
        y += gap;

        // ── Peso / Estatura / Edad (fila) ────────────────────
        var lPeso = CrearLabel("Peso (kg)", x, y);
        txtPeso = new TextBox { Location = new Point(x, y + 20), Size = new Size(120, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

        var lEst = CrearLabel("Estatura (cm)", 150, y);
        txtEstatura = new TextBox { Location = new Point(150, y + 20), Size = new Size(120, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

        var lEdad = CrearLabel("Edad", 285, y);
        nudEdad = new NumericUpDown { Location = new Point(285, y + 20), Size = new Size(145, 28), Minimum = 5, Maximum = 120, BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White };
        panelForm.Controls.AddRange(new Control[] { lPeso, txtPeso, lEst, txtEstatura, lEdad, nudEdad });
        y += gap;

        // ── Dirección ────────────────────────────────────────
        AgregarCampo("Dirección", ref txtDireccion, x, ref y, gap);

        // ── Estado ───────────────────────────────────────────
        var lEst2 = CrearLabel("Estado", x, y);
        cmbEstado = new ComboBox
        {
            Location      = new Point(x, y + 20),
            Size          = new Size(200, 28),
            BackColor     = Color.FromArgb(40, 40, 60),
            ForeColor     = Color.White,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbEstado.Items.AddRange(new object[] { "Activo", "Inactivo" });
        cmbEstado.SelectedIndex = 0;
        panelForm.Controls.AddRange(new Control[] { lEst2, cmbEstado });
        y += gap;

        // ── Observaciones (multilinea) ────────────────────────
        var lObs = CrearLabel("Observaciones", x, y);
        txtObservaciones = new TextBox
        {
            Location       = new Point(x, y + 20),
            Size           = new Size(435, 70),
            Multiline      = true,
            ScrollBars     = ScrollBars.Vertical,
            BackColor      = Color.FromArgb(40, 40, 60),
            ForeColor      = Color.White,
            BorderStyle    = BorderStyle.FixedSingle,
            PlaceholderText = "Observaciones o notas adicionales..."
        };
        panelForm.Controls.AddRange(new Control[] { lObs, txtObservaciones });
        y += 90;

        // ── Botones Guardar / Cancelar ────────────────────────
        btnGuardar  = CrearBoton("💾 Guardar",   Color.FromArgb(50, 160, 80),  new Point(x,        y), new Size(130, 38));
        btnCancelar = CrearBoton("✖ Cancelar",  Color.FromArgb(120, 40, 40),  new Point(x + 145,  y), new Size(130, 38));

        btnGuardar.Font  = new Font("Segoe UI", 10, FontStyle.Bold);
        btnCancelar.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        btnGuardar.Click  += BtnGuardar_Click;
        btnCancelar.Click += (s, e) => MostrarFormulario(false);

        panelForm.Controls.AddRange(new Control[]
        {
            lblForm, picFoto, btnCargarFoto, btnCamara,
            btnGuardar, btnCancelar
        });
    }

    // ──────────────────────────────────────────────────────────
    //  CÁMARA
    // ──────────────────────────────────────────────────────────
    private void AbrirCamara()
    {
        // Intentar abrir la cámara con DirectShow / AForge si está disponible.
        // Como usamos solo librerías base de .NET, usamos Windows Camera App
        // como fallback y capturamos la imagen del portapapeles.
        // Si hay imagen en portapapeles al cerrar, la usamos como foto.

        var resultado = MessageBox.Show(
            "Se abrirá la aplicación de Cámara de Windows.\n\n" +
            "1. Toma la foto con el botón de la cámara\n" +
            "2. Copia la foto (Ctrl+C o clic derecho → Copiar)\n" +
            "3. Vuelve aquí y haz clic en 'Sí' para usar la foto.",
            "📷 Captura con Cámara",
            MessageBoxButtons.OKCancel,
            MessageBoxIcon.Information);

        if (resultado != DialogResult.OK) return;

        // Abrir la app de cámara de Windows
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName        = "microsoft.windows.camera:",
                UseShellExecute = true
            });
        }
        catch
        {
            MessageBox.Show("No se pudo abrir la Cámara de Windows.\n\nUsa el botón 'Galería' para seleccionar una foto.",
                "Cámara no disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Esperar a que el usuario tome la foto y regrese
        var confirm = MessageBox.Show(
            "¿Ya tomaste la foto y la copiaste al portapapeles?\n\n" +
            "(Si no, cierra la cámara, copia la imagen y vuelve a intentarlo)",
            "📷 ¿Lista la foto?",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
            PegarFotoDesdePortapapeles();
    }

    private void PegarFotoDesdePortapapeles()
    {
        try
        {
            if (Clipboard.ContainsImage())
            {
                var img = Clipboard.GetImage();
                if (img != null)
                {
                    picFoto.Image = img;

                    // Guardar temporalmente en carpeta Data
                    string carpeta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fotos");
                    Directory.CreateDirectory(carpeta);
                    string ruta = Path.Combine(carpeta, $"cam_{DateTime.Now:yyyyMMdd_HHmmss}.jpg");
                    img.Save(ruta, ImageFormat.Jpeg);
                    picFoto.Tag = ruta;

                    MessageBox.Show("✅ Foto capturada correctamente.", "Foto guardada",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            MessageBox.Show(
                "No se encontró imagen en el portapapeles.\n\n" +
                "Asegúrate de copiar la foto antes de regresar aquí.",
                "Sin imagen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al obtener la foto: {ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ──────────────────────────────────────────────────────────
    //  LÓGICA CRUD
    // ──────────────────────────────────────────────────────────
    private void CargarGrilla(string? filtro)
    {
        var lista = string.IsNullOrWhiteSpace(filtro)
            ? _repo.ObtenerTodos()
            : _repo.Buscar(filtro);

        dgvClientes.DataSource = lista.Select(c => new
        {
            c.IdCliente,
            c.Nombre,
            c.Apellido,
            c.Cedula,
            c.Telefono,
            c.Correo,
            c.Edad,
            c.Sexo,
            c.Estado,
            Ingreso = c.FechaIngreso.ToString("dd/MM/yyyy")
        }).ToList();

        if (dgvClientes.Columns.Count > 0)
        {
            dgvClientes.Columns["IdCliente"].HeaderText = "ID";
            dgvClientes.Columns["Ingreso"].HeaderText   = "Fecha Ingreso";
        }
    }

    private void BtnNuevo_Click(object? sender, EventArgs e)
    {
        _clienteSeleccionado = null;
        _modoEdicion = false;
        LimpiarFormulario();
        MostrarFormulario(true);
    }

    private void BtnEditar_Click(object? sender, EventArgs e)
    {
        if (dgvClientes.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selecciona un cliente para editar.", "Sin selección",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int id = (int)dgvClientes.SelectedRows[0].Cells["IdCliente"].Value;
        _clienteSeleccionado = _repo.ObtenerPorId(id);

        if (_clienteSeleccionado != null)
        {
            _modoEdicion = true;
            CargarDatosEnFormulario(_clienteSeleccionado);
            MostrarFormulario(true);
        }
    }

    private void BtnEliminar_Click(object? sender, EventArgs e)
    {
        if (dgvClientes.SelectedRows.Count == 0)
        {
            MessageBox.Show("Selecciona un cliente para eliminar.", "Sin selección",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string nombre   = dgvClientes.SelectedRows[0].Cells["Nombre"].Value?.ToString()   ?? "";
        string apellido = dgvClientes.SelectedRows[0].Cells["Apellido"].Value?.ToString() ?? "";

        var resp = MessageBox.Show(
            $"¿Deseas eliminar al cliente {nombre} {apellido}?\n\nEsta acción no se puede deshacer.",
            "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (resp == DialogResult.Yes)
        {
            int id = (int)dgvClientes.SelectedRows[0].Cells["IdCliente"].Value;
            _repo.Eliminar(id);
            CargarGrilla(txtBuscar.Text);
            MostrarFormulario(false);
            MessageBox.Show("Cliente eliminado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text)   ||
            string.IsNullOrWhiteSpace(txtApellido.Text) ||
            string.IsNullOrWhiteSpace(txtCedula.Text))
        {
            MessageBox.Show("Nombre, Apellido y Cédula son campos obligatorios (*).",
                "Campos requeridos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!_modoEdicion)
        {
            var existente = _repo.BuscarPorCedula(txtCedula.Text.Trim());
            if (existente != null)
            {
                MessageBox.Show($"Ya existe un cliente con la cédula {txtCedula.Text}.",
                    "Cédula duplicada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        var cliente = new Cliente
        {
            Nombre          = txtNombre.Text.Trim(),
            Apellido        = txtApellido.Text.Trim(),
            Cedula          = txtCedula.Text.Trim(),
            Telefono        = txtTelefono.Text.Trim(),
            Correo          = txtCorreo.Text.Trim(),
            Direccion       = txtDireccion.Text.Trim(),
            FechaNacimiento = dtpFechaNacimiento.Value.Date,
            Edad            = (int)nudEdad.Value,
            Sexo            = cmbSexo.SelectedItem?.ToString()   ?? "Masculino",
            Peso            = double.TryParse(txtPeso.Text,     out double p)  ? p  : 0,
            Estatura        = double.TryParse(txtEstatura.Text,  out double es) ? es : 0,
            Estado          = cmbEstado.SelectedItem?.ToString() ?? "Activo",
            Observaciones   = txtObservaciones.Text.Trim(),
            FotoRuta        = picFoto.Tag?.ToString() ?? string.Empty,
            FechaIngreso    = DateTime.Today
        };

        if (_modoEdicion && _clienteSeleccionado != null)
        {
            cliente.IdCliente    = _clienteSeleccionado.IdCliente;
            cliente.FechaIngreso = _clienteSeleccionado.FechaIngreso;
            _repo.Actualizar(cliente);
            MessageBox.Show("✅ Cliente actualizado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            _repo.Agregar(cliente);
            MessageBox.Show("✅ Cliente registrado correctamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        CargarGrilla(txtBuscar.Text);
        MostrarFormulario(false);
    }

    // ──────────────────────────────────────────────────────────
    //  HELPERS
    // ──────────────────────────────────────────────────────────
    private void CargarFoto()
    {
        using var dlg = new OpenFileDialog
        {
            Title     = "Seleccionar foto del cliente",
            Filter    = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp",
            Multiselect = false
        };
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            picFoto.Image = Image.FromFile(dlg.FileName);
            picFoto.Tag   = dlg.FileName;
        }
    }

    private void CargarDatosEnFormulario(Cliente c)
    {
        txtNombre.Text        = c.Nombre;
        txtApellido.Text      = c.Apellido;
        txtCedula.Text        = c.Cedula;
        txtTelefono.Text      = c.Telefono;
        txtCorreo.Text        = c.Correo;
        txtDireccion.Text     = c.Direccion;
        txtPeso.Text          = c.Peso.ToString();
        txtEstatura.Text      = c.Estatura.ToString();
        txtObservaciones.Text = c.Observaciones;
        nudEdad.Value         = c.Edad;
        dtpFechaNacimiento.Value = c.FechaNacimiento == default ? DateTime.Today : c.FechaNacimiento;
        cmbSexo.SelectedItem  = c.Sexo;
        cmbEstado.SelectedItem= c.Estado;

        if (!string.IsNullOrEmpty(c.FotoRuta) && File.Exists(c.FotoRuta))
        {
            picFoto.Image = Image.FromFile(c.FotoRuta);
            picFoto.Tag   = c.FotoRuta;
        }
        else
        {
            picFoto.Image = null;
            picFoto.Tag   = null;
        }
    }

    private void LimpiarFormulario()
    {
        txtNombre.Clear(); txtApellido.Clear(); txtCedula.Clear();
        txtTelefono.Clear(); txtCorreo.Clear(); txtDireccion.Clear();
        txtPeso.Clear(); txtEstatura.Clear(); txtObservaciones.Clear();
        nudEdad.Value = 18;
        dtpFechaNacimiento.Value = DateTime.Today.AddYears(-18);
        cmbSexo.SelectedIndex  = 0;
        cmbEstado.SelectedIndex = 0;
        picFoto.Image = null;
        picFoto.Tag   = null;
    }

    private void MostrarFormulario(bool mostrar)
    {
        panelForm.Visible   = mostrar;
        dgvClientes.Width   = mostrar ? 760 : 1250;
    }

    private void DgvClientes_SelectionChanged(object? sender, EventArgs e)
    {
        bool hay = dgvClientes.SelectedRows.Count > 0;
        btnEditar.Enabled  = hay;
        btnEliminar.Enabled = hay;
    }

    // ── Helpers de creación de controles ────────────────────

    /// Agrega label + textbox y avanza y
    private void AgregarCampo(string etiqueta, ref TextBox campo, int x, ref int y, int gap)
    {
        var lbl = CrearLabel(etiqueta, x, y);
        campo = new TextBox
        {
            Location    = new Point(x, y + 20),
            Size        = new Size(435, 28),
            BackColor   = Color.FromArgb(40, 40, 60),
            ForeColor   = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        panelForm.Controls.AddRange(new Control[] { lbl, campo });
        y += gap;
    }

    private Label CrearLabel(string texto, int x, int y) => new Label
    {
        Text      = texto,
        ForeColor = Color.FromArgb(180, 180, 210),
        Location  = new Point(x, y),
        AutoSize  = true
    };

    private Button CrearBoton(string texto, Color color, Point ubicacion, Size tamanio)
    {
        var btn = new Button
        {
            Text      = texto,
            Location  = ubicacion,
            Size      = tamanio,
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor    = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private Button CrearBotonMini(string texto, Color color, Point ubicacion)
    {
        var btn = new Button
        {
            Text      = texto,
            Location  = ubicacion,
            Size      = new Size(105, 22),
            BackColor = color,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            Cursor    = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }
}
