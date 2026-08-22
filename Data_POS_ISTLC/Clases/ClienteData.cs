using Microsoft.Data.SqlClient;
using Model_POS_ISTLC.Clases;
using System.Data;

namespace Data_POS_ISTLC.Clases
{
    public class ClienteData
    {
        public void InsertarClienteData(string cedula, string nombres, string apellidos,
            string mail, string direccion, string celular)
        {
            using SqlConnection conexion = ConexionBD.getConexion();
            using SqlCommand comando = CrearComando(conexion, "SP_INS_CLIENTE");
            comando.Parameters.AddWithValue("@CEDULA", cedula);
            comando.Parameters.AddWithValue("@NOMBRES", nombres);
            comando.Parameters.AddWithValue("@APELLIDOS", apellidos);
            comando.Parameters.AddWithValue("@MAIL", mail);
            comando.Parameters.AddWithValue("@DIRECCION", direccion);
            comando.Parameters.AddWithValue("@CELULAR", celular);
            comando.ExecuteNonQuery();
        }

        public List<Cliente> ConsultarClientesData(string? cedula = null)
        {
            List<Cliente> clientes = new List<Cliente>();
            using SqlConnection conexion = ConexionBD.getConexion();
            using SqlCommand comando = CrearComando(conexion, "SP_CONS_CLIENTES");
            comando.Parameters.AddWithValue("@CEDULA",
                string.IsNullOrWhiteSpace(cedula) ? DBNull.Value : cedula);

            using SqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {
                clientes.Add(new Cliente(
                    Convert.ToString(lector["cedula"]) ?? string.Empty,
                    Convert.ToString(lector["nombres"]) ?? string.Empty,
                    Convert.ToString(lector["apellidos"]) ?? string.Empty,
                    Convert.ToString(lector["mail"]) ?? string.Empty,
                    Convert.ToString(lector["direccion"]) ?? string.Empty,
                    Convert.ToString(lector["celular"]) ?? string.Empty,
                    Convert.ToString(lector["estado"]) ?? "ACTIVO"));
            }
            return clientes;
        }

        public void ActualizarClienteData(string cedula, string nombres, string apellidos,
            string mail, string direccion, string celular, string estado)
        {
            using SqlConnection conexion = ConexionBD.getConexion();
            using SqlCommand comando = CrearComando(conexion, "SP_ACT_CLIENTE");
            comando.Parameters.AddWithValue("@CEDULA", cedula);
            comando.Parameters.AddWithValue("@NOMBRES", nombres);
            comando.Parameters.AddWithValue("@APELLIDOS", apellidos);
            comando.Parameters.AddWithValue("@MAIL", mail);
            comando.Parameters.AddWithValue("@DIRECCION", direccion);
            comando.Parameters.AddWithValue("@CELULAR", celular);
            comando.Parameters.AddWithValue("@ESTADO", estado);
            comando.ExecuteNonQuery();
        }

        public void EliminarClienteData(string cedula)
        {
            using SqlConnection conexion = ConexionBD.getConexion();
            using SqlCommand comando = CrearComando(conexion, "SP_ELI_CLIENTE");
            comando.Parameters.AddWithValue("@CEDULA", cedula);
            comando.ExecuteNonQuery();
        }

        private static SqlCommand CrearComando(SqlConnection conexion, string procedimiento)
        {
            return new SqlCommand(procedimiento, conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
        }
    }
}
