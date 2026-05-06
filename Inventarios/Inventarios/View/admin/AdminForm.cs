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

        // =========================
        // LOAD
        // =========================
        private void AdminForm_Load(object sender, EventArgs e)
        {
            CargarDatos();
            CargarCombos();
        }

        // =========================
        // DATAGRID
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

                    UbicacionId = b.UbicacionId,
                    Ubicacion = b.Ubicacion.Descripcion,

                    // 🔥 EKLENDİ
                    ModoAdquisicionId = b.ModoAdquisicionId,
                    ModoAdquisicion = b.ModoAdquisicion.Nombre,

                    b.Modelo,
                    b.Serie,
                    b.FechaRegistro,

                    ObservacionId = b.ObservacionId,
                    Observacion = b.Observacion.Descripcion
                }).ToList();

                dgvBienes.DataSource = lista;

                // 🔥 ID'LERİ GİZLE
                dgvBienes.Columns["Id"].Visible = false;
                dgvBienes.Columns["MarcaId"].Visible = false;
                dgvBienes.Columns["EstadoId"].Visible = false;
                dgvBienes.Columns["UbicacionId"].Visible = false;
                dgvBienes.Columns["ObservacionId"].Visible = false;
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

                cmbUbicacion.DataSource = db.Ubicacion.ToList();
                cmbUbicacion.DisplayMember = "Descripcion";
                cmbUbicacion.ValueMember = "Id";

                cmbModoAdquisicion.DataSource = db.ModoAdquisicion.ToList();
                cmbModoAdquisicion.DisplayMember = "Nombre";
                cmbModoAdquisicion.ValueMember = "Id";

                // 🔥 EKLEMEN GEREKEN KISIM
                combObservaciones.DataSource = db.Observacion.ToList();
                combObservaciones.DisplayMember = "Descripcion";
                combObservaciones.ValueMember = "Id";

                comboBox1.DataSource = db.Ubicacion.ToList();
                comboBox1.DisplayMember = "Descripcion";
                comboBox1.ValueMember = "Id";
                comboBox1.SelectedIndex = -1;
            }
        }

        // =========================
        // AGREGAR
        // =========================
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new InventarioDBEntities())
                {
                    var nuevo = new Bien
                    {
                        NumeroIdentificacion = txtNumero.Text,
                        Descripcion = txtDescripcion.Text,
                        MarcaId = (int)cmbMarca.SelectedValue,
                        EstadoId = (int)cmbEstado.SelectedValue,
                        UbicacionId = (int)cmbUbicacion.SelectedValue,
                        ModoAdquisicionId = (int)cmbModoAdquisicion.SelectedValue,
                        Modelo = txtModelo.Text,
                        Serie = txtSerie.Text,
                        FechaRegistro = dtpFecha.Value,

                        // 🔥 YENİ
                        ObservacionId = (int)combObservaciones.SelectedValue
                    };

                    db.Bien.Add(nuevo);
                    db.SaveChanges();

                    MessageBox.Show("Agregado correctamente ✅");

                    CargarDatos();
                    Limpiar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =========================
        // ACTUALIZAR
        // =========================
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                int numero;

                // 🔥 HATA BURADA ÇÖZÜLDÜ
                if (!int.TryParse(txtNumero.Text, out numero))
                {
                    MessageBox.Show("Número inválido ❌");
                    return;
                }

                using (var db = new InventarioDBEntities())
                {
                    var bien = db.Bien.Find(idSeleccionado);

                    if (bien != null)
                    {
                        bien.NumeroIdentificacion = txtNumero.Text;
                        bien.Descripcion = txtDescripcion.Text;
                        bien.MarcaId = (int)cmbMarca.SelectedValue;
                        bien.EstadoId = (int)cmbEstado.SelectedValue;
                        bien.UbicacionId = (int)cmbUbicacion.SelectedValue;
                        bien.ModoAdquisicionId = (int)cmbModoAdquisicion.SelectedValue;
                        bien.Modelo = txtModelo.Text;
                        bien.Serie = txtSerie.Text;
                        bien.FechaRegistro = dtpFecha.Value;
                        bien.ObservacionId = (int)combObservaciones.SelectedValue;

                        db.SaveChanges();

                        MessageBox.Show("Actualizado correctamente ✅");

                        CargarDatos();
                        Limpiar();
                    }
                    else
                    {
                        MessageBox.Show("Seleccione un registro ❌");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // =========================
        // ELIMINAR
        // =========================
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (idSeleccionado == 0)
                {
                    MessageBox.Show("Seleccione una fila primero ❌");
                    return;
                }

                var confirm = MessageBox.Show(
                    "¿Seguro que deseas eliminar este registro?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm != DialogResult.Yes) return;

                using (var db = new InventarioDBEntities())
                {
                    var bien = db.Bien.Find(idSeleccionado);

                    if (bien != null)
                    {
                        db.Bien.Remove(bien);
                        db.SaveChanges();

                        MessageBox.Show("Registro eliminado ✅");

                        CargarDatos();
                        Limpiar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // =========================
        // LIMPIAR
        // =========================
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        void Limpiar()
        {
            txtNumero.Clear();
            txtDescripcion.Clear();
            txtModelo.Clear();
            txtSerie.Clear();
            combObservaciones.SelectedIndex = -1;

            idSeleccionado = 0;
        }

 
       

        // =========================
        // BOŞ EVENTLER (dokunmadık)
        // =========================
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void txtObservaciones_TextChanged(object sender, EventArgs e) { }
        private void txtModelo_TextChanged(object sender, EventArgs e) { }
        private void cmbModoAdquisicion_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtNumero_TextChanged(object sender, EventArgs e) { }
        private void cmbMarca_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbUbicacion_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dtpFecha_ValueChanged(object sender, EventArgs e) { }
        private void txtSerie_TextChanged(object sender, EventArgs e) { }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                sfd.FileName = "Inventario_Formato.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Inventario");

                    // =========================
                    // 🖼️ LOGOLAR
                    // =========================
                    var img1 = ws.AddPicture(Application.StartupPath + "\\mep.png")
                                 .MoveTo(ws.Cell("A1"));
                    img1.Width = 90;
                    img1.Height = 60;

                    var img2 = ws.AddPicture(Application.StartupPath + "\\logo.png")
                                 .MoveTo(ws.Cell("J1"));
                    img2.Width = 90;
                    img2.Height = 60;

                    // =========================
                    // 🏫 HEADER
                    // =========================
                    ws.Range("B1:I1").Merge().Value = "Ministerio de Educación Pública";
                    ws.Range("B2:I2").Merge().Value = "Dirección Regional Educación de Heredia";
                    ws.Range("B3:I3").Merge().Value = "IPEC SANTO DOMINGO";
                    ws.Range("B4:I4").Merge().Value = "Correo: ipec.santodomingocentro@mep.go.cr";
                    ws.Range("B5:I5").Merge().Value = "Tel: 2244-2343";

                    ws.Range("B1:I5").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range("B1:I3").Style.Font.Bold = true;
                    ws.Range("B1:I3").Style.Font.FontSize = 14;

                    // =========================
                    // 📅 TARİH + KULLANICI
                    // =========================
                    ws.Cell("A6").Value = "Fecha:";
                    ws.Cell("B6").Value = DateTime.Now.ToString("dd/MM/yyyy");

                    ws.Cell("F6").Value = "Funcionario:";
                    ws.Cell("G6").Value = usuarioActual; // 🔥 giriş yapan kullanıcı

                    // =========================
                    // 📋 TABLO HEADER
                    // =========================
                    int fila = 7;

                    string[] headers = {
                "N°",
                "Número Identificación",
                "Descripción",
                "Marca",
                "Modelo",
                "Serie",
                "Estado",
                "Ubicación",
                "Modo",
                "Observaciones"
            };

                    for (int i = 0; i < headers.Length; i++)
                    {
                        ws.Cell(fila, i + 1).Value = headers[i];
                    }

                    var header = ws.Range(fila, 1, fila, headers.Length);
                    header.Style.Fill.BackgroundColor = XLColor.FromHtml("#1565C0");
                    header.Style.Font.FontColor = XLColor.White;
                    header.Style.Font.Bold = true;
                    header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    // =========================
                    // 📊 DATAGRID → EXCEL
                    // =========================
                    int excelRow = fila + 1;

                    for (int i = 0; i < dgvBienes.Rows.Count; i++)
                    {
                        if (dgvBienes.Rows[i].IsNewRow) continue;

                        var row = dgvBienes.Rows[i];

                        ws.Cell(excelRow, 1).Value = (i + 1).ToString();

                        ws.Cell(excelRow, 2).Value = row.Cells["NumeroIdentificacion"].Value?.ToString();
                        ws.Cell(excelRow, 3).Value = row.Cells["Descripcion"].Value?.ToString();
                        ws.Cell(excelRow, 4).Value = row.Cells["Marca"].Value?.ToString();
                        ws.Cell(excelRow, 5).Value = row.Cells["Modelo"].Value?.ToString();
                        ws.Cell(excelRow, 6).Value = row.Cells["Serie"].Value?.ToString();
                        ws.Cell(excelRow, 7).Value = row.Cells["Estado"].Value?.ToString();
                        ws.Cell(excelRow, 8).Value = row.Cells["Ubicacion"].Value?.ToString();

                        // 🔥 SENİN DEDİĞİN DOĞRU KULLANIM
                        ws.Cell(excelRow, 9).Value = row.Cells["ModoAdquisicion"].Value?.ToString();

                        ws.Cell(excelRow, 10).Value = row.Cells["Observacion"].Value?.ToString();

                        excelRow++;
                    }

                    // =========================
                    // 🎨 BORDER
                    // =========================
                    var tabla = ws.Range(fila, 1, excelRow - 1, headers.Length);

                    tabla.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    tabla.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    // =========================
                    // 📏 AUTO SIZE
                    // =========================
                    ws.Columns().AdjustToContents();

                    // =========================
                    // 💾 SAVE
                    // =========================
                    wb.SaveAs(sfd.FileName);
                }

                MessageBox.Show("Excel profesional generado ✅");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvBienes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dgvBienes.Rows[e.RowIndex];

            // ID
            if (fila.Cells["Id"].Value != null)
                idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);

            // TEXTBOX
            txtNumero.Text = fila.Cells["NumeroIdentificacion"].Value?.ToString();
            txtDescripcion.Text = fila.Cells["Descripcion"].Value?.ToString();
            txtModelo.Text = fila.Cells["Modelo"].Value?.ToString();
            txtSerie.Text = fila.Cells["Serie"].Value?.ToString();

            // 🔥 COMBO (DOĞRU YÖNTEM)
            cmbMarca.SelectedValue = fila.Cells["MarcaId"].Value;
            cmbEstado.SelectedValue = fila.Cells["EstadoId"].Value;
            cmbUbicacion.SelectedValue = fila.Cells["UbicacionId"].Value;
            combObservaciones.SelectedValue = fila.Cells["ObservacionId"].Value;
            cmbModoAdquisicion.SelectedValue = fila.Cells["ModoAdquisicionId"].Value;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void combObservaciones_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Filtrobtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedValue == null)
                {
                    MessageBox.Show("Ubicación seçiniz ❌");
                    return;
                }

                int ubicacionId = (int)comboBox1.SelectedValue;

                using (var db = new InventarioDBEntities())
                {
                    var lista = db.Bien
                        .Where(b => b.UbicacionId == ubicacionId)
                        .Select(b => new
                        {
                            b.Id,
                            b.NumeroIdentificacion,
                            b.Descripcion,

                            MarcaId = b.MarcaId,
                            Marca = b.Marca.Nombre,

                            EstadoId = b.EstadoId,
                            Estado = b.Estado.Nombre,

                            UbicacionId = b.UbicacionId,
                            Ubicacion = b.Ubicacion.Descripcion,

                            ModoAdquisicionId = b.ModoAdquisicionId,
                            ModoAdquisicion = b.ModoAdquisicion.Nombre,

                            b.Modelo,
                            b.Serie,
                            b.FechaRegistro,

                            ObservacionId = b.ObservacionId,
                            Observacion = b.Observacion.Descripcion
                        }).ToList();

                    dgvBienes.DataSource = lista;

                    // ID gizleme tekrar
                    dgvBienes.Columns["Id"].Visible = false;
                    dgvBienes.Columns["MarcaId"].Visible = false;
                    dgvBienes.Columns["EstadoId"].Visible = false;
                    dgvBienes.Columns["UbicacionId"].Visible = false;
                    dgvBienes.Columns["ObservacionId"].Visible = false;
                    dgvBienes.Columns["ModoAdquisicionId"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

