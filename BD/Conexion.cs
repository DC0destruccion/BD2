using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BD2.BD
{
    internal class Conexion
    {
        public SqlConnection conexion;

        public Conexion()
        {
            // Ajusta el nombre del servidor según tu instancia
            string cadena = "Server=VICTOR\\Victo;Database=BD2;User Id=dcC#;Password=Dc.2026;";
            conexion = new SqlConnection(cadena);
        }

        public SqlConnection Abrir()
        {
            if (conexion.State == System.Data.ConnectionState.Closed)
                conexion.Open();
            return conexion;
        }

        public void Cerrar()
        {
            if (conexion.State == System.Data.ConnectionState.Open)
                conexion.Close();
        }
    }
}
