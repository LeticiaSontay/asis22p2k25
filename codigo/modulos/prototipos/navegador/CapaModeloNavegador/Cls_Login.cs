using System;
using System.Data;
using System.Data.Odbc;

namespace Capa_Modelo_Navegador
{
    public class Cls_Login
    {
        private Cls_ConexionMYSQL con = new Cls_ConexionMYSQL();

        public bool ValidarLogin(string usuario, string password)
        {
            try
            {
                using (OdbcConnection conn = con.conexion())
                {
                    conn.Open();

                    string query = "SELECT COUNT(*) FROM usuarios WHERE usuario = ? AND password = ?";

                    using (OdbcCommand cmd = new OdbcCommand(query, conn))
                    {
                        cmd.Parameters.Add("@usuario", OdbcType.VarChar).Value = usuario;
                        cmd.Parameters.Add("@password", OdbcType.VarChar).Value = password;

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al validar el login: " + ex.Message, ex);
            }
        }

        public DataTable ObtenerDatosUsuario(string usuario)
        {
            try
            {
                using (OdbcConnection conn = con.conexion())
                {
                    conn.Open();

                    string query = "SELECT id_usuario, usuario, rol, nombre_completo FROM usuarios WHERE usuario = ?";

                    using (OdbcCommand cmd = new OdbcCommand(query, conn))
                    {
                        cmd.Parameters.Add("@usuario", OdbcType.VarChar).Value = usuario;

                        using (OdbcDataAdapter da = new OdbcDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los datos del usuario: " + ex.Message, ex);
            }
        }
    }
}
