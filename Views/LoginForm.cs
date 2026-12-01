using System;
using System.Drawing;
using System.Windows.Forms;
using SIGERE.Controllers;

namespace SIGERE.Views
{
    public class LoginForm : Form
    {
        private readonly UsuarioController _controller;

        private Panel pnlHeader = null!;
        private Label lblTitulo = null!;
        private Label lblUsuario = null!;
        private TextBox txtUsuario = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblError = null!;
        private Button btnIngresar = null!;
        private LinkLabel lnkRecuperar = null!;

        public LoginForm()
        {
            _controller = new UsuarioController();
            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            this.Text = "SIGERE - Inicio de Sesión";
            this.Size = new Size(420, 360);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 246, 248);

            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(13, 27, 64)
            };

            lblTitulo = new Label
            {
                Text = "SIGERE · Electrónica Aranda",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Location = new Point(20, 17),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitulo);

            lblUsuario = new Label
            {
                Text = "&Usuario:",
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(40, 85),
                AutoSize = true
            };

            txtUsuario = new TextBox
            {
                Location = new Point(40, 108),
                Size = new Size(320, 27),
                Font = new Font("Segoe UI", 10F),
                AccessibleName = "Nombre de usuario",
                TabIndex = 0
            };

            lblPassword = new Label
            {
                Text = "&Contraseña:",
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(40, 150),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(40, 173),
                Size = new Size(320, 27),
                Font = new Font("Segoe UI", 10F),
                UseSystemPasswordChar = true,
                AccessibleName = "Contraseña",
                TabIndex = 1
            };

            lblError = new Label
            {
                Text = string.Empty,
                ForeColor = Color.FromArgb(185, 28, 28),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(40, 208),
                Size = new Size(320, 32),
                Visible = false
            };

            btnIngresar = new Button
            {
                Text = "&Iniciar Sesión",
                Location = new Point(40, 248),
                Size = new Size(320, 36),
                BackColor = Color.FromArgb(31, 111, 178),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AccessibleName = "Iniciar sesión en SIGERE",
                TabIndex = 2
            };
            btnIngresar.Click += BtnIngresar_Click;

            lnkRecuperar = new LinkLabel
            {
                Text = "¿Olvidaste tu contraseña? Recuperar acceso",
                Location = new Point(85, 295),
                AutoSize = true,
                LinkColor = Color.FromArgb(13, 27, 64),
                TabIndex = 3
            };
            lnkRecuperar.LinkClicked += LnkRecuperar_LinkClicked;

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, lblUsuario, txtUsuario, lblPassword, txtPassword, lblError, btnIngresar, lnkRecuperar
            });

            this.AcceptButton = btnIngresar;
        }

        private void BtnIngresar_Click(object? sender, EventArgs e)
        {
            lblError.Visible = false;

            if (_controller.IniciarSesion(txtUsuario.Text, txtPassword.Text, out string mensajeError))
            {
                txtPassword.Clear();
                this.Hide();

                using (FrmMenuPrincipal menu = new FrmMenuPrincipal())
                {
                    menu.ShowDialog();
                }

                if (!this.IsDisposed)
                {
                    txtUsuario.Clear();
                    txtUsuario.Focus();
                    this.Show();
                }
            }
            else
            {
                lblError.Text = "⚠ " + mensajeError;
                lblError.Visible = true;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void LnkRecuperar_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            string dato = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingresa tu correo electrónico o teléfono registrado:",
                "Recuperar Acceso - SIGERE",
                "");

            if (string.IsNullOrWhiteSpace(dato)) return;

            bool exito = _controller.RecuperarAcceso(dato, out string mensaje);
            MessageBox.Show(mensaje, "Recuperación de Acceso",
                MessageBoxButtons.OK, exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
    }
}
