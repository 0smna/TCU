using Inventarios.EF;
using System;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using System.IO;

namespace Inventarios
{
    public partial class AdminForm : Form
    {
        int idSeleccionado = 0;
        string usuarioActual;

        public AdminForm(string nombreUsuario)
        {
            InitializeComponent();
            usuarioActual = nombreUsuario;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            CargarDatos();
            CargarCombos();
        }

        // =========================
        // DATOS
        // =========================
        void CargarDatos()
        {
            using (var db = new InventarioDBEntities())
            {
                var lista = db.Bien.Select(b => new
                {
                    b.Id,
                    b.NumeroIdentificacion,
                    b.Descripcion,

                    MarcaId = b.MarcaId,
                    Marca = b.Marca.Nombre,

                    EstadoId = b.EstadoId,
                    Estado = b.Estado.Nombre,

                    ModoAdquisicionId = b.ModoAdquisicionId,
                    ModoAdquisicion = b.ModoAdquisicion.Nombre,

                    b.Modelo,
                    b.Serie,

                    // 🔥 NEW DB (STRING FIELDS)
                    b.Ubicacion,
                    b.Estacion,
                    b.Observacion,

                    b.FechaRegistro
                }).ToList();

                dgvBienes.DataSource = lista;

                dgvBienes.Columns["Id"].Visible = false;
                dgvBienes.Columns["MarcaId"].Visible = false;
                dgvBienes.Columns["EstadoId"].Visible = false;
                dgvBienes.Columns["ModoAdquisicionId"].Visible = false;
            }
        }

        // =========================
        // COMBOS
        // =========================
        void CargarCombos()
        {
            using (var db = new InventarioDBEntities())
            {
                cmbMarca.DataSource = db.Marca.ToList();
                cmbMarca.DisplayMember = "Nombre";
                cmbMarca.ValueMember = "Id";

                cmbEstado.DataSource = db.Estado.ToList();
                cmbEstado.DisplayMember = "Nombre";
                cmbEstado.ValueMember = "Id";

                cmbModoAdquisicion.DataSource = db.ModoAdquisicion.ToList();
                cmbModoAdquisicion.DisplayMember = "Nombre";
                cmbModoAdquisicion.ValueMember = "Id";
            }
        }

        // =========================
        // AGREGAR
        // =========================
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            using (var db = new InventarioDBEntities())
            {
                var nuevo = new Bien
                {
                    NumeroIdentificacion = int.Parse(txtNumero.Text),
                    Descripcion = txtDescripcion.Text,
                    MarcaId = (int)cmbMarca.SelectedValue,
                    EstadoId = (int)cmbEstado.SelectedValue,
                    ModoAdquisicionId = (int)cmbModoAdquisicion.SelectedValue,
                    Modelo = txtModelo.Text,
                    Serie = txtSerie.Text,

                    // 🔥 NEW DB
                    Ubicacion = txtUbicacion.Text,
                    Estacion = txtEstacion.Text,
                    Observacion = txtObservacion.Text,

                    FechaRegistro = DateTime.Now
                };

                db.Bien.Add(nuevo);
                db.SaveChanges();
            }

            MessageBox.Show("Agregado ✅");
            CargarDatos();
            Limpiar();
        }

        // =========================
        // ACTUALIZAR
        // =========================
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            using (var db = new InventarioDBEntities())
            {
                var bien = db.Bien.Find(idSeleccionado);

                if (bien == null)
                {
                    MessageBox.Show("Seleccione un registro");
                    return;
                }

                bien.NumeroIdentificacion = int.Parse(txtNumero.Text);
                bien.Descripcion = txtDescripcion.Text;
                bien.MarcaId = (int)cmbMarca.SelectedValue;
                bien.EstadoId = (int)cmbEstado.SelectedValue;
                bien.ModoAdquisicionId = (int)cmbModoAdquisicion.SelectedValue;
                bien.Modelo = txtModelo.Text;
                bien.Serie = txtSerie.Text;

                bien.Ubicacion = txtUbicacion.Text;
                bien.Estacion = txtEstacion.Text;
                bien.Observacion = txtObservacion.Text;

                db.SaveChanges();
            }

