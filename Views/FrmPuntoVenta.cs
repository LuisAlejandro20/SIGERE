using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SIGERE.Controllers;
using SIGERE.Models;
using SIGERE.Patterns.Observer;
using SIGERE.Patterns.Strategy;

namespace SIGERE.Views
{
    public class FrmPuntoVenta : Form, IObservadorInventario
    {
        private readonly VentaController _controller;
        private readonly BindingList<DetalleVenta> _carrito = new BindingList<DetalleVenta>();
        private readonly List<IEstrategiaDescuento> _estrategias;

        private TextBox txtBuscar = null!;
        private DataGridView dgvCatalogo = null!;
        private NumericUpDown numCantidad = null!;
        private DataGridView dgvCarrito = null!;
        private ComboBox cmbTipoCliente = null!;
        private Label lblTotales = null!;
        private Button btnRegresar = null!;

        public FrmPuntoVenta()
        {
            _controller = new VentaController();
            _estrategias = new List<IEstrategiaDescuento>
            {
                new DescuentoPublicoGeneral(),
                new DescuentoTallerTecnico(),
                new DescuentoMayoreo()
            };

            InicializarComponentes();
            CargarCatalogo();
            InventarioSubject.Instancia.Suscribir(this);
        }

        private void InicializarComponentes()
        {
            this.Text = "SIGERE - Registro de Ventas";
            this.Size = new Size(960, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 246, 248);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(13, 27, 64) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "Registro de Ventas y Cotización de Carrito",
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

            var lblBus = new Label { Text = "&Buscar Refacción:", Location = new Point(20, 72), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            txtBuscar = new TextBox { Location = new Point(140, 69), Size = new Size(260, 25), AccessibleName = "Buscar refacción" };
            var btnBuscar = new Button { Text = "&Buscar", Location = new Point(410, 68), Size = new Size(90, 27), BackColor = Color.FromArgb(31, 111, 178), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBuscar.Click += (s, e) => CargarCatalogo();

            dgvCatalogo = new DataGridView
            {
                Location = new Point(20, 105),
                Size = new Size(900, 165),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            var lblCant = new Label { Text = "&Cantidad:", Location = new Point(20, 282), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            numCantidad = new NumericUpDown { Location = new Point(90, 279), Size = new Size(70, 25), Minimum = 1, Maximum = 500, Value = 1 };

            var btnAgregar = new Button { Text = "&Agregar al Carrito", Location = new Point(175, 277), Size = new Size(160, 29), BackColor = Color.FromArgb(31, 111, 178), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            btnAgregar.Click += BtnAgregar_Click;

            var lblTarifa = new Label { Text = "&Tarifa / Descuento:", Location = new Point(480, 282), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            cmbTipoCliente = new ComboBox { Location = new Point(605, 279), Size = new Size(315, 25), DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Seleccionar tarifa de descuento" };
            foreach (var est in _estrategias) cmbTipoCliente.Items.Add(est.Nombre);
            cmbTipoCliente.SelectedIndex = 0;
            cmbTipoCliente.SelectedIndexChanged += (s, e) =>
            {
                _controller.EstablecerEstrategiaDescuento(_estrategias[cmbTipoCliente.SelectedIndex]);
                ActualizarTotales();
            };

            dgvCarrito = new DataGridView
            {
                Location = new Point(20, 318),
                Size = new Size(900, 165),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                DataSource = _carrito
            };

            var btnQuitar = new Button { Text = "&Quitar Artículo", Location = new Point(20, 496), Size = new Size(140, 36), BackColor = Color.FromArgb(185, 28, 28), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            btnQuitar.Click += (s, e) =>
            {
                if (dgvCarrito.CurrentRow?.DataBoundItem is DetalleVenta d)
                {
                    _carrito.Remove(d);
                    ActualizarTotales();
                }
            };

            lblTotales = new Label
            {
                Location = new Point(175, 496),
                Size = new Size(490, 38),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(13, 27, 64),
                Text = "Subtotal: $0.00  |  Descuento: $0.00  |  TOTAL: $0.00"
            };

            var btnEnviarCaja = new Button
            {
                Text = "&Registrar y Enviar a Caja",
                Location = new Point(680, 496),
                Size = new Size(240, 36),
                BackColor = Color.FromArgb(21, 128, 61),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnEnviarCaja.Click += BtnEnviarCaja_Click;

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, lblBus, txtBuscar, btnBuscar, dgvCatalogo,
                lblCant, numCantidad, btnAgregar, lblTarifa, cmbTipoCliente,
                dgvCarrito, btnQuitar, lblTotales, btnEnviarCaja
            });
        }

        private void CargarCatalogo()
        {
            try
            {
                dgvCatalogo.DataSource = _controller.BuscarDisponibles(txtBuscar.Text);
                if (dgvCatalogo.Columns["IdRefaccion"] != null)
                    dgvCatalogo.Columns["IdRefaccion"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar catálogo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAgregar_Click(object? sender, EventArgs e)
        {
            if (dgvCatalogo.CurrentRow?.DataBoundItem is not Refaccion r) return;

            int cant = (int)numCantidad.Value;
            var existente = _carrito.FirstOrDefault(x => x.IdRefaccion == r.IdRefaccion);
            int totalSolicitado = (existente?.Cantidad ?? 0) + cant;

            if (totalSolicitado > r.StockActual)
            {
                MessageBox.Show($"Stock insuficiente. Disponible: {r.StockActual}.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existente != null)
            {
                existente.Cantidad += cant;
                dgvCarrito.Refresh();
            }
            else
            {
                _carrito.Add(new DetalleVenta
                {
                    IdRefaccion = r.IdRefaccion,
                    Codigo = r.Codigo,
                    Nombre = r.Nombre,
                    Cantidad = cant,
                    PrecioUnitario = r.PrecioVenta
                });
            }

            if (dgvCarrito.Columns["IdRefaccion"] != null)
                dgvCarrito.Columns["IdRefaccion"].Visible = false;

            ActualizarTotales();
        }

        private void ActualizarTotales()
        {
            var (sub, desc, tot) = _controller.CalcularTotales(_carrito.ToList());
            lblTotales.Text = $"Subtotal: {sub:C2}  |  Descuento: -{desc:C2}  |  TOTAL: {tot:C2}";
        }

        private void BtnEnviarCaja_Click(object? sender, EventArgs e)
        {
            int idVenta = _controller.GuardarVentaPendiente(_carrito.ToList(), out string error);
            if (idVenta > 0)
            {
                MessageBox.Show($"Venta VTA-{idVenta} registrada correctamente y enviada a Caja para cobro.", "Venta Registrada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _carrito.Clear();
                ActualizarTotales();
            }
            else
            {
                MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void AlActualizarInventario(EventoInventario evento)
        {
            if (this.IsDisposed || !this.IsHandleCreated)
                return;

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => AlActualizarInventario(evento)));
                return;
            }

            CargarCatalogo();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            InventarioSubject.Instancia.Desuscribir(this);
            base.OnFormClosed(e);
        }
    }
}
