using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model_POS_ISTLC.Clases
{
    public class Usuario
    {
        private int id;
        private string codigo;
        private string nombre;
        private string apellido;
        private string contrasena;
        private string estado;

        public Usuario(int id, string codigo, string nombre, string apellido, string contrasena, string estado)
        {
            this.id = id;
            this.codigo = codigo;
            this.nombre = nombre;
            this.apellido = apellido;
            this.contrasena = contrasena;
            this.estado = estado;
        }

        public int Id { get => id; set => id = value; }
        public string Codigo { get => codigo; set => codigo = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellido { get => apellido; set => apellido = value; }
        public string Nombres_Completos { get => $"{nombre} {apellido}"; }
        public string Contrasena { get => contrasena; set => contrasena = value; }
        public string Estado { get => estado; set => estado = value; }
    }
}