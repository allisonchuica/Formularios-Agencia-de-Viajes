using premiumclasstravel.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace premiumclasstravel.dal
{
    public class ClienteDAL
    {
        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        int res = 0;

        //funcion para mostrar los platos
        public List<ClienteBO> MostrarCliente()
        {
            List<ClienteBO> clientes = new List<ClienteBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarCliente";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ClienteBO obj = new ClienteBO();
                    TipoDocumentoBO objtpd = new TipoDocumentoBO();
                    obj.Id = Convert.ToInt32(dr["ID_Cliente"].ToString());
                    obj.Nombres = dr["Nombres"].ToString();
                    obj.Apellidos = dr["Apellidos"].ToString();
                    obj.Nro = dr["Nro"].ToString();
                    obj.Telefono = dr["Telefono"].ToString();
                    obj.Email = dr["Email"].ToString();

                    objtpd.Nombre = dr["TipoDocumento"].ToString();
                    obj.TipoDocumento = objtpd;



                    clientes.Add(obj);
                }
                return clientes;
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


        public List<ClienteBO> MostrarClienteTodo()
        {
            List<ClienteBO> clientes = new List<ClienteBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarClienteTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    ClienteBO obj = new ClienteBO();
                    TipoDocumentoBO objtpd = new TipoDocumentoBO();
                    obj.Id = Convert.ToInt32(dr["ID_Cliente"].ToString());
                    obj.Nombres = dr["Nombres"].ToString();
                    obj.Apellidos = dr["Apellidos"].ToString();
                    obj.Nro = dr["Nro"].ToString();
                    obj.Telefono = dr["Telefono"].ToString();
                    obj.Email = dr["Email"].ToString();


                    objtpd.Nombre = dr["Nombre"].ToString();
                    obj.TipoDocumento = objtpd;



                    clientes.Add(obj);
                }
                return clientes;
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


        public bool RegistrarCliente(ClienteBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarCliente";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@Nombres", obj.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", obj.Apellidos);
                cmd.Parameters.AddWithValue("@Nro", obj.Nro);
                cmd.Parameters.AddWithValue("@Email", obj.Email);
                cmd.Parameters.AddWithValue("@Telefono", obj.Telefono);
                cmd.Parameters.AddWithValue("@ID_TipoDocumento", obj.TipoDocumento.Id);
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
        public bool ActualizarCliente(ClienteBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarCliente";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@ID", obj.Id);
                cmd.Parameters.AddWithValue("@Nombres", obj.Nombres);
                cmd.Parameters.AddWithValue("@Apellidos", obj.Apellidos);
                cmd.Parameters.AddWithValue("@Nro", obj.Nro);
                cmd.Parameters.AddWithValue("@Email", obj.Email);
                cmd.Parameters.AddWithValue("@Telefono", obj.Telefono);
                cmd.Parameters.AddWithValue("@ID_TipoDocumento", obj.TipoDocumento.Id);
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
        public bool EliminarCliente(ClienteBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarCliente";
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


        public int MostrarCodigoCliente()
        {
            //declaramos una funcion para el codigo
            int clientes = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoCliente";
                cmd.Connection = objconexion.Conectar();
                object res = cmd.ExecuteScalar();
                if (res != null)
                {
                    clientes = (int)res;
                }
                return clientes;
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