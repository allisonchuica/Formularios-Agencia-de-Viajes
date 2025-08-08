using premiumclasstravel.bo;
using premiumclasstravel.dal;
using System.Collections.Generic;

namespace premiumclasstravel.bal
{
    public class ReservaBAL
    {
        private ReservaDAL dal = new ReservaDAL();

        public List<ReservaBO> MostrarReserva()
        {
            return dal.MostrarReserva();
        }

        public List<ReservaBO> MostrarReservaTodo()
        {
            return dal.MostrarReservaTodo();
        }

        public bool RegistrarReserva(ReservaBO obj)
        {
            return dal.RegistrarReserva(obj);
        }

        public bool ActualizarReserva(ReservaBO obj)
        {
            return dal.ActualizarReserva(obj);
        }

        public bool EliminarReserva(ReservaBO obj)
        {
            return dal.EliminarReserva(obj);
        }

        public int MostrarCodigoReserva()
        {
            return dal.MostrarCodigoReserva();
        }
    }
}
