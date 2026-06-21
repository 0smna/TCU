using System;
using System.Linq;
using System.Windows.Forms;
using Inventarios.EF;

namespace Inventarios.View.admin
{
    public partial class Usuarios : Form
    {
        int idSeleccionado = 0;

        public Usuarios()
        {
            InitializeComponent();
            CargarUsuarios();
        }

        private void Usuarios_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        void CargarUsuarios()
        {
            using (var db = new InventarioDBEntities())
            {
                var lista = db.Usuario
                    .Select(u => new
                    {
                        u.Id,
                        u.NombreUsuario,
                        u.Rol,
                        u.FechaCreacion
                    })
                    .ToList();

                dgvUsuarios.DataSource = lista;

                dgvUsuarios.Columns["Id"].Visible = false;
                dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var fila = dgvUsuarios.Rows[e.RowIndex];

            idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsuarios.CurrentRow == null)
                {
                    MessageBox.Show("Selecciona un usuario ❌");
                    return;
                }

                int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["Id"].Value);

                var confirm = MessageBox.Show(
                    "¿Eliminar usuario?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm != DialogResult.Yes) return;

                using (var db = new InventarioDBEntities())
                {
                    var user = db.Usuario.Find(id);

                    if (user != null)
                    {
                        db.Usuario.Remove(user);
                        db.SaveChanges();

                        MessageBox.Show("Usuario eliminado ✅");

                        CargarUsuarios();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // boş bırakabilirsin
        }   
    }
}