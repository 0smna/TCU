using Inventarios.EF;
using Inventarios.View.admin;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Inventarios
{
    public partial class Inicecion : Form
    {
        public Inicecion()
        {
            InitializeComponent();
        }

        // =========================
        // REGISTRAR
        // =========================
        private void RegistrarBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string usuario = UsuarioText.Text.Trim();
                string contrasena = ContrasennaText.Text;

                if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasena))
                {
                    MessageBox.Show("No deje campos vacíos ❌");
                    return;
                }

                using (var db = new InventarioDBEntities())
                {
                    var existe = db.Usuario.Any(u => u.NombreUsuario == usuario);

                    if (existe)
                    {
                        MessageBox.Show("El usuario ya existe ❌");
                        return;
                    }

                    var nuevoUsuario = new Usuario
                    {
                        NombreUsuario = usuario,
                        PasswordHash = contrasena,
                        Rol = "Usuario"
                    };

                    db.Usuario.Add(nuevoUsuario);
                    db.SaveChanges();

                    MessageBox.Show("Usuario registrado correctamente ✅");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // =========================
        // LOGIN
        // =========================
        private void IngresarBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string usuario = UsuarioText.Text.Trim();
                string contrasena = ContrasennaText.Text;

                using (var db = new InventarioDBEntities())
                {
                    var user = db.Usuario
                        .FirstOrDefault(u => u.NombreUsuario == usuario && u.PasswordHash == contrasena);

                    if (user == null)
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos ❌");
                        return;
                    }

                    MessageBox.Show("Inicio exitoso ✅");

                    // 🔥 DIRECT ADMIN PANEL (NEW ENTRY POINT)
                    adminpanel panel = new adminpanel();
                    panel.Show();

                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // =========================
        // EVENTS (BOŞ)
        // =========================
        private void ContrasennaText_TextChanged(object sender, EventArgs e) { }
        private void UsuarioText_TextChanged(object sender, EventArgs e) { }
        private void Inicecion_Load(object sender, EventArgs e) { }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

       
    }
}