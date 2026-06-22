using Inventarios.EF;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Inventarios.View.admin
{
    public partial class Adminagregar : Form
    {
        public Adminagregar()
        {
            InitializeComponent();

            if (!DesignMode)
            {
                CargarCombos();
            }
        }

        // =========================
        // FORM LOAD
        // =========================
        private void Adminagregar_Load(object sender, EventArgs e)
        {
            CargarCombos();
        }

        // =========================
        // COMBOS DOLDUR
        // =========================
        void CargarCombos()
        {
            using (var db = new InventarioDBEntities())
            {
                // MARCA
                cmbMarca.DataSource = db.Marca.ToList();
                cmbMarca.DisplayMember = "Nombre";
                cmbMarca.ValueMember = "Id";

                // ESTADO
                cmbEstado.DataSource = db.Estado.ToList();
                cmbEstado.DisplayMember = "Nombre";
                cmbEstado.ValueMember = "Id";

                // MODO ADQUISICION
                cmbAdquisicion.DataSource = db.ModoAdquisicion.ToList();
                cmbAdquisicion.DisplayMember = "Nombre";
                cmbAdquisicion.ValueMember = "Id";
            }
        }

        // =========================
        // MARCA EKLE
        // =========================
        private void btnAddMarca_Click(object sender, EventArgs e)
        {
            using (var db = new InventarioDBEntities())
            {
                if (string.IsNullOrWhiteSpace(txtMarca.Text))
                {
                    MessageBox.Show("Ingrese Marca ❌");
                    return;
                }

                db.Marca.Add(new Marca
                {
                    Nombre = txtMarca.Text.Trim()
                });

                db.SaveChanges();

                MessageBox.Show("Marca agregada ✅");

                txtMarca.Clear();
                CargarCombos();
            }
        }

        // =========================
        // ESTADO EKLE
        // =========================
        private void btnAddEstado_Click(object sender, EventArgs e)
        {
            using (var db = new InventarioDBEntities())
            {
                if (string.IsNullOrWhiteSpace(txtEstado.Text))
                {
                    MessageBox.Show("Ingrese Estado ❌");
                    return;
                }

                db.Estado.Add(new Estado
                {
                    Nombre = txtEstado.Text.Trim()
                });

                db.SaveChanges();

                MessageBox.Show("Estado agregado ✅");

                txtEstado.Clear();
                CargarCombos();
            }
        }

        // =========================
        // MODO ADQUISICION EKLE
        // =========================
        private void btnAddModoAdquisicion_Click(object sender, EventArgs e)
        {
            using (var db = new InventarioDBEntities())
            {
                if (string.IsNullOrWhiteSpace(txtModoAdquiscion.Text))
                {
                    MessageBox.Show("Ingrese Modo Adquisición ❌");
                    return;
                }

                db.ModoAdquisicion.Add(new ModoAdquisicion
                {
                    Nombre = txtModoAdquiscion.Text.Trim()
                });

                db.SaveChanges();

                MessageBox.Show("Modo agregado ✅");

                txtModoAdquiscion.Clear();
                CargarCombos();
            }
        }

        // =========================
        // MARCA SİL
        // =========================
        private void btnEliminarMarca_Click(object sender, EventArgs e)
        {
            if (cmbMarca.SelectedValue == null) return;

            int id = (int)cmbMarca.SelectedValue;

            using (var db = new InventarioDBEntities())
            {
                var item = db.Marca.Find(id);

                if (item != null)
                {
                    db.Marca.Remove(item);
                    db.SaveChanges();

                    MessageBox.Show("Marca eliminada 🗑️");
                    CargarCombos();
                }
            }
        }

        // =========================
        // ESTADO SİL
        // =========================
        private void bttnElimanarEstado_Click(object sender, EventArgs e)
        {
            if (cmbEstado.SelectedValue == null) return;

            int id = (int)cmbEstado.SelectedValue;

            using (var db = new InventarioDBEntities())
            {
                var item = db.Estado.Find(id);

                if (item != null)
                {
                    db.Estado.Remove(item);
                    db.SaveChanges();

                    MessageBox.Show("Estado eliminado 🗑️");
                    CargarCombos();
                }
            }
        }

        // =========================
        // MODO SİL
        // =========================
        private void bttnElimanarModoAdquisicion_Click(object sender, EventArgs e)
        {
            if (cmbAdquisicion.SelectedValue == null) return;

            int id = (int)cmbAdquisicion.SelectedValue;

            using (var db = new InventarioDBEntities())
            {
                var item = db.ModoAdquisicion.Find(id);

                if (item != null)
                {
                    db.ModoAdquisicion.Remove(item);
                    db.SaveChanges();

                    MessageBox.Show("Modo eliminado 🗑️");
                    CargarCombos();
                }
            }
        }

        // =========================
        // BOŞ EVENTLER
        // =========================
        private void txtMarca_TextChanged(object sender, EventArgs e) { }
        private void cmbMarca_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtEstado_TextChanged(object sender, EventArgs e) { }
        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtModoAdquiscion_TextChanged(object sender, EventArgs e) { }
        private void cmbAdquisicion_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}