using premiumclasstravel.bo;
using premiumclasstravel.dal;
using System.Collections.Generic;

namespace premiumclasstravel.bal
{
    public class ClienteBAL
    {
        private ClienteDAL dal = new ClienteDAL();

        public List<ClienteBO> MostrarCliente()
        {
            return dal.MostrarCliente();
        }

        public List<ClienteBO> MostrarClienteTodo()
        {
            return dal.MostrarClienteTodo();
        }

        public bool RegistrarCliente(ClienteBO obj)
        {
            return dal.RegistrarCliente(obj);
        }

        public bool ActualizarCliente(ClienteBO obj)
        {
            return dal.ActualizarCliente(obj);
        }

        public bool EliminarCliente(ClienteBO obj)
        {
            return dal.EliminarCliente(obj);
        }

        public int MostrarCodigoCliente()
        {
            return dal.MostrarCodigoCliente();
        }
    }
}