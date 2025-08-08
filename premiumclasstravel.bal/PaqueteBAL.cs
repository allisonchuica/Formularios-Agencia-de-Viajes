using premiumclasstravel.bo;
using premiumclasstravel.dal;
using System.Collections.Generic;

namespace premiumclasstravel.bal
{
    public class PaqueteBAL
    {
        private PaqueteDAL dal = new PaqueteDAL();

        public List<PaqueteBO> MostrarPaquete()
        {
            return dal.MostrarPaquete();
        }

        public List<PaqueteBO> MostrarPaqueteTodo()
        {
            return dal.MostrarPaqueteTodo();
        }

        public bool RegistrarPaquete(PaqueteBO obj)
        {
            return dal.RegistrarPaquete(obj);
        }

        public bool ActualizarPaquete(PaqueteBO obj)
        {
            return dal.ActualizarPaquete(obj);
        }

        public bool EliminarPaquete(PaqueteBO obj)
        {
            return dal.EliminarPaquete(obj);
        }

        public int MostrarCodigoPaquete()
        {
            return dal.MostrarCodigoPaquete();
        }
    }
}

