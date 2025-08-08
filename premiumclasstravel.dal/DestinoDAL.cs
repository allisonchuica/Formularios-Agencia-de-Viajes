using premiumclasstravel.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace premiumclasstravel.dal
{
    public class DestinoDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;

        int res = 0;

        public List<DestinoBO> MostrarDestino()
        {
            List<DestinoBO> destinos = new List<DestinoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarDestino";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    DestinoBO obj = new DestinoBO();
                    obj.Id = Convert.ToInt32(dr["ID_Destino"]);
                    obj.Pais = dr["Pais"].ToString();
                    obj.Ciudad = dr["Ciudad"].ToString();
                    obj.Descripcion = dr["Descripcion"].ToString();
                    destinos.Add(obj);
                }
                return destinos;
            }
            finally
            {
                objconexion.CerrarConexion();
            }
        }
        public List<DestinoBO> MostrarDestinoTodo()
        {
            List<DestinoBO> destinos = new List<DestinoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarDestinoTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    DestinoBO obj = new DestinoBO();
                    obj.Id = Convert.ToInt32(dr["ID_Destino"].ToString());
                    obj.Pais = dr["Pais"].ToString();
                    obj.Ciudad = dr["Ciudad"].ToString();
                    obj.Descripcion = dr["Descripcion"].ToString();
                    destinos.Add(obj);
                }
                return destinos;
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

        public bool RegistrarDestino(DestinoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarDestino";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@Pais", obj.Pais);
                cmd.Parameters.AddWithValue("@Ciudad", obj.Ciudad);
                cmd.Parameters.AddWithValue("@Descripcion", obj.Descripcion);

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

        public bool ActualizarDestino(DestinoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarDestino";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@Id", obj.Id);
                cmd.Parameters.AddWithValue("@Pais", obj.Pais);
                cmd.Parameters.AddWithValue("@Ciudad", obj.Ciudad);
                cmd.Parameters.AddWithValue("@Descripcion", obj.Descripcion);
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

        public bool EliminarDestino(DestinoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarDestino";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@Id", obj.Id);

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
        public int MostrarCodigoDestino()
        {
            //declaramos una funcion para el codigo
            int destinos = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoDestino";
                cmd.Connection = objconexion.Conectar();
                object res = cmd.ExecuteScalar();
                if (res != null)
                {
                    destinos = (int)res;
                }
                return destinos;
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

