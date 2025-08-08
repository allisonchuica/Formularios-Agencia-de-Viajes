using System;
using System.Data.SqlClient;

namespace premiumclasstravel.dal
{
    public class ConexionDAL
    {
        private string cadena = "Data Source=DESKTOP-5R9HAUO; Initial Catalog=premiumclasstravel; Integrated Security=True; TrustServerCertificate=True;";

        private SqlConnection xcon;

        public SqlConnection Conectar()
        {
            try
            {
                xcon = new SqlConnection(cadena);
                xcon.Open();
                return xcon;
            }
            catch (SqlException ex)
            {

                Console.WriteLine(ex.ToString());
                return null;
            }
        }

        public void CerrarConexion()
        {
            xcon.Close();
            xcon.Dispose();
        }


    }
}
