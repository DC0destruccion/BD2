using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BD2.BD
{
    internal class RespaldoBD
    {
        private Conexion conexion = new Conexion();

        public void CrearRespaldo(string rutaArchivo)
        {
            SqlConnection cn = conexion.Abrir();

            string query = $"BACKUP DATABASE BD2 TO DISK = 'C:\\RESPALDOS SQL\\BD2.bak'";

            SqlCommand cmd = new SqlCommand(query, cn);
            cmd.ExecuteNonQuery();

            conexion.Cerrar();
        }
    }
}
