using System;
using System.Drawing;
using System.Windows.Forms;
using SIGERE.Controllers;
using SIGERE.Models;

namespace SIGERE.Views
{
    public class FrmGestionUsuarios : Form
    {
        private readonly GestionUsuariosController _controller;
        private int _idSeleccionado = 0;

        private DataGridView dgvUsuarios = null!;
        private TextBox txtNombre = null!;
        private TextBox txtUsuario = null!;
        private TextBox txtPassword = null!;
        private ComboBox cmbRol = null!;
        private TextBox txtCorreo = null!;
        private TextBox txtTelefono = null!;
        private ComboBox cmbEstatus = null!;

        private Button btnNuevo = null!;
        private Button btnGuardar = null!;
        private Button btnEditar = null!;
        private Button btnEliminar = null!;
        private Button btnRegresar = null!;

        public FrmGestionUsuarios()
        {
            _controller = new GestionUsuariosController();
            InicializarComponentes();
            CargarUsuarios();
        }

        private void InicializarComponentes()
        {
            this.Text = "SIGERE - Administración de Usuarios";
            this.Size = new Size(960, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 246, 248);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(13, 27, 64) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "Administración de Usuarios, Roles y Credenciales",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Location = new Point(18, 15),
                AutoSize = true
            });

            btnRegresar = new Button
            {
                Text = "← &Regresar al Menú",
                Location = new Point(775, 12),
                Size = new Size(155, 32),
                BackColor = Color.FromArgb(30, 58, 138),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRegresar.FlatAppearance.BorderColor = Color.FromArgb(96, 165, 250);
            btnRegresar.Click += (s, e) => this.Close();
            pnlHeader.Controls.Add(btnRegresar);

            dgvUsuarios = new DataGridView
            {
                Location = new Point(20, 74),
                Size = new Size(570, 445),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            dgvUsuarios.SelectionChanged += DgvUsuarios_SelectionChanged;

            var grpDatos = new GroupBox
            {
                Text = "Datos de la Cuenta",
                Location = new Point(605, 74),
                Size = new Size(320, 445),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            int y = 28;
            txtNombre = AgregarCampoTexto(grpDatos, "&Nombre Completo:", ref y);
            txtUsuario = AgregarCampoTexto(grpDatos, "&Usuario de Acceso:", ref y);
            txtPassword = AgregarCampoTexto(grpDatos, "&Contraseña (mín. 8 car.):", ref y, esPassword: true);

            grpDatos.Controls.Add(new Label { Text = "&Rol:", Location = new Point(15, y), AutoSize = true, Font = new Font("Segoe UI", 9F) });
            cmbRol = new ComboBox { Location = new Point(15, y + 18), Size = new Size(285, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRol.Items.AddRange(new object[] { "Vendedor", "Gerente" });
            cmbRol.SelectedIndex = 0;
            grpDatos.Controls.Add(cmbRol);
            y += 50;

            txtCorreo = AgregarCampoTexto(grpDatos, "Correo &Electrónico:", ref y);
            txtTelefono = AgregarCampoTexto(grpDatos, "&Teléfono:", ref y);

            grpDatos.Controls.Add(new Label { Text = "E&status:", Location = new Point(15, y), AutoSize = true, Font = new Font("Segoe UI", 9F) });
            cmbEstatus = new ComboBox { Location = new Point(15, y + 18), Size = new Size(285, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEstatus.Items.AddRange(new object[] { "Activo", "Inactivo" });
            cmbEstatus.SelectedIndex = 0;
            grpDatos.Controls.Add(cmbEstatus);
            y += 54;

            btnNuevo = new Button { Text = "&Limpiar", Location = new Point(15, y), Size = new Size(90, 32), BackColor = Color.FromArgb(71, 85, 105), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnNuevo.Click += (s, e) => LimpiarFormulario();

            btnGuardar = new Button { Text = "&Crear", Location = new Point(112, y), Size = new Size(90, 32), BackColor = Color.FromArgb(21, 128, 61), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            btnGuardar.Click += BtnGuardar_Click;

            btnEditar = new Button { Text = "&Actualizar", Location = new Point(210, y), Size = new Size(90, 32), BackColor = Color.FromArgb(31, 111, 178), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            btnEditar.Click += BtnEditar_Click;

            btnEliminar = new Button { Text = "&Eliminar / Dar de Baja Usuario Seleccionado", Location = new Point(15, y + 40), Size = new Size(285, 32), BackColor = Color.FromArgb(185, 28, 28), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            btnEliminar.Click += BtnEliminar_Click;

            grpDatos.Controls.AddRange(new Control[] { btnNuevo, btnGuardar, btnEditar, btnEliminar });
            this.Controls.AddRange(new Control[] { pnlHeader, dgvUsuarios, grpDatos });
        }

        private TextBox AgregarCampoTexto(GroupBox contenedor, string etiqueta, ref int y, bool esPassword = false)
        {
            contenedor.Controls.Add(new Label { Text = etiqueta, Location = new Point(15, y), AutoSize = true, Font = new Font("Segoe UI", 9F) });
            var txt = new TextBox
            {
                Location = new Point(15, y + 18),
                Size = new Size(285, 24),
                Font = new Font("Segoe UI", 9.5F),
                UseSystemPasswordChar = esPassword
            };
            contenedor.Controls.Add(txt);
            y += 48;
            return txt;
        }

        private void CargarUsuarios()
        {
            try
            {
                dgvUsuarios.DataSource = _controller.ListarUsuarios();
                if (dgvUsuarios.Columns["Password"] != null) dgvUsuarios.Columns["Password"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuarios: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvUsuarios_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow?.DataBoundItem is not Usuario u) return;

            _idSeleccionado = u.IdUsuario;
            txtNombre.Text = u.Nombre;
            txtUsuario.Text = u.NombreUsuario;
            txtPassword.Clear();
            cmbRol.SelectedItem = u.Rol;
            txtCorreo.Text = u.CorreoElectronico;
            txtTelefono.Text = u.Telefono;
            cmbEstatus.SelectedItem = u.Estatus;
        }

        private void LimpiarFormulario()
        {
            _idSeleccionado = 0;
            dgvUsuarios.ClearSelection();
            txtNombre.Clear();
            txtUsuario.Clear();
            txtPassword.Clear();
            cmbRol.SelectedIndex = 0;
            txtCorreo.Clear();
            txtTelefono.Clear();
            cmbEstatus.SelectedIndex = 0;
            txtNombre.Focus();
        }

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            try
            {
                string rol = cmbRol.SelectedItem?.ToString() ?? "Vendedor";
                int id = _controller.RegistrarUsuario(txtNombre.Text, txtUsuario.Text, txtPassword.Text, rol, txtCorreo.Text, txtTelefono.Text);
                MessageBox.Show($"Usuario registrado correctamente (ID #{id}).", "Usuario Creado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarUsuarios();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            try
            {
                string rol = cmbRol.SelectedItem?.ToString() ?? "Vendedor";
                string estatus = cmbEstatus.SelectedItem?.ToString() ?? "Activo";
                if (_controller.EditarUsuario(_idSeleccionado, txtNombre.Text, txtUsuario.Text, rol, txtCorreo.Text, txtTelefono.Text, estatus, txtPassword.Text))
                {
                    MessageBox.Show("Datos del usuario actualizados correctamente.", "Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarUsuarios();
                    LimpiarFormulario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (_idSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un usuario de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Confirmas eliminar o dar de baja este usuario?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (_controller.EliminarUsuario(_idSeleccionado, out bool fueBajaLogica))
                {
                    if (fueBajaLogica)
                    {
                        MessageBox.Show(
                            "El usuario tiene historial operativo; se aplicó baja lógica (Inactivo) para preservar auditoría.",
                            "Baja Lógica",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show(
                            "Usuario eliminado correctamente del sistema.",
                            "Usuario Eliminado",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }

                    CargarUsuarios();
                    LimpiarFormulario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Restricción", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
