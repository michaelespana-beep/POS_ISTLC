using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_POS_ISTLC
{
    internal static class ConexionBD
    {
        private static readonly string cadenaConexionUsuarioSql = "Data Source=PC5_LAB1\\MSSQLSERVER_2026;Initial Catalog=POS_ISTLC;User ID=SA;Password=123456;TrustServerCertificate=True;";



        public static SqlConnection getConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexionUsuarioSql);
            conexion.Open();
            return conexion;
        }

    }
}