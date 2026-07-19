// ============================================================
//  FormLogin.cs — Formulario de inicio de sesión
//  Carpeta: Presentacion/
//  GymManager Pro | Proyecto Universitario
// ============================================================
// Este formulario es la primera pantalla de la aplicación.
// Valida usuario y contraseña contra el archivo usuarios.json.
// Si es correcto, abre el FormDashboard pasándole el usuario logueado.
// ============================================================

using GymManagerPro.AccesoDatos;
using GymManagerPro.Clases;

namespace GymManagerPro.Presentacion;

public class FormLogin : Form
{
    // ── Controles del formulario ─────────────────────────────
    private Label lblTitulo = null!;
    private Label lblSubtitulo = null!;
    private Label lblUsuario = null!;
    private Label lblContrasena = null!;
    private TextBox txtUsuario = null!;
    private TextBox txtContrasena = null!;
    private Button btnIngresar = null!;
    private PictureBox picLogo = null!;
    private Panel panelCard = null!;
    private CheckBox chkMostrarContrasena = null!;

    // ── Repositorio ──────────────────────────────────────────
    private readonly UsuarioRepository _usuarioRepo = new();

    public FormLogin()
    {
        // Inicializar datos predeterminados si es la primera vez
        _usuarioRepo.InicializarUsuariosPredeterminados();
        new MembresiaRepository().InicializarCatalogoPredeterminado();

        InicializarComponentes();
    }

    private void InicializarComponentes()
    {
        // ── Formulario ───────────────────────────────────────
        Text = "GymManager Pro — Iniciar Sesión";
        Size = new Size(450, 550);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(18, 18, 30);
        Font = new Font("Segoe UI", 9.5f);

        // ── Panel central (card) ─────────────────────────────
        panelCard = new Panel
        {
            Size = new Size(360, 420),
            Location = new Point(45, 60),
            BackColor = Color.FromArgb(30, 30, 48),
            Padding = new Padding(30)
        };
        // Borde redondeado visual con Paint
        panelCard.Paint += (s, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var pen = new Pen(Color.FromArgb(80, 120, 255), 1.5f);
            e.Graphics.DrawRectangle(pen, 0, 0, panelCard.Width - 1, panelCard.Height - 1);
        };

        // ── Logo / ícono ─────────────────────────────────────
        lblTitulo = new Label
        {
            Text = "💪 GymManager Pro",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.FromArgb(100, 160, 255),
            AutoSize = true,
            Location = new Point(40, 30)
        };

        lblSubtitulo = new Label
        {
            Text = "Sistema de Gestión Integral",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(150, 150, 180),
            AutoSize = true,
            Location = new Point(70, 70)
        };

        // ── Usuario ──────────────────────────────────────────
        lblUsuario = new Label
        {
            Text = "Usuario",
            ForeColor = Color.FromArgb(180, 180, 210),
            Location = new Point(30, 120),
            AutoSize = true
        };

        txtUsuario = new TextBox
        {
            Location = new Point(30, 143),
            Size = new Size(300, 30),
            BackColor = Color.FromArgb(45, 45, 68),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Ingresa tu usuario"
        };

        // ── Contraseña ───────────────────────────────────────
        lblContrasena = new Label
        {
            Text = "Contraseña",
            ForeColor = Color.FromArgb(180, 180, 210),
            Location = new Point(30, 185),
            AutoSize = true
        };

        txtContrasena = new TextBox
        {
            Location = new Point(30, 208),
            Size = new Size(300, 30),
            BackColor = Color.FromArgb(45, 45, 68),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            UseSystemPasswordChar = true,
            PlaceholderText = "Ingresa tu contraseña"
        };
        txtContrasena.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) btnIngresar.PerformClick(); };

        // ── Mostrar contraseña ───────────────────────────────
        chkMostrarContrasena = new CheckBox
        {
            Text = "Mostrar contraseña",
            ForeColor = Color.FromArgb(150, 150, 180),
            Location = new Point(30, 245),
            AutoSize = true
        };
        chkMostrarContrasena.CheckedChanged += (s, e) =>
            txtContrasena.UseSystemPasswordChar = !chkMostrarContrasena.Checked;

        // ── Botón Ingresar ───────────────────────────────────
        btnIngresar = new Button
        {
            Text = "INGRESAR",
            Location = new Point(30, 290),
            Size = new Size(300, 42),
            BackColor = Color.FromArgb(70, 130, 255),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnIngresar.FlatAppearance.BorderSize = 0;
        btnIngresar.Click += BtnIngresar_Click;

        // ── Hint de credenciales ─────────────────────────────
        var lblHint = new Label
        {
            Text = "Admin: admin / admin123   |   Recep: recep / recep123",
            ForeColor = Color.FromArgb(100, 100, 130),
            Font = new Font("Segoe UI", 7.5f),
            Location = new Point(15, 345),
            AutoSize = true
        };

        // ── Agregar controles al card ────────────────────────
        panelCard.Controls.AddRange(new Control[]
        {
            lblTitulo, lblSubtitulo,
            lblUsuario, txtUsuario,
            lblContrasena, txtContrasena, chkMostrarContrasena,
            btnIngresar, lblHint
        });

        Controls.Add(panelCard);
    }

    private void BtnIngresar_Click(object? sender, EventArgs e)
    {
        string usuario = txtUsuario.Text.Trim();
        string contrasena = txtContrasena.Text;

        if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
        {
            MessageBox.Show("Por favor ingresa usuario y contraseña.", "Campos vacíos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Usuario? usuarioValido = _usuarioRepo.ValidarLogin(usuario, contrasena);

        if (usuarioValido != null)
        {
            // Login exitoso: abrir Dashboard y cerrar Login
            var dashboard = new FormDashboard(usuarioValido);
            dashboard.Show();
            Hide();
            dashboard.FormClosed += (s, args) => Close();
        }
        else
        {
            MessageBox.Show("Usuario o contraseña incorrectos.", "Error de autenticación",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtContrasena.Clear();
            txtContrasena.Focus();
        }
    }
}
