using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Inventarios.View.admin
{
    public partial class adminpanel : Form
    {
        public adminpanel()
        {
            InitializeComponent();
        }

        // =========================
        // UYGULAMAYI KAPAT
        // =========================
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // =========================
        // ADMIN FORM'A GİT
        // =========================
        private void bttnAdminPanel_Click(object sender, EventArgs e)
        {
            AdminForm form = new AdminForm("Admin");
            form.FormClosed += (s, args) => this.Show(); // geri dönüş
            form.Show();
            this.Hide();
        }

        // =========================
        // ADMIN AGREGAR FORM'A GİT
        // =========================
        private void bttnAdminForm_Click(object sender, EventArgs e)
        {
            Adminagregar form = new Adminagregar();
            form.FormClosed += (s, args) => this.Show(); // geri dönüş
            form.Show();
            this.Hide();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            Usuarios form = new Usuarios();
            form.Show();
        }
    }
}
