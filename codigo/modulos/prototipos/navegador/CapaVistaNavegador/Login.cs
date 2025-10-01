using System;
using System.Windows.Forms;
using Capa_Controlador_Navegador;

namespace Capa_Vista_Navegador
{
    public partial class Login : Form
    {
        private Cls_ControladorLogin controlador = new Cls_ControladorLogin();

        public Login()
        {
            InitializeComponent();
        }

        public void usuario_TextChanged(object sender, EventArgs e) { }

        public void contrasena_TextChanged(object sender, EventArgs e) { }

        private void loginBoton_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            bool loginExitoso = controlador.ValidarCredenciales(usuario, contrasena);

            if (loginExitoso)
            {
                MessageBox.Show("Bienvenido " + usuario, "Acceso permitido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Abrir formulario principal (ejemplo)
                Form frmPrincipal = new Form(); // Reemplaza con tu Form real: new FrmPrincipal();
                frmPrincipal.Show();

                this.Hide(); // Ocultar login
            }
            else
            {
                MessageBox.Show("❌ Usuario o contraseña incorrectos.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtContrasena.Clear();
                txtUsuario.Focus();
            }
        }
    }
}
