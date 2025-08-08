using premiumclasstravel.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace premiumclasstravel.dal
{
    public class EstadoReservaDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        int res = 0;
        public List<EstadoReservaBO> MostrarEstadoReserva()
        {
            List<EstadoReservaBO> reservas = new List<EstadoReservaBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarEstadoReserva";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {

                    EstadoReservaBO obj = new EstadoReservaBO();

                    obj.Id = Convert.ToInt32(dr["ID_Estado"].ToString());
                    obj.Nombre_Estado = dr["Nombre_Estado"].ToString();

                    reservas.Add(obj);
                }
                return reservas;
            }
            catch (SqlException ex)
            {

                Console.WriteLine(ex.ToString());
                return null;
            }
            finally
            {
                objconexion.CerrarConexion();
            }
        }
    }
}