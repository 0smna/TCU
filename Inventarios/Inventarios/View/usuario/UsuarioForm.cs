using Inventarios.EF;
using System;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace Inventarios
{
    public partial class UsuarioForm : Form
    {
        string nombreUsuario; // 🔥 kullanıcı adı

        public UsuarioForm(string usuario)
        {
            InitializeComponent();
            nombreUsuario = usuario;
        }

        // =========================
        // LOAD
        // =========================
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CargarDatos();
        }

        // =========================
        // DATA LOAD
        // =========================
        void CargarDatos()
        {
            using (var db = new InventarioDBEntities())
            {
                var lista = db.Bien.Select(b => new
                {
                    b.NumeroIdentificacion,
                    b.Descripcion,
                    Marca = b.Marca.Nombre,
                    Estado = b.Estado.Nombre,
                    Ubicacion = b.Ubicacion.Descripcion,
                    b.Modelo,
                    b.Serie,
                    b.FechaRegistro,

                    // 🔥 FK üzerinden geliyor
                    Observacion = b.Observacion.Descripcion
                }).ToList();

                dataGridView1.DataSource = lista;
            }
        }

        // =========================
        // BUSCAR
        // =========================
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.ToLower();

            using (var db = new InventarioDBEntities())
            {
                var lista = db.Bien
                    .Where(b =>
                        b.Descripcion.ToLower().Contains(texto) ||
                        b.NumeroIdentificacion.ToString().Contains(texto))
                    .Select(b => new
                    {
                        b.NumeroIdentificacion,
                        b.Descripcion,
                        Marca = b.Marca.Nombre,
                        Estado = b.Estado.Nombre,
                        Ubicacion = b.Ubicacion.Descripcion,
                        b.Modelo,
                        b.Serie,
                        b.FechaRegistro,

                        // 🔥 FK kullan
                        Observacion = b.Observacion.Descripcion
                    })
                    .ToList();

                dataGridView1.DataSource = lista;
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            btnBuscar.PerformClick();
        }

        // =========================
        // EXCEL
        // =========================
        private void Excelbtn_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel (*.xlsx)|*.xlsx";
                sfd.FileName = "Inventario_Oficial.xlsx";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Inventario");

                    // =========================
                    // LOGOLAR (KÜÇÜLTÜLDÜ)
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
                    // HEADER
                    // =========================
                    ws.Range("B1:I1").Merge().Value = "Ministerio de Educación Pública";
                    ws.Range("B2:I2").Merge().Value = "Dirección Regional Educación de Heredia";
                    ws.Range("B3:I3").Merge().Value = "IPEC SANTO DOMINGO";

                    ws.Range("B5:I5").Merge().Value = "Correo: ipec.santodomingocentro@mep.go.cr";
                    ws.Range("B6:I6").Merge().Value = "Tel: 2244-2343";

                    ws.Range("B1:I6").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range("B1:I3").Style.Font.Bold = true;
                    ws.Range("B1:I3").Style.Font.FontSize = 14;

                    // =========================
                    // INFO
                    // =========================
                    ws.Cell("A8").Value = "Aula No.:";
                    ws.Cell("E8").Value = "Fecha:";
                    ws.Cell("H8").Value = DateTime.Now.ToShortDateString();

                    ws.Cell("A9").Value = "Laboratorio No.:";
                    ws.Cell("B9").Value = "2";
                    ws.Cell("E9").Value = "Funcionario:";

                    // 🔥 BURASI DİNAMİK OLDU
                    ws.Cell("H9").Value = nombreUsuario;

                    ws.Cell("H9").Style.Font.Bold = true;

                    ws.Cell("A10").Value = "Oficina:";

                    // =========================
                    // TABLO HEADER
                    // =========================
                    int fila = 12;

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
                    // DATA
                    // =========================
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        if (dataGridView1.Rows[i].IsNewRow) continue;

                        var row = dataGridView1.Rows[i];

                        ws.Cell(i + fila + 1, 1).Value = (i + 1).ToString();
                        ws.Cell(i + fila + 1, 2).Value = row.Cells[0].Value?.ToString();
                        ws.Cell(i + fila + 1, 3).Value = row.Cells[1].Value?.ToString();
                        ws.Cell(i + fila + 1, 4).Value = row.Cells[2].Value?.ToString();
                        ws.Cell(i + fila + 1, 5).Value = row.Cells[3].Value?.ToString();
                        ws.Cell(i + fila + 1, 6).Value = row.Cells[4].Value?.ToString();
                        ws.Cell(i + fila + 1, 7).Value = row.Cells[5].Value?.ToString();
                        ws.Cell(i + fila + 1, 8).Value = row.Cells[6].Value?.ToString();
                        ws.Cell(i + fila + 1, 9).Value = "Junta Administrativa";
                        ws.Cell(i + fila + 1, 10).Value = row.Cells[8].Value?.ToString();
                    }

                    ws.Columns().AdjustToContents();

                    wb.SaveAs(sfd.FileName);
                }

                MessageBox.Show("Excel profesional creado ✅");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void Filtrobtn_Click(object sender, EventArgs e)
        {

        }
    }
}