using premiumclasstravel.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace premiumclasstravel.dal
{
    public class TipoDocumentoDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;

        int res = 0;

        public List<TipoDocumentoBO> MostrarTipoDocumento()
        {
            List<TipoDocumentoBO> tipodocu = new List<TipoDocumentoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarTipoDocumento";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    TipoDocumentoBO obj = new TipoDocumentoBO();
                    obj.Id = Convert.ToInt32(dr["ID_TipoDocumento"]);
                    obj.Nombre = dr["Nombre"].ToString();
                    tipodocu.Add(obj);
                }
                return tipodocu;
            }
            finally
            {
                objconexion.CerrarConexion();
            }
        }
        public List<TipoDocumentoBO> MostrarTipoDocumentoTodo()
        {
            List<TipoDocumentoBO> tipodocu = new List<TipoDocumentoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarTipoDocumentoTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    TipoDocumentoBO obj = new TipoDocumentoBO();
                    obj.Id = Convert.ToInt32(dr["ID_TipoDocumento"].ToString());
                    obj.Nombre = dr["Nombre"].ToString();
                    tipodocu.Add(obj);
                }
                return tipodocu;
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

        public bool RegistrarTipoDocumento(TipoDocumentoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarTipoDocumento";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@nombre", obj.Nombre);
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

        public bool ActualizarTipoDocumento(TipoDocumentoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarTipoDocumento";
                cmd.Connection = objconexion.Conectar();

                cmd.Parameters.AddWithValue("@Id", obj.Id);
                cmd.Parameters.AddWithValue("@Nombre", obj.Nombre);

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

        public bool EliminarTipoDocumento(TipoDocumentoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarTipoDocumento";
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
        public int MostrarCodigoTipoDocumento()
        {
            //declaramos una funcion para el codigo
            int docus = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoTipoDocumento";
                cmd.Connection = objconexion.Conectar();
                object res = cmd.ExecuteScalar();
                if (res != null)
                {
                    docus = (int)res;
                }
                return docus;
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