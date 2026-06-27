using Inventarios.EF;
using System;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using System.IO;
using System.Drawing;
namespace Inventarios
{
    public partial class AdminForm : Form
    {
        int idSeleccionado = 0;
        string usuarioActual;

        public AdminForm()
        {
            InitializeComponent();
        }

        public AdminForm(string nombreUsuario)
        {
            InitializeComponent();
            usuarioActual = nombreUsuario;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            CargarDatos();
            CargarCombos();
            CargarUbicaciones();
        }
        private void CargarUbicaciones()
        {
            using (var db = new InventarioDBEntities())
            {
                var ubicaciones = db.Bien
                    .Where(b => b.Ubicacion != null && b.Ubicacion != "")
                    .Select(b => b.Ubicacion.Trim())
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList();

                ubicaciones.Insert(0, "Todas");

                cmbFiltro.DataSource = ubicaciones;
            }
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
                    NumeroIdentificacion = txtNumero.Text, // ✔ STRING
                    Descripcion = txtDescripcion.Text,
                    MarcaId = (int)cmbMarca.SelectedValue,
                    EstadoId = (int)cmbEstado.SelectedValue,
                    ModoAdquisicionId = (int)cmbModoAdquisicion.SelectedValue,
                    Modelo = txtModelo.Text,
                    Serie = txtSerie.Text,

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

                bien.NumeroIdentificacion = txtNumero.Text; // ✔ STRING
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

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Inventario");

                // =====================================================
                // LOGOLAR
                // =====================================================
                string mepLogo = Path.Combine(Application.StartupPath, "foto", "mep.png");
                string ipecLogo = Path.Combine(Application.StartupPath, "foto", "logo.png");

                if (File.Exists(mepLogo))
                {
                    ws.AddPicture(mepLogo)
                      .MoveTo(ws.Cell("A1"))
                      .WithSize(100, 100);
                }

                if (File.Exists(ipecLogo))
                {
                    ws.AddPicture(ipecLogo)
                      .MoveTo(ws.Cell("K1"))
                      .WithSize(100, 100);
                }

                // =====================================================
                // SATIR YÜKSEKLİKLERİ
                // =====================================================
                for (int i = 1; i <= 8; i++)
                    ws.Row(i).Height = 25;

                // =====================================================
                // BAŞLIK
                // =====================================================
                ws.Range("C1:J1").Merge();
                ws.Cell("C1").Value = "Ministerio de Educación Pública";

                ws.Range("C2:J2").Merge();
                ws.Cell("C2").Value = "Dirección Regional Educación de Heredia";

                ws.Range("C3:J3").Merge();
                ws.Cell("C3").Value = "IPEC SANTO DOMINGO";

                ws.Range("C5:J5").Merge();
                ws.Cell("C5").Value = "Correo electrónico: ipec.santodomingocentro@mep.go.cr";

                ws.Range("C6:J6").Merge();
                ws.Cell("C6").Value = "Teléfonos: 2244-2343";

                var titleRange = ws.Range("C1:J6");

                titleRange.Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

                titleRange.Style.Alignment.Vertical =
                    XLAlignmentVerticalValues.Center;

                titleRange.Style.Font.Bold = true;
                titleRange.Style.Font.FontSize = 12;

                // =====================================================
                // BİLGİLER
                // =====================================================
                string laboratorio = "";

                if (dgvBienes.Rows.Count > 0)
                {
                    laboratorio = dgvBienes.Rows[0]
                        .Cells["Ubicacion"]
                        .Value?.ToString() ?? "";
                }

                string funcionario = "Usuario Actual";

                ws.Range("A8:B8").Merge();
                ws.Cell("A8").Value = "Laboratorio No:";

                ws.Range("C8:F8").Merge();
                ws.Cell("C8").Value = laboratorio;

                ws.Range("G8:H8").Merge();
                ws.Cell("G8").Value = "Fecha:";

                ws.Range("I8:J8").Merge();
                ws.Cell("I8").Value =
                    DateTime.Now.ToString("dd.MM.yyyy");

                ws.Range("A9:B9").Merge();
                ws.Cell("A9").Value = "Funcionario:";

                ws.Range("C9:F9").Merge();
                ws.Cell("C9").Value = funcionario;

                ws.Range("A8:J9").Style.Font.Bold = true;

                // =====================================================
                // TABLO BAŞLIKLARI
                // =====================================================
                var visibles = dgvBienes.Columns
                    .Cast<DataGridViewColumn>()
                    .Where(c => c.Visible)
                    .ToList();

                int headerRow = 11;

                for (int i = 0; i < visibles.Count; i++)
                {
                    ws.Cell(headerRow, i + 1).Value =
                        visibles[i].HeaderText;
                }

                var headerRange = ws.Range(
                    headerRow,
                    1,
                    headerRow,
                    visibles.Count);

                headerRange.Style.Fill.BackgroundColor =
                    XLColor.FromHtml("#0070C0");

                headerRange.Style.Font.FontColor =
                    XLColor.White;

                headerRange.Style.Font.Bold = true;

                headerRange.Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

                headerRange.Style.Alignment.Vertical =
                    XLAlignmentVerticalValues.Center;

                headerRange.Style.Border.OutsideBorder =
                    XLBorderStyleValues.Thin;

                headerRange.Style.Border.InsideBorder =
                    XLBorderStyleValues.Thin;

                ws.Row(headerRow).Height = 35;

                // =====================================================
                // VERİLER
                // =====================================================
                int fila = headerRow + 1;

                foreach (DataGridViewRow row in dgvBienes.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    for (int i = 0; i < visibles.Count; i++)
                    {
                        ws.Cell(fila, i + 1).Value =
                            row.Cells[visibles[i].Name]
                            .Value?.ToString();
                    }

                    fila++;
                }

                // =====================================================
                // TABLO STİLİ
                // =====================================================
                var dataRange = ws.Range(
                    headerRow,
                    1,
                    fila - 1,
                    visibles.Count);

                dataRange.Style.Border.OutsideBorder =
                    XLBorderStyleValues.Thin;

                dataRange.Style.Border.InsideBorder =
                    XLBorderStyleValues.Thin;

                dataRange.Style.Alignment.Horizontal =
                    XLAlignmentHorizontalValues.Center;

                dataRange.Style.Alignment.Vertical =
                    XLAlignmentVerticalValues.Center;

                // Uzun metinleri hücre içinde satır kır
                dataRange.Style.Alignment.WrapText = true;

                // Satır yüksekliklerini otomatik ayarla
                ws.Rows(headerRow + 1, fila - 1).AdjustToContents();

                // =====================================================
                // SÜTUN GENİŞLİKLERİ
                // =====================================================

                // NumeroIdentificacion
                ws.Column(1).Width = 15;

                // Descripcion
                ws.Column(2).Width = 25;

                // Marca
                ws.Column(3).Width = 15;

                // Estado
                ws.Column(4).Width = 15;

                // ModoAdquisicion
                ws.Column(5).Width = 18;

                // Modelo
                ws.Column(6).Width = 15;

                // Serie
                ws.Column(7).Width = 15;

                // Ubicacion
                ws.Column(8).Width = 25;

                // Estacion
                ws.Column(9).Width = 15;

                // Observacion
                ws.Column(10).Width = 50;
                ws.Column(10).Style.Alignment.WrapText = true;

                // FechaRegistro
                ws.Column(11).Width = 18;

                // Satır yüksekliklerini otomatik ayarla
                ws.Rows(headerRow + 1, fila - 1).AdjustToContents();


                // =====================================================
                // BAŞLIK SATIRINI SABİTLE
                // =====================================================
                ws.SheetView.FreezeRows(headerRow);

                // =====================================================
                // BAŞLIK SATIRINI SABİTLE
                // =====================================================
                ws.SheetView.FreezeRows(headerRow);

                // =====================================================
                // SAYFA AYARLARI
                // =====================================================
                ws.PageSetup.PageOrientation =
                    XLPageOrientation.Landscape;

                ws.PageSetup.FitToPages(1, 0);

                wb.SaveAs(sfd.FileName);
            }

            MessageBox.Show("Excel generado correctamente ✅");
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

        private void Filtrobtn_Click(object sender, EventArgs e)
        {
            using (var db = new InventarioDBEntities())
            {
                string selected = cmbFiltro.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(selected) || selected == "Todas")
                {
                    CargarDatos();
                    return;
                }

                var lista = db.Bien
                    .Where(b => b.Ubicacion == selected)
                    .Select(b => new
                    {
                        b.Id,
                        b.NumeroIdentificacion,
                        b.Descripcion,

                        Marca = b.Marca.Nombre,
                        Estado = b.Estado.Nombre,
                        ModoAdquisicion = b.ModoAdquisicion.Nombre,

                        b.Modelo,
                        b.Serie,
                        b.Ubicacion,
                        b.Estacion,
                        b.Observacion,
                        b.FechaRegistro
                    })
                    .ToList();

                dgvBienes.DataSource = lista;

                dgvBienes.Columns["Id"].Visible = false;
            }
        }
    }
}