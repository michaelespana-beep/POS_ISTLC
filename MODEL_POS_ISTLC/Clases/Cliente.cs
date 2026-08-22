using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model_POS_ISTLC.Clases
{
    public class Cliente
    {
        private string cedula;
        private string nombres;
        private string apellidos;
        private string mail;
        private string direccion;
        private string celular;
        private string estado;

        public Cliente(string cedula, string nombres, string apellidos, string mail, string direccion, string celular, string estado)
        {
            this.cedula = cedula;
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.mail = mail;
            this.direccion = direccion;
            this.celular = celular;
            this.estado = estado;
        }

        public string Cedula { get => cedula; set => cedula = value; }
        public string Nombres { get => nombres; set => nombres = value; }
        public string Apellidos { get => apellidos; set => apellidos = value; }
        public string Nombres_Completos { get => $"{nombres} {apellidos}"; }
        public string Mail { get => mail; set => mail = value; }
        public string Direccion { get => direccion; set => direccion = value; }
        public string Celular { get => celular; set => celular = value; }
        public string Estado { get => estado; set => estado = value; }
    }
}