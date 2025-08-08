using premiumclasstravel.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace premiumclasstravel.dal
{
    public class PaqueteDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        int res = 0;

        //funcion para mostrar los platos
        public List<PaqueteBO> MostrarPaquete()
        {
            List<PaqueteBO> paquetes = new List<PaqueteBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarPaquete";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    PaqueteBO obj = new PaqueteBO();
                    DestinoBO objd = new DestinoBO();
                    obj.Id = Convert.ToInt32(dr["ID_Paquete"].ToString());
                    obj.Nombre = dr["Nombre"].ToString();
                    obj.Precio = Convert.ToDecimal(dr["Precio"]);
                    obj.Cupos = Convert.ToInt32(dr["Cupos"].ToString());

                    objd.Pais = dr["Pais"].ToString();
                    objd.Ciudad = dr["Ciudad"].ToString();
                    obj.Destino = objd;

                    paquetes.Add(obj);
                }
                return paquetes;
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


        public List<PaqueteBO> MostrarPaqueteTodo()
        {
            List<PaqueteBO> paquetes = new List<PaqueteBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarPaqueteTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    PaqueteBO obj = new PaqueteBO();
                    DestinoBO objd = new DestinoBO();
                    obj.Id = Convert.ToInt32(dr["ID_Paquete"].ToString());
                    obj.Nombre = dr["Nombre"].ToString();
                    obj.Precio = Convert.ToDecimal(dr["Precio"]);
                    obj.Cupos = Convert.ToInt32(dr["Cupos"].ToString());

                    objd.Pais = dr["Pais"].ToString();
                    obj.Destino = objd;

                    objd.Ciudad = dr["Ciudad"].ToString();
                    obj.Destino = objd;

                    paquetes.Add(obj);
                }
                return paquetes;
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


        public bool RegistrarPaquete(PaqueteBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarPaquete";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                cmd.Parameters.AddWithValue("@Precio", obj.Precio);
                cmd.Parameters.AddWithValue("@Cupos", obj.Cupos);
                cmd.Parameters.AddWithValue("@ID_Destino", obj.Destino.Id);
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
        public bool ActualizarPaquete(PaqueteBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarPaquete";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@ID", obj.Id);
                cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);
                cmd.Parameters.AddWithValue("@Precio", obj.Precio);
                cmd.Parameters.AddWithValue("@Cupos", obj.Cupos);
                cmd.Parameters.AddWithValue("@ID_Destino", obj.Destino.Id);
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
        public bool EliminarPaquete(PaqueteBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarPaquete";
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


        public int MostrarCodigoPaquete()
        {
            //declaramos una funcion para el codigo
            int paquetes = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoPaquete";
                cmd.Connection = objconexion.Conectar();
                object res = cmd.ExecuteScalar();
                if (res != null)
                {
                    paquetes = (int)res;
                }
                return paquetes;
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