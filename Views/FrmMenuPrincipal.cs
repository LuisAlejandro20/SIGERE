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
            this.Size = new Size(860, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(241, 245, 249);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 94,
                BackColor = Color.FromArgb(13, 27, 64)
            };

            var pnlAcentoHeader = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 4,
                BackColor = Color.FromArgb(31, 111, 178)
            };
            pnlHeader.Controls.Add(pnlAcentoHeader);

            var lblMarca = new Label
            {
                Text = "ELECTRÓNICA ARANDA",
                ForeColor = Color.FromArgb(96, 165, 250),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Location = new Point(28, 16),
                AutoSize = true
            };

            var lblTitulo = new Label
            {
                Text = "SIGERE — Sistema de Gestión de Refaccionaria",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                Location = new Point(26, 36),
                AutoSize = true
            };

            var pnlSesion = new Panel
            {
                Location = new Point(552, 18),
                Size = new Size(266, 54),
                BackColor = Color.FromArgb(22, 42, 92)
            };

            lblUsuarioActivo = new Label
            {
                Text = "Usuario: --",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(12, 8),
                Size = new Size(242, 18),
                AutoEllipsis = true
            };

            lblRolActivo = new Label
            {
                Text = "Rol: --",
                ForeColor = Color.FromArgb(134, 239, 172),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Location = new Point(12, 29),
                AutoSize = true
            };

            pnlSesion.Controls.AddRange(new Control[] { lblUsuarioActivo, lblRolActivo });
            pnlHeader.Controls.AddRange(new Control[] { lblMarca, lblTitulo, pnlSesion });

            var lblInstruccion = new Label
            {
                Text = "Módulos Operativos",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(32, 112),
                AutoSize = true
            };

            var lblSubtitulo = new Label
            {
                Text = "Selecciona el área de trabajo que deseas gestionar:",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(32, 136),
                AutoSize = true
            };

            // Fila 1: Ventas y Caja
            btnPuntoVenta = CrearBotonModulo("&1. Registro de Ventas\nCaptura de carrito, tarifas y envío a caja", 32, 172, Color.FromArgb(21, 128, 61));
            btnPuntoVenta.Click += (s, e) => AbrirFormularioUnico<FrmPuntoVenta>();

            btnCajaCobro = CrearBotonModulo("&2. Caja y Comprobantes\nCobro de ventas pendientes y emisión de tickets", 436, 172, Color.FromArgb(15, 118, 110));
            btnCajaCobro.Click += (s, e) => AbrirFormularioUnico<FrmCajaCobro>();

            // Fila 2: Inventario (Observer)
            btnConsultaDisp = CrearBotonModulo("&3. Consulta de Disponibilidad\nExistencias, ubicación y estado de stock en tiempo real", 32, 268, Color.FromArgb(31, 111, 178));
            btnConsultaDisp.Click += (s, e) => AbrirFormularioUnico<FrmConsultaDisponibilidad>();

            btnRecepcionMercancia = CrearBotonModulo("&4. Recepción de Mercancía\nEntradas por compra, devoluciones y ajustes", 436, 268, Color.FromArgb(29, 78, 216));
            btnRecepcionMercancia.Click += (s, e) => AbrirFormularioUnico<FrmRecepcionMercancia>();

            // Fila 3: Administración (Gerente)
            btnOrdenesCompra = CrearBotonModulo("&5. Órdenes de Reabastecimiento\nAlertas de stock crítico y pedidos a proveedores", 32, 364, Color.FromArgb(180, 83, 9));
            btnOrdenesCompra.Click += (s, e) => AbrirFormularioUnico<FrmOrdenesCompra>();

            btnGestionUsuarios = CrearBotonModulo("&6. Administración de Usuarios\nControl de accesos, roles y estatus del personal", 436, 364, Color.FromArgb(91, 33, 182));
            btnGestionUsuarios.Click += (s, e) => AbrirFormularioUnico<FrmGestionUsuarios>();

            var pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 64,
                BackColor = Color.White
            };

            var pnlLineaFooter = new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Color.FromArgb(203, 213, 225)
            };

            var lblPie = new Label
            {
                Text = "SIGERE · Electrónica Aranda  |  Panel de Control",
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                Location = new Point(32, 24),
                AutoSize = true
            };

            // Cerrar Sesión
            btnCerrarSesion = new Button
            {
                Text = "&Cerrar Sesión",
                Location = new Point(650, 13),
                Size = new Size(168, 38),
                BackColor = Color.FromArgb(185, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.Click += BtnCerrarSesion_Click;

            pnlFooter.Controls.AddRange(new Control[] { pnlLineaFooter, lblPie, btnCerrarSesion });

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, lblInstruccion, lblSubtitulo,
                btnPuntoVenta, btnCajaCobro,
                btnConsultaDisp, btnRecepcionMercancia,
                btnOrdenesCompra, btnGestionUsuarios,
                pnlFooter
            });
        }

        private Button CrearBotonModulo(string texto, int x, int y, Color colorAcento)
        {
            var btn = new Button
            {
                Text = texto,
                Location = new Point(x, y),
                Size = new Size(382, 80),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(15, 23, 42),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(22, 0, 12, 0),
                Cursor = Cursors.Hand,
                Tag = colorAcento
            };

            btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 250, 252);

            btn.Paint += (s, e) =>
            {
                Color barra = btn.Enabled ? (Color)btn.Tag! : Color.FromArgb(148, 163, 184);
                using var brush = new SolidBrush(barra);
                e.Graphics.FillRectangle(brush, 0, 0, 7, btn.Height);
            };

            return btn;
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
                Color deshabilitado = Color.FromArgb(226, 232, 240);
                Color textoDeshabilitado = Color.FromArgb(148, 163, 184);
                btnRecepcionMercancia.BackColor = deshabilitado;
                btnOrdenesCompra.BackColor = deshabilitado;
                btnGestionUsuarios.BackColor = deshabilitado;
                btnRecepcionMercancia.ForeColor = textoDeshabilitado;
                btnOrdenesCompra.ForeColor = textoDeshabilitado;
                btnGestionUsuarios.ForeColor = textoDeshabilitado;
            }
        }

        private void AbrirFormularioUnico<T>() where T : Form, new()
        {
            this.Hide();
            using (var form = new T())
            {
                form.ShowDialog();
            }

            if (!this.IsDisposed)
            {
                this.Show();
                this.Activate();
            }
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