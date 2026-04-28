using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BD2.BD
{
    internal class UsuarioDAO
    {
        private Conexion conexion = new Conexion();

        public bool ValidarLogin(string usuario, string clave)
        {
            SqlConnection cn = conexion.Abrir();

            string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario=@usuario AND Clave=@clave";
            SqlCommand cmd = new SqlCommand(query, cn);
            cmd.Parameters.AddWithValue("@usuario", usuario);
            cmd.Parameters.AddWithValue("@clave", clave);

            int count = (int)cmd.ExecuteScalar();

            conexion.Cerrar();
            return count > 0;
        }
    }
}
