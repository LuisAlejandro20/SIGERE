using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SIGERE.Controllers;
using SIGERE.Models;
using SIGERE.Patterns.Observer;

namespace SIGERE.Views
{
    public class FrmConsultaDisponibilidad : Form, IObservadorInventario
    {
        private readonly ConsultaInventarioController _controller;

        private Panel pnlHeader = null!;
        private TextBox txtBuscar = null!;
        private ComboBox cmbCategoria = null!;
        private ComboBox cmbEstado = null!;
        private Button btnBuscar = null!;
        private DataGridView dgvInventario = null!;
        private GroupBox grpDetalle = null!;
        private Label lblDetalleInfo = null!;
        private Label lblResumen = null!;
        private Label lblNotificacion = null!;
        private Button btnRegresar = null!;

        public FrmConsultaDisponibilidad()
        {
            _controller = new ConsultaInventarioController();
            InicializarComponentes();
            CargarFiltros();
            CargarDatos();
            InventarioSubject.Instancia.Suscribir(this);
        }

        private void InicializarComponentes()
        {
            this.Text = "SIGERE - Consulta de Disponibilidad";
            this.Size = new Size(920, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 246, 248);

            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(13, 27, 64) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "Consulta de Disponibilidad de Refacciones",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Location = new Point(18, 15),
                AutoSize = true
            });

            btnRegresar = new Button
            {
                Text = "← &Regresar al Menú",
                Location = new Point(725, 12),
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

            var lblBuscar = new Label { Text = "&Buscar (Código o Nombre):", Location = new Point(20, 72), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            txtBuscar = new TextBox { Location = new Point(20, 92), Size = new Size(260, 25), AccessibleName = "Buscar por código o nombre" };

            var lblCat = new Label { Text = "&Categoría:", Location = new Point(295, 72), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            cmbCategoria = new ComboBox { Location = new Point(295, 92), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Filtrar por categoría" };

            var lblEst = new Label { Text = "&Estado:", Location = new Point(490, 72), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            cmbEstado = new ComboBox { Location = new Point(490, 92), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Filtrar por estado de stock" };
            cmbEstado.Items.AddRange(new object[] { "Todos", "Disponible", "Stock Bajo", "Agotado" });
            cmbEstado.SelectedIndex = 0;

            btnBuscar = new Button
            {
                Text = "&Filtrar",
                Location = new Point(655, 90),
                Size = new Size(110, 28),
                BackColor = Color.FromArgb(31, 111, 178),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnBuscar.Click += (s, e) => CargarDatos();

            dgvInventario = new DataGridView
            {
                Location = new Point(20, 132),
                Size = new Size(860, 270),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            dgvInventario.SelectionChanged += DgvInventario_SelectionChanged;
            dgvInventario.CellFormatting += DgvInventario_CellFormatting;

            grpDetalle = new GroupBox
            {
                Text = "Ficha de Refacción Seleccionada",
                Location = new Point(20, 412),
                Size = new Size(860, 82),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            lblDetalleInfo = new Label
            {
                Text = "Selecciona una refacción de la tabla para ver su ubicación, precio y nivel mínimo.",
                Location = new Point(15, 28),
                Size = new Size(830, 42),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular)
            };
            grpDetalle.Controls.Add(lblDetalleInfo);

            lblResumen = new Label { Location = new Point(20, 504), Size = new Size(420, 22), Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            lblNotificacion = new Label
            {
                Location = new Point(450, 504),
                Size = new Size(430, 22),
                ForeColor = Color.FromArgb(21, 128, 61),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleRight
            };

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, lblBuscar, txtBuscar, lblCat, cmbCategoria, lblEst, cmbEstado,
                btnBuscar, dgvInventario, grpDetalle, lblResumen, lblNotificacion
            });
            this.AcceptButton = btnBuscar;
        }

        private void CargarFiltros()
        {
            try
            {
                cmbCategoria.DataSource = _controller.ObtenerCategorias();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar categorías: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDatos()
        {
            try
            {
                List<Refaccion> lista = _controller.Consultar(
                    txtBuscar.Text,
                    cmbCategoria.SelectedItem?.ToString() ?? "Todas",
                    cmbEstado.SelectedItem?.ToString() ?? "Todos");

                dgvInventario.DataSource = null;
                dgvInventario.DataSource = lista;

                if (dgvInventario.Columns["IdRefaccion"] != null)
                    dgvInventario.Columns["IdRefaccion"].Visible = false;

                int agotados = lista.Count(x => x.EstadoStock == "Agotado");
                int bajos = lista.Count(x => x.EstadoStock == "Stock Bajo");
                lblResumen.Text = $"Resultados: {lista.Count} | Stock Bajo: {bajos} | Agotados: {agotados}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al consultar inventario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvInventario_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvInventario.CurrentRow?.DataBoundItem is Refaccion r)
            {
                lblDetalleInfo.Text =
                    $"Código: {r.Codigo}   |   Nombre: {r.Nombre}   |   Ubicación: {r.Ubicacion}{Environment.NewLine}" +
                    $"Precio Venta: {r.PrecioVenta:C2}   |   Existencia: {r.StockActual} (Mínimo: {r.StockMinimo})   |   Estado: {r.EstadoStock}";
            }
        }

        private void DgvInventario_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvInventario.Columns[e.ColumnIndex].Name == "EstadoStock" && e.Value != null)
            {
                string estado = e.Value.ToString()!;
                if (estado == "Agotado")
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                }
                else if (estado == "Stock Bajo")
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                }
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

            CargarDatos();
            lblNotificacion.Text = $"Actualizado automáticamente ({evento.TipoMovimiento} - Folio {evento.FolioReferencia})";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            InventarioSubject.Instancia.Desuscribir(this);
            base.OnFormClosed(e);
        }
    }
}