            MessageBox.Show("Actualizado ✅");
            CargarDatos();
            Limpiar();
        }

        // =========================
        // ELIMINAR
        // =========================
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            using (var db = new InventarioDBEntities())
            {
                var bien = db.Bien.Find(idSeleccionado);

                if (bien == null) return;

                db.Bien.Remove(bien);
                db.SaveChanges();
            }

            MessageBox.Show("Eliminado ✅");
            CargarDatos();
            Limpiar();
        }

        // =========================
        // LIMPIAR
        // =========================
        void Limpiar()
        {
            txtNumero.Clear();
            txtDescripcion.Clear();
            txtModelo.Clear();
            txtSerie.Clear();
            txtUbicacion.Clear();
            txtEstacion.Clear();
            txtObservacion.Clear();

            idSeleccionado = 0;
        }

        // =========================
        // DATAGRID CLICK
        // =========================
        private void dgvBienes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvBienes.Rows[e.RowIndex];

            idSeleccionado = Convert.ToInt32(row.Cells["Id"].Value);

            txtNumero.Text = row.Cells["NumeroIdentificacion"].Value?.ToString();
            txtDescripcion.Text = row.Cells["Descripcion"].Value?.ToString();
            txtModelo.Text = row.Cells["Modelo"].Value?.ToString();
            txtSerie.Text = row.Cells["Serie"].Value?.ToString();

            txtUbicacion.Text = row.Cells["Ubicacion"].Value?.ToString();
            txtEstacion.Text = row.Cells["Estacion"].Value?.ToString();
            txtObservacion.Text = row.Cells["Observacion"].Value?.ToString();

            cmbMarca.SelectedValue = row.Cells["MarcaId"].Value;
            cmbEstado.SelectedValue = row.Cells["EstadoId"].Value;
            cmbModoAdquisicion.SelectedValue = row.Cells["ModoAdquisicionId"].Value;
        }

        // =========================
        // EXCEL (FIXED)
        // =========================
        private void btnExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel (*.xlsx)|*.xlsx";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Inventario");

                int r = 1;

                foreach (DataGridViewRow row in dgvBienes.Rows)
                {
                    if (row.IsNewRow) continue;

                    ws.Cell(r, 1).Value = row.Cells["NumeroIdentificacion"].Value?.ToString();
                    ws.Cell(r, 2).Value = row.Cells["Descripcion"].Value?.ToString();
                    ws.Cell(r, 3).Value = row.Cells["Marca"].Value?.ToString();
                    ws.Cell(r, 4).Value = row.Cells["Estado"].Value?.ToString();
                    ws.Cell(r, 5).Value = row.Cells["ModoAdquisicion"].Value?.ToString();
                    ws.Cell(r, 6).Value = row.Cells["Ubicacion"].Value?.ToString();
                    ws.Cell(r, 7).Value = row.Cells["Estacion"].Value?.ToString();
                    ws.Cell(r, 8).Value = row.Cells["Observacion"].Value?.ToString();

                    r++;
                }

                wb.SaveAs(sfd.FileName);
            }

            MessageBox.Show("Excel generado ✅");
        }

        // =========================
        // 🔥 EVENT FIX (EMPTY ONLY)
        // =========================
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void txtModelo_TextChanged(object sender, EventArgs e) { }
        private void txtNumero_TextChanged(object sender, EventArgs e) { }
        private void txtSerie_TextChanged(object sender, EventArgs e) { }
        private void txtEstacion_TextChanged(object sender, EventArgs e) { }
        private void txtUbicacion_TextChanged(object sender, EventArgs e) { }
        private void txtObservacion_TextChanged(object sender, EventArgs e) { }
        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbMarca_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbModoAdquisicion_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dtpFecha_ValueChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }

        private void dgvBienes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}