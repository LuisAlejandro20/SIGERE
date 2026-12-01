using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SIGERE.Controllers;
using SIGERE.Models;

namespace SIGERE.Views
{
    public class FrmOrdenesCompra : Form
    {
        private readonly OrdenCompraController _controller;
        private List<RefaccionStockCritico> _criticos = new List<RefaccionStockCritico>();

        private DataGridView dgvCriticos = null!;
        private RadioButton rdoAutomatico = null!;
        private RadioButton rdoManual = null!;
        private Button btnGenerarOrdenes = null!;
        private DataGridView dgvOrdenes = null!;
        private ComboBox cmbNuevoEstado = null!;
        private Button btnActualizarEstado = null!;
        private Button btnRegresar = null!;

        public FrmOrdenesCompra()
        {
            _controller = new OrdenCompraController();
            InicializarComponentes();
            CargarDatos();
        }

        private void InicializarComponentes()
        {
            this.Text = "SIGERE - Órdenes de Compra y Reabastecimiento";
            this.Size = new Size(960, 645);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 246, 248);

            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(13, 27, 64) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "Reabastecimiento de Inventario y Órdenes a Proveedores",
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

            var lblCrit = new Label
            {
                Text = "1. Refacciones en Nivel de Stock Crítico (Marca las que deseas solicitar):",
                Location = new Point(20, 68),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };

            dgvCriticos = new DataGridView
            {
                Location = new Point(20, 92),
                Size = new Size(900, 195),
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
            dgvCriticos.DataError += (s, e) =>
            {
                MessageBox.Show("Ingresa un número entero válido en 'CantidadManual'.", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.ThrowException = false;
            };

            rdoAutomatico = new RadioButton
            {
                Text = "Cálculo Automático (Completar hasta Stock Máximo)",
                Location = new Point(20, 295),
                AutoSize = true,
                Checked = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            rdoManual = new RadioButton
            {
                Text = "Cantidad Manual (Editar columna 'CantidadManual' en tabla)",
                Location = new Point(20, 320),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F)
            };

            btnGenerarOrdenes = new Button
            {
                Text = "&Generar Órdenes por Proveedor",
                Location = new Point(680, 300),
                Size = new Size(240, 36),
                BackColor = Color.FromArgb(31, 111, 178),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnGenerarOrdenes.Click += BtnGenerarOrdenes_Click;

            var lblHist = new Label
            {
                Text = "2. Historial de Órdenes de Compra Generadas:",
                Location = new Point(20, 358),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };

            dgvOrdenes = new DataGridView
            {
                Location = new Point(20, 382),
                Size = new Size(900, 155),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            var lblEst = new Label { Text = "&Cambiar Estado de Orden:", Location = new Point(20, 551), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            cmbNuevoEstado = new ComboBox { Location = new Point(195, 548), Size = new Size(170, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbNuevoEstado.Items.AddRange(new object[] { "Enviada", "Recibida", "Cancelada" });
            cmbNuevoEstado.SelectedIndex = 0;

            btnActualizarEstado = new Button
            {
                Text = "&Actualizar Estado",
                Location = new Point(380, 546),
                Size = new Size(150, 30),
                BackColor = Color.FromArgb(21, 128, 61),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnActualizarEstado.Click += BtnActualizarEstado_Click;

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, lblCrit, dgvCriticos, rdoAutomatico, rdoManual, btnGenerarOrdenes,
                lblHist, dgvOrdenes, lblEst, cmbNuevoEstado, btnActualizarEstado
            });
        }

        private void CargarDatos()
        {
            try
            {
                _criticos = _controller.ConsultarAlertasStockMinimo();
                dgvCriticos.Columns.Clear();
                dgvCriticos.DataSource = null;

                var chkCol = new DataGridViewCheckBoxColumn { Name = "Seleccionar", HeaderText = "Pedir", Width = 45 };
                dgvCriticos.Columns.Add(chkCol);
                dgvCriticos.DataSource = _criticos;

                foreach (DataGridViewColumn col in dgvCriticos.Columns)
                {
                    col.ReadOnly = col.Name != "Seleccionar" && col.Name != "CantidadManual";
                }

                if (dgvCriticos.Columns["IdProducto"] != null) dgvCriticos.Columns["IdProducto"].Visible = false;
                if (dgvCriticos.Columns["IdProveedor"] != null) dgvCriticos.Columns["IdProveedor"].Visible = false;

                foreach (DataGridViewRow row in dgvCriticos.Rows)
                    row.Cells["Seleccionar"].Value = true;

                dgvOrdenes.DataSource = _controller.ConsultarOrdenes();
                foreach (string c in new[] { "IdProveedor", "IdUsuario", "TipoOrden", "Detalles" })
                    if (dgvOrdenes.Columns[c] != null) dgvOrdenes.Columns[c].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar reabastecimiento: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGenerarOrdenes_Click(object? sender, EventArgs e)
        {
            try
            {
                dgvCriticos.EndEdit();

                var seleccionadas = new List<RefaccionStockCritico>();
                foreach (DataGridViewRow row in dgvCriticos.Rows)
                {
                    bool marcado = Convert.ToBoolean(row.Cells["Seleccionar"].Value ?? false);
                    if (marcado && row.DataBoundItem is RefaccionStockCritico item)
                        seleccionadas.Add(item);
                }

                var ordenes = _controller.GenerarOrdenes(seleccionadas, rdoAutomatico.Checked);
                MessageBox.Show($"Se generaron {ordenes.Count} orden(es) de compra agrupadas por proveedor.", "Órdenes Generadas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnActualizarEstado_Click(object? sender, EventArgs e)
        {
            if (dgvOrdenes.CurrentRow?.DataBoundItem is not OrdenCompra orden)
            {
                MessageBox.Show("Selecciona una orden del historial.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string estado = cmbNuevoEstado.SelectedItem?.ToString() ?? "Enviada";
                if (_controller.CambiarEstadoOrden(orden.IdOrdenCompra, estado))
                {
                    MessageBox.Show($"Orden #{orden.IdOrdenCompra} actualizada a '{estado}'.", "Estado Actualizado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo actualizar el estado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}