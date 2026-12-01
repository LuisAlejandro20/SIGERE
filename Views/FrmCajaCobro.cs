using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SIGERE.Controllers;
using SIGERE.Models;
using SIGERE.Patterns.Strategy;

namespace SIGERE.Views
{
    public class FrmCajaCobro : Form
    {
        private readonly CajaController _controller;
        private readonly List<IEstrategiaPago> _estrategiasPago;

        private ComboBox cmbFiltroEstatus = null!;
        private DataGridView dgvVentas = null!;
        private ComboBox cmbMetodoPago = null!;
        private NumericUpDown numMontoRecibido = null!;
        private TextBox txtReferencia = null!;
        private Button btnCobrar = null!;
        private TextBox txtComprobante = null!;

        public FrmCajaCobro()
        {
            _controller = new CajaController();
            _estrategiasPago = new List<IEstrategiaPago>
            {
                new PagoEfectivoStrategy(),
                new PagoTarjetaStrategy(),
                new PagoTransferenciaStrategy()
            };

            InicializarComponentes();
            CargarVentas();
        }

        private void InicializarComponentes()
        {
            this.Text = "SIGERE - Caja y Emisión de Comprobantes";
            this.Size = new Size(940, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 246, 248);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(13, 27, 64) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "Caja, Procesamiento de Cobros y Comprobantes",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Location = new Point(18, 15),
                AutoSize = true
            });

            var btnRegresar = new Button
            {
                Text = "← &Regresar al Menú",
                Location = new Point(755, 12),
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

            var lblFiltro = new Label { Text = "&Mostrar Ventas:", Location = new Point(20, 72), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            cmbFiltroEstatus = new ComboBox { Location = new Point(130, 69), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFiltroEstatus.Items.AddRange(new object[] { "Pendiente", "Pagada" });
            cmbFiltroEstatus.SelectedIndex = 0;
            cmbFiltroEstatus.SelectedIndexChanged += (s, e) => CargarVentas();

            var btnRefrescar = new Button { Text = "&Actualizar Lista", Location = new Point(295, 68), Size = new Size(130, 27), BackColor = Color.FromArgb(31, 111, 178), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnRefrescar.Click += (s, e) => CargarVentas();

            dgvVentas = new DataGridView
            {
                Location = new Point(20, 105),
                Size = new Size(540, 210),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            dgvVentas.SelectionChanged += DgvVentas_SelectionChanged;

            var grpCobro = new GroupBox
            {
                Text = "Procesar Cobro",
                Location = new Point(20, 328),
                Size = new Size(540, 195),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            var lblMetodo = new Label { Text = "&Método de Pago:", Location = new Point(15, 32), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            cmbMetodoPago = new ComboBox { Location = new Point(140, 29), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var est in _estrategiasPago) cmbMetodoPago.Items.Add(est.NombreMetodo);
            cmbMetodoPago.SelectedIndex = 0;
            cmbMetodoPago.SelectedIndexChanged += (s, e) =>
            {
                _controller.EstablecerEstrategiaPago(_estrategiasPago[cmbMetodoPago.SelectedIndex]);
                bool esEfectivo = cmbMetodoPago.SelectedIndex == 0;
                numMontoRecibido.Enabled = esEfectivo;
                txtReferencia.Enabled = !esEfectivo;
            };

            var lblMonto = new Label { Text = "&Efectivo Recibido:", Location = new Point(15, 72), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            numMontoRecibido = new NumericUpDown { Location = new Point(140, 69), Size = new Size(150, 25), Maximum = 1000000, DecimalPlaces = 2 };

            var lblRef = new Label { Text = "&Referencia / Folio:", Location = new Point(15, 112), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtReferencia = new TextBox { Location = new Point(140, 109), Size = new Size(240, 25), Enabled = false };

            btnCobrar = new Button
            {
                Text = "&Confirmar Cobro y Emitir Comprobante",
                Location = new Point(140, 146),
                Size = new Size(370, 34),
                BackColor = Color.FromArgb(21, 128, 61),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnCobrar.Click += BtnCobrar_Click;

            grpCobro.Controls.AddRange(new Control[] { lblMetodo, cmbMetodoPago, lblMonto, numMontoRecibido, lblRef, txtReferencia, btnCobrar });

            var grpTicket = new GroupBox
            {
                Text = "Vista Previa del Comprobante",
                Location = new Point(575, 105),
                Size = new Size(330, 418),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            txtComprobante = new TextBox
            {
                Location = new Point(12, 26),
                Size = new Size(305, 378),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 9F),
                BackColor = Color.White
            };
            grpTicket.Controls.Add(txtComprobante);

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, lblFiltro, cmbFiltroEstatus, btnRefrescar, dgvVentas, grpCobro, grpTicket
            });
        }

        private void CargarVentas(bool conservarComprobante = false)
        {
            try
            {
                string estatus = cmbFiltroEstatus.SelectedItem?.ToString() ?? "Pendiente";
                var ventas = _controller.ObtenerVentas(estatus);

                dgvVentas.SelectionChanged -= DgvVentas_SelectionChanged;
                dgvVentas.DataSource = ventas;
                btnCobrar.Enabled = estatus == "Pendiente" && ventas.Count > 0;

                foreach (string col in new[] { "IdUsuario", "Detalles" })
                    if (dgvVentas.Columns[col] != null) dgvVentas.Columns[col].Visible = false;

                if (!conservarComprobante)
                {
                    if (ventas.Count == 0)
                        txtComprobante.Clear();
                    else
                        DgvVentas_SelectionChanged(dgvVentas, EventArgs.Empty);
                }

                dgvVentas.SelectionChanged += DgvVentas_SelectionChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ventas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvVentas_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvVentas.CurrentRow?.DataBoundItem is not Venta v)
            {
                txtComprobante.Clear();
                return;
            }

            try
            {
                var detalles = _controller.ObtenerDetalles(v.IdVenta);
                txtComprobante.Text = _controller.GenerarTextoComprobante(v, detalles, v.MetodoPago, v.ReferenciaPago, 0m);
            }
            catch (Exception ex)
            {
                txtComprobante.Text = $"No se pudieron cargar los detalles: {ex.Message}";
            }
        }

        private void BtnCobrar_Click(object? sender, EventArgs e)
        {
            if (dgvVentas.CurrentRow?.DataBoundItem is not Venta v)
            {
                MessageBox.Show("Selecciona una venta pendiente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resultado = _controller.ProcesarCobro(v, numMontoRecibido.Value, txtReferencia.Text);
            if (resultado.Exitoso)
            {
                var detalles = _controller.ObtenerDetalles(v.IdVenta);
                string metodo = cmbMetodoPago.SelectedItem?.ToString() ?? "Efectivo";
                txtComprobante.Text = _controller.GenerarTextoComprobante(v, detalles, metodo, resultado.Referencia, resultado.Cambio);

                MessageBox.Show(resultado.Mensaje, "Cobro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                numMontoRecibido.Value = 0;
                txtReferencia.Clear();
                CargarVentas(conservarComprobante: true);
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error de Cobro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
