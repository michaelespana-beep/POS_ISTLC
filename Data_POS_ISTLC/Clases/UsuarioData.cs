using Model_POS_ISTLC.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Runtime.Serialization.Json;
using System.Data;

namespace Data_POS_ISTLC.Clases
{
    public class UsuarioData
    {
        public Usuario? getLoginData(string codigo, string contrasena)
        {
            try
            {
                SqlCommand comando = new SqlCommand();
                comando.Connection = ConexionBD.getConexion();
                comando.CommandText = "SP_CONS_LOGIN";
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.AddWithValue("@USUARIO", codigo);
                comando.Parameters.AddWithValue("@CONTRASENA", contrasena);
                SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                DataSet ds = new DataSet();
                adaptador.Fill(ds);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    return new Usuario(Convert.ToInt32(row["id"].ToString()), row["codigo"].ToString(), row["nombres"].ToString(), row["apellidos"].ToString(), "", row["estado"].ToString());
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener los datos de inicio de sesión: " + ex.Message);

            }

        }
    }
}
