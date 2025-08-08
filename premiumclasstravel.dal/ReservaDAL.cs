using premiumclasstravel.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace premiumclasstravel.dal
{
    public class ReservaDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        int res = 0;

        //funcion para mostrar los platos
        public List<ReservaBO> MostrarReserva()
        {
            List<ReservaBO> reservas = new List<ReservaBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarReserva";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ReservaBO obj = new ReservaBO();
                    PaqueteBO objp = new PaqueteBO();
                    ClienteBO objc = new ClienteBO();
                    EstadoReservaBO obje = new EstadoReservaBO();

                    obj.Id = Convert.ToInt32(dr["ID_Reserva"].ToString());
                    obj.FechaReserva = Convert.ToDateTime(dr["Fecha_Reserva"]);
                    obj.CantidadPersonas = Convert.ToInt32(dr["Cantidad_Personas"]);
                    obj.TotalPagar = Convert.ToDecimal(dr["Total_Pagar"].ToString(), CultureInfo.InvariantCulture);

                    objp.Id = Convert.ToInt32(dr["ID_Paquete"].ToString());
                    objp.Nombre = dr["Nombre"].ToString();
                    obj.Paquete = objp;

                    obje.Id = Convert.ToInt32(dr["ID_Estado"].ToString());
                    obje.Nombre_Estado = dr["Nombre_Estado"].ToString();
                    obj.Estado = obje;

                    objc.Id = Convert.ToInt32(dr["ID_Cliente"].ToString());
                    objc.Nombres = dr["Nombres"].ToString();
                    objc.Apellidos = dr["Apellidos"].ToString();
                    obj.Cliente = objc;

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


        public List<ReservaBO> MostrarReservaTodo()
        {
            List<ReservaBO> reservas = new List<ReservaBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarReservaTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ReservaBO obj = new ReservaBO();
                    PaqueteBO objp = new PaqueteBO();
                    ClienteBO objc = new ClienteBO();
                    EstadoReservaBO obje = new EstadoReservaBO();

                    obj.Id = Convert.ToInt32(dr["ID_Paquete"].ToString());
                    obj.FechaReserva = Convert.ToDateTime(dr["Fecha_Reserva"]);
                    obj.CantidadPersonas = Convert.ToInt32(dr["Cantidad_Personas"].ToString());

                    obj.TotalPagar = Convert.ToInt32(dr["Total_Pagar"].ToString());

                    objp.Nombre = dr["Nombre"].ToString();
                    obj.Paquete = objp;

                    obje.Nombre_Estado = dr["Nombre_Estado"].ToString();
                    obj.Estado = obje;

                    objc.Nombres = dr["Nombres"].ToString();
                    objc.Apellidos = dr["Apellidos"].ToString();
                    obj.Cliente = objc;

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


        public bool RegistrarReserva(ReservaBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarReserva";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@ID_Cliente", obj.Cliente.Id);
                cmd.Parameters.AddWithValue("@ID_Paquete", obj.Paquete.Id);
                cmd.Parameters.AddWithValue("@ID_Estado", obj.Estado.Id);
                cmd.Parameters.AddWithValue("@Cantidad_Personas", obj.CantidadPersonas);
                cmd.Parameters.AddWithValue("@Fecha_Reserva", obj.FechaReserva);
                cmd.Parameters.AddWithValue("@Total_Pagar", obj.TotalPagar);
                res = cmd.ExecuteNonQuery();
                if (res == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (SqlException ex)
            {

                Console.WriteLine(ex.ToString());
                return false;
            }
            finally
            {
                objconexion.CerrarConexion();
            }
        }

        //creamos una funcion para actualizar
        public bool ActualizarReserva(ReservaBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarReserva";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@ID", obj.Id);
                cmd.Parameters.AddWithValue("@ID_Cliente", obj.Cliente.Id);
                cmd.Parameters.AddWithValue("@ID_Paquete", obj.Paquete.Id);
                cmd.Parameters.AddWithValue("@ID_Estado", obj.Estado.Id);
                cmd.Parameters.AddWithValue("@Cantidad_Personas", obj.CantidadPersonas);
                cmd.Parameters.AddWithValue("@Fecha_Reserva", obj.FechaReserva);
                cmd.Parameters.AddWithValue("@Total_Pagar", obj.TotalPagar);
                res = cmd.ExecuteNonQuery();
                if (res == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (SqlException ex)
            {

                Console.WriteLine(ex.ToString());
                return false;
            }
            finally
            {
                objconexion.CerrarConexion();
            }
        }

        //creamos una funcion para eliminar
        public bool EliminarReserva(ReservaBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarReserva";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@ID", obj.Id);
                res = cmd.ExecuteNonQuery();
                if (res == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (SqlException ex)
            {

                Console.WriteLine(ex.ToString());
                return false;
            }
            finally
            {
                objconexion.CerrarConexion();
            }
        }


        public int MostrarCodigoReserva()
        {
            //declaramos una funcion para el codigo
            int reservas = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoReserva";
                cmd.Connection = objconexion.Conectar();
                object res = cmd.ExecuteScalar();
                if (res != null)
                {
                    reservas = (int)res;
                }
                return reservas;
            }
            catch (SqlException ex)
            {

                Console.WriteLine(ex.ToString());
                return 0;
            }
            finally
            {
                objconexion.CerrarConexion();
            }
        }
    }
}