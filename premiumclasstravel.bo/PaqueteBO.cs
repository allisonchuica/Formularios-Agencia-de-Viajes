namespace premiumclasstravel.bo
{
    public class PaqueteBO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Cupos { get; set; }
        public DestinoBO Destino { get; set; }
    }
}

