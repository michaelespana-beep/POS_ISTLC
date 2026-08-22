using Microsoft.Data.SqlClient;
using System;
using System.IO;

namespace Data_POS_ISTLC
{
    internal static class ConexionBD
    {
        /*
            CADENA DE CONEXION
            ------------------
            El nombre del servidor SQL cambia en cada computadora, por eso la
            cadena NO esta fija en el codigo. Se busca en este orden:

            1. Un archivo llamado "conexion.txt". Se busca en la carpeta del
               .exe y luego en las carpetas superiores, asi que basta con
               dejarlo junto a POS_ISTLC.slnx (la raiz del proyecto).
               Ese archivo NO se sube a GitHub: cada maquina tiene el suyo.

            2. Si no existe el archivo, se usa CadenaPorDefecto (de aqui abajo).

            Ejemplos de contenido para conexion.txt:

            Autenticacion de Windows (lo mas comun en el laboratorio):
            Data Source=NOMBRE-PC\SQLEXPRESS;Initial Catalog=POS_ISTLC;Integrated Security=True;TrustServerCertificate=True;

            Autenticacion de SQL Server (usuario y contrasena):
            Data Source=NOMBRE-PC\SQLEXPRESS;Initial Catalog=POS_ISTLC;User ID=sa;Password=SuClave;TrustServerCertificate=True;

            Para saber el nombre del servidor, en SSMS ejecute:  SELECT @@SERVERNAME
        */
        private const string CadenaPorDefecto =
            "Data Source=ANDER\\MSSQLSERVER_2026;Initial Catalog=POS_ISTLC;" +
            "Integrated Security=True;TrustServerCertificate=True;";

        private const string NombreArchivoConfiguracion = "conexion.txt";

        private static readonly string cadenaConexion = LeerCadenaConexion();

        public static SqlConnection getConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            try
            {
                conexion.Open();
            }
            catch (SqlException ex)
            {
                conexion.Dispose();
                throw new Exception(ArmarMensajeDeAyuda(ex), ex);
            }
            return conexion;
        }

        /// <summary>Lee conexion.txt si existe; si no, usa la cadena por defecto.</summary>
        private static string LeerCadenaConexion()
        {
            try
            {
                string? ruta = BuscarArchivoConfiguracion();
                if (ruta == null) return CadenaPorDefecto;

                foreach (string linea in File.ReadAllLines(ruta))
                {
                    string texto = linea.Trim();
                    // Se ignoran lineas vacias y comentarios (# o --).
                    if (texto.Length == 0 || texto.StartsWith("#") || texto.StartsWith("--"))
                        continue;
                    return texto;
                }
            }
            catch
            {
                // Si el archivo no se puede leer, se sigue con la cadena por defecto.
            }
            return CadenaPorDefecto;
        }

        /// <summary>Busca conexion.txt desde la carpeta del .exe hacia arriba.</summary>
        private static string? BuscarArchivoConfiguracion()
        {
            DirectoryInfo? carpeta = new DirectoryInfo(AppContext.BaseDirectory);
            for (int nivel = 0; nivel < 8 && carpeta != null; nivel++)
            {
                string ruta = Path.Combine(carpeta.FullName, NombreArchivoConfiguracion);
                if (File.Exists(ruta)) return ruta;
                carpeta = carpeta.Parent;
            }
            return null;
        }

        private static string ArmarMensajeDeAyuda(SqlException ex)
        {
            string salto = Environment.NewLine;
            return "No se pudo conectar con SQL Server." + salto + salto +
                   "Cadena utilizada:" + salto +
                   OcultarContrasena(cadenaConexion) + salto + salto +
                   "Revise lo siguiente:" + salto +
                   "  1. Que el servicio de SQL Server este iniciado." + salto +
                   "  2. Que el nombre del servidor sea el de ESTA computadora." + salto +
                   "     En SSMS ejecute:  SELECT @@SERVERNAME" + salto +
                   "  3. Que exista la base POS_ISTLC. Si no, ejecute en SSMS el archivo" + salto +
                   "     BaseDatos\\00_INSTALACION_COMPLETA.sql" + salto +
                   "  4. Si cambio de computadora, cree el archivo conexion.txt en la" + salto +
                   "     carpeta del proyecto (junto a POS_ISTLC.slnx) con la cadena correcta." + salto + salto +
                   "Detalle tecnico: " + ex.Message;
        }

        /// <summary>Evita mostrar la contrasena en los mensajes de error.</summary>
        private static string OcultarContrasena(string cadena)
        {
            string resultado = string.Empty;
            foreach (string parte in cadena.Split(';'))
            {
                if (parte.Trim().Length == 0) continue;

                string inicio = parte.TrimStart().ToUpperInvariant();
                bool esClave = inicio.StartsWith("PASSWORD") || inicio.StartsWith("PWD");
                resultado += (esClave ? "Password=*****" : parte.Trim()) + ";";
            }
            return resultado;
        }
    }
}
