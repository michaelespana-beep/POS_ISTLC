using Data_POS_ISTLC.Clases;
using Model_POS_ISTLC.Clases;

namespace Controller_POS_ISTLC.Clases
{
    public class ClienteController
    {
        private readonly ClienteData clienteData = new ClienteData();

        public void InsertarCliente(string cedula, string nombres, string apellidos,
            string mail, string direccion, string celular)
        {
            ValidarCliente(cedula, nombres, apellidos);
            clienteData.InsertarClienteData(cedula.Trim(), nombres.Trim(), apellidos.Trim(),
                mail.Trim(), direccion.Trim(), celular.Trim());
        }

        public List<Cliente> ConsultarClientes(string? cedula = null)
        {
            return clienteData.ConsultarClientesData(cedula?.Trim());
        }

        public void ActualizarCliente(string cedula, string nombres, string apellidos,
            string mail, string direccion, string celular, string estado)
        {
            ValidarCliente(cedula, nombres, apellidos);
            clienteData.ActualizarClienteData(cedula.Trim(), nombres.Trim(), apellidos.Trim(),
                mail.Trim(), direccion.Trim(), celular.Trim(), estado);
        }

        public void EliminarCliente(string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula))
                throw new ArgumentException("Ingrese la cédula del cliente que desea eliminar.");

            clienteData.EliminarClienteData(cedula.Trim());
        }

        private static void ValidarCliente(string cedula, string nombres, string apellidos)
        {
            if (string.IsNullOrWhiteSpace(cedula))
                throw new ArgumentException("La cédula es obligatoria.");
            if (string.IsNullOrWhiteSpace(nombres))
                throw new ArgumentException("Los nombres son obligatorios.");
            if (string.IsNullOrWhiteSpace(apellidos))
                throw new ArgumentException("Los apellidos son obligatorios.");
        }
    }
}
