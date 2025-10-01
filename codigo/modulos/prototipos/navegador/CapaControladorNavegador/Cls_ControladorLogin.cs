using System;
using System.Data;
using System.Windows.Forms;
using Capa_Modelo_Navegador;

namespace Capa_Controlador_Navegador
{
    public class Cls_ControladorLogin
    {
        private Cls_Login loginDAO = new Cls_Login();

        public bool ValidarCredenciales(string usuario, string password)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("⚠️ Debe ingresar usuario y contraseña.");
                return false;
            }

            try
            {
                bool valido = loginDAO.ValidarLogin(usuario, password);

                if (valido)
                {
                    MessageBox.Show("✅ Bienvenido " + usuario);
                    return true;
                }
                else
                {
                    MessageBox.Show("❌ Usuario o contraseña incorrectos.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al validar credenciales: " + ex.Message);
                return false;
            }
        }

        public DataTable ObtenerDatosUsuario(string usuario)
        {
            try
            {
                return loginDAO.ObtenerDatosUsuario(usuario);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener datos del usuario: " + ex.Message);
                return null;
            }
        }

        public void RellenarDatosUsuario(Control contenedor, string usuario)
        {
            DataTable dt = ObtenerDatosUsuario(usuario);
            if (dt == null || dt.Rows.Count == 0) return;

            DataRow fila = dt.Rows[0];

            foreach (DataColumn col in dt.Columns)
            {
                TextBox txt = contenedor.Controls[col.ColumnName] as TextBox;
                if (txt != null)
                    txt.Text = fila[col]?.ToString();
            }
        }
    }
}
