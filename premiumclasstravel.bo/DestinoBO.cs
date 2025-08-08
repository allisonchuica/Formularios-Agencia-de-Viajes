namespace premiumclasstravel.bo
{
    public class DestinoBO
    {
        public int Id { get; set; }
        public string Pais { get; set; }
        public string Ciudad { get; set; }
        public string Descripcion { get; set; }
        public string PaisCiudad
        {
            get { return $"{Pais}, {Ciudad}"; }
        }

    }
}
