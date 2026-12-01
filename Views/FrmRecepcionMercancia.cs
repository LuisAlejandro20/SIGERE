using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SIGERE.Controllers;
using SIGERE.Models;
using SIGERE.Patterns.Observer;

namespace SIGERE.Views
{
    public class FrmRecepcionMercancia : Form, IObservadorInventario
    {
        private readonly RecepcionInventarioController _controller;
        private readonly BindingList<ItemRecepcion> _loteActual = new BindingList<ItemRecepcion>();

        private Panel pnlHeader = null!;
        private ComboBox cmbTipoMovimiento = null!;
        private TextBox txtFolio = null!;
        private ComboBox cmbRefaccion = null!;
        private NumericUpDown numCantidad = null!;
        private Button btnAgregarAlLote = null!;
        private Button btnQuitarSeleccionado = null!;
        private DataGridView dgvLote = null!;
        private Button btnConfirmarRecepcion = null!;
        private Label lblEstado = null!;
        private Button btnRegresar = null!;

        public FrmRecepcionMercancia()
        {
            _controller = new RecepcionInventarioController();
            InicializarComponentes();
            CargarCatalogoRefacciones();
            InventarioSubject.Instancia.Suscribir(this);
        }

        private void InicializarComponentes()
        {
            this.Text = "SIGERE - Recepción de Mercancía y Ajustes";
            this.Size = new Size(860, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 246, 248);

            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(13, 27, 64) };
            pnlHeader.Controls.Add(new Label
            {
                Text = "Recepción de Mercancía y Actualización de Existencias",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Location = new Point(18, 15),
                AutoSize = true
            });

            btnRegresar = new Button
            {
                Text = "← &Regresar al Menú",
                Location = new Point(665, 12),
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

            var grpMovimiento = new GroupBox
            {
                Text = "Datos del Documento de Entrada",
                Location = new Point(20, 68),
                Size = new Size(800, 78),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            var lblTipo = new Label { Text = "&Tipo de Movimiento:", Location = new Point(15, 32), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            cmbTipoMovimiento = new ComboBox { Location = new Point(140, 29), Size = new Size(220, 25), DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Tipo de movimiento" };
            cmbTipoMovimiento.Items.AddRange(new object[] { "Entrada por Compra", "Devolución de Cliente", "Ajuste Positivo de Inventario" });
            cmbTipoMovimiento.SelectedIndex = 0;

            var lblFolio = new Label { Text = "&Folio / Factura:", Location = new Point(390, 32), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            txtFolio = new TextBox { Location = new Point(495, 29), Size = new Size(280, 25), AccessibleName = "Folio o número de factura" };

            grpMovimiento.Controls.AddRange(new Control[] { lblTipo, cmbTipoMovimiento, lblFolio, txtFolio });

            var grpAgregar = new GroupBox
            {
                Text = "Agregar Refacción al Lote",
                Location = new Point(20, 156),
                Size = new Size(800, 78),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            var lblRef = new Label { Text = "&Refacción:", Location = new Point(15, 32), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            cmbRefaccion = new ComboBox { Location = new Point(90, 29), Size = new Size(370, 25), DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Seleccionar refacción" };

            var lblCant = new Label { Text = "&Cantidad:", Location = new Point(475, 32), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            numCantidad = new NumericUpDown { Location = new Point(545, 29), Size = new Size(80, 25), Minimum = 1, Maximum = 10000, Value = 1, AccessibleName = "Cantidad recibida" };

            btnAgregarAlLote = new Button
            {
                Text = "&Agregar al Lote",
                Location = new Point(640, 27),
                Size = new Size(140, 30),
                BackColor = Color.FromArgb(31, 111, 178),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnAgregarAlLote.Click += BtnAgregarAlLote_Click;

            grpAgregar.Controls.AddRange(new Control[] { lblRef, cmbRefaccion, lblCant, numCantidad, btnAgregarAlLote });

            dgvLote = new DataGridView
            {
                Location = new Point(20, 248),
                Size = new Size(800, 200),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                DataSource = _loteActual
            };

            btnQuitarSeleccionado = new Button
            {
                Text = "&Quitar Seleccionado",
                Location = new Point(20, 462),
                Size = new Size(160, 34),
                BackColor = Color.FromArgb(185, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnQuitarSeleccionado.Click += BtnQuitarSeleccionado_Click;

            lblEstado = new Label
            {
                Location = new Point(195, 468),
                Size = new Size(390, 24),
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic)
            };

            btnConfirmarRecepcion = new Button
            {
                Text = "&Confirmar Recepción",
                Location = new Point(600, 462),
                Size = new Size(220, 34),
                BackColor = Color.FromArgb(21, 128, 61),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnConfirmarRecepcion.Click += BtnConfirmarRecepcion_Click;

            this.Controls.AddRange(new Control[]
            {
                pnlHeader, grpMovimiento, grpAgregar, dgvLote,
                btnQuitarSeleccionado, lblEstado, btnConfirmarRecepcion
            });
        }

        private void CargarCatalogoRefacciones()
        {
            try
            {
                var catalogo = _controller.ObtenerCatalogo();
                cmbRefaccion.DataSource = null;
                cmbRefaccion.DataSource = catalogo;
                cmbRefaccion.DisplayMember = "Nombre";
                cmbRefaccion.ValueMember = "IdRefaccion";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo cargar el catálogo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAgregarAlLote_Click(object? sender, EventArgs e)
        {
            if (cmbRefaccion.SelectedItem is not Refaccion refSeleccionada) return;

            int cantidad = (int)numCantidad.Value;
            var existente = _loteActual.FirstOrDefault(x => x.IdRefaccion == refSeleccionada.IdRefaccion);

            if (existente != null)
            {
                existente.CantidadRecibida += cantidad;
                dgvLote.Refresh();
            }
            else
            {
                _loteActual.Add(new ItemRecepcion
                {
                    IdRefaccion = refSeleccionada.IdRefaccion,
                    Codigo = refSeleccionada.Codigo,
                    Nombre = refSeleccionada.Nombre,
                    StockAnterior = refSeleccionada.StockActual,
                    CantidadRecibida = cantidad
                });
            }

            if (dgvLote.Columns["IdRefaccion"] != null)
                dgvLote.Columns["IdRefaccion"].Visible = false;

            numCantidad.Value = 1;
            lblEstado.Text = $"Artículos en el lote: {_loteActual.Count}";
        }

        private void BtnQuitarSeleccionado_Click(object? sender, EventArgs e)
        {
            if (dgvLote.CurrentRow?.DataBoundItem is ItemRecepcion item)
            {
                _loteActual.Remove(item);
                lblEstado.Text = $"Artículos en el lote: {_loteActual.Count}";
            }
        }

        private void BtnConfirmarRecepcion_Click(object? sender, EventArgs e)
        {
            if (_loteActual.Count == 0)
            {
                MessageBox.Show("Agrega al menos una refacción al lote antes de confirmar.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipo = cmbTipoMovimiento.SelectedItem?.ToString() ?? "Entrada por Compra";
            if (_controller.ConfirmarRecepcion(_loteActual.ToList(), tipo, txtFolio.Text, out string error))
            {
                MessageBox.Show("Recepción registrada y existencias actualizadas correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _loteActual.Clear();
                txtFolio.Clear();
                lblEstado.Text = "Último lote confirmado correctamente.";
            }
            else
            {
                MessageBox.Show(error, "Error al confirmar", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            CargarCatalogoRefacciones();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            InventarioSubject.Instancia.Desuscribir(this);
            base.OnFormClosed(e);
        }
    }
}
