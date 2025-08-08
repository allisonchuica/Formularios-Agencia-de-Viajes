namespace premiumclasstravel.bo
{
    public class ClienteBO
    {
        public int Id { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Nro { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        public TipoDocumentoBO TipoDocumento { get; set; }
        public string NombresApellidos
        {
            get { return $"{Nombres}" + " " + $"{Apellidos}"; }
        }

    }
}
