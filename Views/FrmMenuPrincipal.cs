using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SIGERE.Controllers;
using SIGERE.Models;

namespace SIGERE.Views
{
    public class FrmMenuPrincipal : Form
    {
        private readonly UsuarioController _usuarioController;

        private Label lblUsuarioActivo = null!;
        private Label lblRolActivo = null!;

        private Button btnPuntoVenta = null!;
        private Button btnCajaCobro = null!;
        private Button btnConsultaDisp = null!;
        private Button btnRecepcionMercancia = null!;
        private Button btnOrdenesCompra = null!;
        private Button btnGestionUsuarios = null!;
        private Button btnCerrarSesion = null!;

        public FrmMenuPrincipal()
        {
            _usuarioController = new UsuarioController();
            InicializarComponentes();
            ConfigurarSesionYPermisos();
        }

        private void InicializarComponentes()
        {
            this.Text = "SIGERE - Menú Principal";
            this.Size = new Size(760, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 246, 248);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 76,
                BackColor = Color.FromArgb(13, 27, 64)
            };

            var lblTitulo = new Label
            {
                Text = "SIGERE — Sistema de Gestión de Refaccionaria",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Location = new Point(22, 14),
                AutoSize = true
            };

            lblUsuarioActivo = new Label
            {
                Text = "Usuario: --",
                ForeColor = Color.FromArgb(191, 219, 254),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                Location = new Point(24, 44),
                AutoSize = true
            };

            lblRolActivo = new Label
            {
                Text = "Rol: --",
                ForeColor = Color.FromArgb(134, 239, 172),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(560, 44),
                AutoSize = true
            };

            pnlHeader.Controls.AddRange(new Control[] { lblTitulo, lblUsuarioActivo, lblRolActivo });

            var lblInstruccion = new Label
            {
                Text = "Selecciona un módulo operativo:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(28, 92),
                AutoSize = true
            };

            // Fila 1: Ventas y Caja
            btnPuntoVenta = CrearBotonModulo("&1. Registro de Ventas", 28, 124, Color.FromArgb(21, 128, 61));
            btnPuntoVenta.Click += (s, e) => AbrirFormularioUnico<FrmPuntoVenta>();

            btnCajaCobro = CrearBotonModulo("&2. Caja y Comprobantes", 384, 124, Color.FromArgb(15, 118, 110));
            btnCajaCobro.Click += (s, e) => AbrirFormularioUnico<FrmCajaCobro>();

            // Fila 2: Inventario (Observer)
            btnConsultaDisp = CrearBotonModulo("&3. Consulta de Disponibilidad", 28, 206, Color.FromArgb(31, 111, 178));
            btnConsultaDisp.Click += (s, e) => AbrirFormularioUnico<FrmConsultaDisponibilidad>();

            btnRecepcionMercancia = CrearBotonModulo("&4. Recepción de Mercancía", 384, 206, Color.FromArgb(29, 78, 216));
            btnRecepcionMercancia.Click += (s, e) => AbrirFormularioUnico<FrmRecepcionMercancia>();

            // Fila 3: Administración (Gerente)
            btnOrdenesCompra = CrearBotonModulo("&5. Órdenes de Reabastecimiento", 28, 288, Color.FromArgb(180, 83, 9));
            btnOrdenesCompra.Click += (s, e) => AbrirFormularioUnico<FrmOrdenesCompra>();

            btnGestionUsuarios = CrearBotonModulo("&6. Administración de Usuarios", 384, 288, Color.FromArgb(91, 33, 182));
            btnGestionUsuarios.Click += (s, e) => AbrirFormularioUnico<FrmGestionUsuarios>();

            // Cerrar Sesión
            btnCerrarSesion = new Button
            {
                Text = "&Cerrar Sesión",
                Location = new Point(544, 384),
                Size = new Size(170, 40),
                BackColor = Color.FromArgb(185, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCerrarSesion.Click += BtnCerrarSesion_Click;

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, lblInstruccion,
                btnPuntoVenta, btnCajaCobro,
                btnConsultaDisp, btnRecepcionMercancia,
                btnOrdenesCompra, btnGestionUsuarios,
                btnCerrarSesion
            });
        }

        private Button CrearBotonModulo(string texto, int x, int y, Color colorFondo)
        {
            return new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(330, 64),
                BackColor = colorFondo,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void ConfigurarSesionYPermisos()
        {
            if (!SesionUsuario.Instancia.HaySesionActiva || SesionUsuario.Instancia.UsuarioActual == null)
            {
                MessageBox.Show("No se detectó una sesión activa.", "Sesión requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            Usuario actual = SesionUsuario.Instancia.UsuarioActual;
            lblUsuarioActivo.Text = $"Usuario: {actual.Nombre} ({actual.NombreUsuario})";
            lblRolActivo.Text = $"Rol: {actual.Rol}";

            bool esGerente = SesionUsuario.Instancia.EsGerente();

            btnRecepcionMercancia.Enabled = esGerente;
            btnOrdenesCompra.Enabled = esGerente;
            btnGestionUsuarios.Enabled = esGerente;

            if (!esGerente)
            {
                Color deshabilitado = Color.FromArgb(148, 163, 184);
                btnRecepcionMercancia.BackColor = deshabilitado;
                btnOrdenesCompra.BackColor = deshabilitado;
                btnGestionUsuarios.BackColor = deshabilitado;
            }
        }

        private void AbrirFormularioUnico<T>() where T : Form, new()
        {
            Form? abierto = Application.OpenForms.OfType<T>().FirstOrDefault();
            if (abierto != null)
            {
                abierto.BringToFront();
                abierto.Focus();
                return;
            }

            var form = new T();
            form.Show(this);
        }

        private void BtnCerrarSesion_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("¿Deseas cerrar tu sesión actual?", "Cerrar Sesión",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            foreach (Form hijo in this.OwnedForms.ToList())
                hijo.Close();

            _usuarioController.CerrarSesion();
            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (SesionUsuario.Instancia.HaySesionActiva)
                _usuarioController.CerrarSesion();

            base.OnFormClosed(e);
        }
    }
}
