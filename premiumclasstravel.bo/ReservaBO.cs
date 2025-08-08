using System;

namespace premiumclasstravel.bo
{
    public class ReservaBO
    {
        public int Id { get; set; }
        public int CantidadPersonas { get; set; }
        public DateTime FechaReserva { get; set; }
        public decimal TotalPagar { get; set; }

        public ClienteBO Cliente { get; set; }
        public PaqueteBO Paquete { get; set; }
        public EstadoReservaBO Estado { get; set; }


    }
}
