using Data_POS_ISTLC.Clases;
using Model_POS_ISTLC.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Controller_POS_ISTLC.Clases
{
    public class UsuarioController
    {
        public Usuario? getLogin(string codigo, string contrasena)
        {
            UsuarioData objUsuarioData = new UsuarioData();
            Usuario? objUsuario = objUsuarioData.getLoginData(codigo, contrasena);
            return objUsuario;
        }
    }
}
