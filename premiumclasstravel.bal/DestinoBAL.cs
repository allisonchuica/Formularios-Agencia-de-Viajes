using premiumclasstravel.bo;
using premiumclasstravel.dal;
using System.Collections.Generic;

namespace premiumclasstravel.bal
{
    public class DestinoBAL
    {
        private DestinoDAL dal = new DestinoDAL();

        public List<DestinoBO> MostrarDestino()
        {
            return dal.MostrarDestino();
        }

        public bool RegistrarDestino(DestinoBO obj)
        {
            return dal.RegistrarDestino(obj);
        }

        public bool ActualizarDestino(DestinoBO obj)
        {
            return dal.ActualizarDestino(obj);
        }

        public bool EliminarDestino(DestinoBO obj)
        {
            return dal.EliminarDestino(obj);
        }
        public int MostrarCodigoDestino()
        {
            return dal.MostrarCodigoDestino();
        }
    }
}
