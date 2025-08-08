using premiumclasstravel.bo;
using premiumclasstravel.dal;
using System.Collections.Generic;

namespace premiumclasstravel.bal
{
    public class EstadoReservaBAL
    {
        private EstadoReservaDAL dal = new EstadoReservaDAL();

        public List<EstadoReservaBO> MostrarEstadoReserva()
        {
            return dal.MostrarEstadoReserva();
        }
    }
}
