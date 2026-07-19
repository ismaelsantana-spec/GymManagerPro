// ============================================================
//  FormConfiguracion.cs — Configuración de correo SMTP
//  Carpeta: Presentacion/
//  GymManager Pro | Proyecto Universitario
// ============================================================

using GymManagerPro.AccesoDatos;
using GymManagerPro.LogicaNegocio;

namespace GymManagerPro.Presentacion;

public class FormConfiguracion : Form
{
    private readonly ConfiguracionRepository _repo = new();

    private CheckBox chkHabilitado = null!;
    private TextBox txtServidor = null!, txtCorreo = null!, txtContrasena = null!, txtNombre = null!;
    private NumericUpDown nudPuerto = null!;
    private CheckBox chkSsl = null!;

    public FormConfiguracion()
    {
        InicializarComponentes();
        CargarConfiguracion();
    }

    private void InicializarComponentes()
    {
        Text = "GymManager Pro — Configuración de Correo";
        Size = new Size(560, 520);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(18, 18, 30);
        Font = new Font("Segoe UI", 9.5f);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        int x = 30, y = 20, g = 58;

        Controls.Add(new Label { Text = "⚙️ Configuración de Correo Electrónico", Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White, Location = new Point(x, y), AutoSize = true });

        // Aviso
        var lblAviso = new Panel { Location = new Point(x, y + 40), Size = new Size(490, 55), BackColor = Color.FromArgb(40, 60, 30) };
        lblAviso.Controls.Add(new Label
        {
            Text = "💡 Para Gmail: usa una \"Contraseña de aplicación\" (no tu contraseña normal).\n" +
                   "Actívala en: Cuenta Google → Seguridad → Verificación 2 pasos → Contraseñas de app",
            ForeColor = Color.FromArgb(160, 210, 120),
            Location = new Point(8, 6),
            Size = new Size(478, 42),
            Font = new Font("Segoe UI", 8)
        });
        Controls.Add(lblAviso);

        // Habilitado
        chkHabilitado = new CheckBox { Text = "✅ Habilitar envío de correos", ForeColor = Color.White, Location = new Point(x, y + 108), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        Controls.Add(chkHabilitado);

        // Servidor SMTP
        Controls.Add(Etiqueta("Servidor SMTP", x, y + 108 + g - 5));
        txtServidor = Campo(new Point(x, y + 126 + g - 5), 240);
        txtServidor.Text = "smtp.gmail.com";

        Controls.Add(Etiqueta("Puerto", x + 260, y + 108 + g - 5));
        nudPuerto = new NumericUpDown { Location = new Point(x + 260, y + 126 + g - 5), Size = new Size(90, 28), Minimum = 1, Maximum = 65535, BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White };
        nudPuerto.Value = 587;
        Controls.Add(nudPuerto);

        chkSsl = new CheckBox { Text = "Usar SSL/TLS", ForeColor = Color.FromArgb(180, 180, 210), Location = new Point(x + 365, y + 128 + g - 5), AutoSize = true, Checked = true };
        Controls.Add(chkSsl);

        // Correo remitente
        Controls.Add(Etiqueta("Correo remitente *", x, y + 108 + g * 2 - 5));
        txtCorreo = Campo(new Point(x, y + 126 + g * 2 - 5), 490);
        txtCorreo.PlaceholderText = "tucorreo@gmail.com";

        // Contraseña
        Controls.Add(Etiqueta("Contraseña de aplicación *", x, y + 108 + g * 3 - 5));
        txtContrasena = Campo(new Point(x, y + 126 + g * 3 - 5), 490);
        txtContrasena.UseSystemPasswordChar = true;
        txtContrasena.PlaceholderText = "Contraseña de app de 16 caracteres";

        // Nombre remitente
        Controls.Add(Etiqueta("Nombre del remitente", x, y + 108 + g * 4 - 5));
        txtNombre = Campo(new Point(x, y + 126 + g * 4 - 5), 490);
        txtNombre.Text = "GymManager Pro";

        // Botones
        var btnGuardar = Boton("💾 Guardar configuración", Color.FromArgb(50, 160, 80), new Point(x, y + 130 + g * 5), new Size(200, 38));
        var btnProbar = Boton("📧 Probar conexión", Color.FromArgb(50, 100, 200), new Point(x + 210, y + 130 + g * 5), new Size(180, 38));
        var btnCancelar = Boton("❌ Cancelar", Color.FromArgb(100, 40, 40), new Point(x + 400, y + 130 + g * 5), new Size(120, 38));

        btnGuardar.Click += (s, e) => GuardarConfiguracion();
        btnProbar.Click += (s, e) => ProbarConexion();
        btnCancelar.Click += (s, e) => Close();

        Controls.AddRange(new Control[] { btnGuardar, btnProbar, btnCancelar });
    }

    private void CargarConfiguracion()
    {
        var config = _repo.ObtenerConfigEmail();
        chkHabilitado.Checked = config.Habilitado;
        txtServidor.Text = config.ServidorSmtp;
        nudPuerto.Value = config.Puerto;
        chkSsl.Checked = config.UsarSsl;
        txtCorreo.Text = config.CorreoRemitente;
        txtContrasena.Text = config.Contrasena;
        txtNombre.Text = config.NombreRemitente;
    }

    private void GuardarConfiguracion()
    {
        var config = new ConfiguracionEmail
        {
            Habilitado = chkHabilitado.Checked,
            ServidorSmtp = txtServidor.Text.Trim(),
            Puerto = (int)nudPuerto.Value,
            UsarSsl = chkSsl.Checked,
            CorreoRemitente = txtCorreo.Text.Trim(),
            Contrasena = txtContrasena.Text,
            NombreRemitente = txtNombre.Text.Trim()
        };
        _repo.GuardarConfigEmail(config);
        MessageBox.Show("✅ Configuración guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ProbarConexion()
    {
        if (string.IsNullOrWhiteSpace(txtCorreo.Text))
        { MessageBox.Show("Ingresa un correo remitente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        string destinatario = Microsoft.VisualBasic.Interaction.InputBox(
            "Ingresa el correo de destino para la prueba:", "Probar correo", txtCorreo.Text);

        if (string.IsNullOrWhiteSpace(destinatario)) return;

        var config = new ConfiguracionEmail
        {
            Habilitado = true,
            ServidorSmtp = txtServidor.Text.Trim(),
            Puerto = (int)nudPuerto.Value,
            UsarSsl = chkSsl.Checked,
            CorreoRemitente = txtCorreo.Text.Trim(),
            Contrasena = txtContrasena.Text,
            NombreRemitente = txtNombre.Text.Trim()
        };

        var servicio = new EmailService(config);
        bool ok = servicio.EnviarCorreo(destinatario, "✅ Prueba GymManager Pro",
            "<h2>¡Conexión exitosa!</h2><p>El sistema de correo de <strong>GymManager Pro</strong> está configurado correctamente.</p>");

        MessageBox.Show(ok ? "✅ Correo enviado exitosamente." : "❌ Error al enviar. Revisa la configuración SMTP.",
            ok ? "Éxito" : "Error", MessageBoxButtons.OK,
            ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private Label Etiqueta(string txt, int x, int y) => new() { Text = txt, ForeColor = Color.FromArgb(180, 180, 210), Location = new Point(x, y), AutoSize = true };
    private TextBox Campo(Point loc, int ancho)
    {
        var t = new TextBox { Location = loc, Size = new Size(ancho, 28), BackColor = Color.FromArgb(40, 40, 60), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
        Controls.Add(t); return t;
    }
    private Button Boton(string txt, Color color, Point loc, Size size)
    {
        var b = new Button { Text = txt, Location = loc, Size = size, BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
        b.FlatAppearance.BorderSize = 0; return b;
    }
}
