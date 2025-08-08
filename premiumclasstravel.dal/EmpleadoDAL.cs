using premiumclasstravel.bo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace premiumclasstravel.dal
{
    public class EmpleadoDAL
    {

        private ConexionDAL objconexion = new ConexionDAL();
        private SqlCommand cmd;
        private SqlDataReader dr;
        int res = 0;


        public List<EmpleadoBO> MostrarEmpleado()
        {
            List<EmpleadoBO> empleados = new List<EmpleadoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarEmpleado";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    EmpleadoBO obj = new EmpleadoBO();
                    obj.codigo = Convert.ToInt32(dr["ID_Empleado"].ToString());
                    obj.nombres = dr["Nombre"].ToString();
                    obj.rol = dr["Rol"].ToString();
                    obj.apellidos = dr["Apellidos"].ToString();
                    obj.usuario = dr["Usuario"].ToString();
                    obj.clave = dr["Clave"].ToString();

                    empleados.Add(obj);
                }
                return empleados;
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


        public List<EmpleadoBO> MostrarEmpleadoTodo()
        {
            List<EmpleadoBO> empleados = new List<EmpleadoBO>();
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_MostrarEmpleadoTodo";
                cmd.Connection = objconexion.Conectar();
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    EmpleadoBO obj = new EmpleadoBO();
                    obj.codigo = Convert.ToInt32(dr["ID_Empleado"].ToString());
                    obj.nombres = dr["Nombre"].ToString();
                    obj.rol = dr["Rol"].ToString();
                    obj.apellidos = dr["Apellidos"].ToString();
                    obj.usuario = dr["Usuario"].ToString();
                    obj.clave = dr["Clave"].ToString();


                    empleados.Add(obj);
                }
                return empleados;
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


        public bool RegistrarEmpleado(EmpleadoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_RegistrarEmpleado";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@Rol", obj.rol);
                cmd.Parameters.AddWithValue("@Nombre", obj.nombres);
                cmd.Parameters.AddWithValue("@Apellidos", obj.apellidos);
                cmd.Parameters.AddWithValue("@Usuario", obj.nombres);
                cmd.Parameters.AddWithValue("@Clave", obj.clave);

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
        public bool ActualizarEmpleado(EmpleadoBO obj)
        {
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ActualizarEmpleado";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@ID", obj.codigo);
                cmd.Parameters.AddWithValue("@Rol", obj.rol);
                cmd.Parameters.AddWithValue("@Nombre", obj.nombres);
                cmd.Parameters.AddWithValue("@Apellidos", obj.apellidos);
                cmd.Parameters.AddWithValue("@Usuario", obj.usuario);
                cmd.Parameters.AddWithValue("@Clave", obj.clave);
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
        public bool EliminarEmpleado(EmpleadoBO obj)
        {

            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_EliminarEmpleado";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@ID", obj.codigo);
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


        public bool ValidarEmpleado(EmpleadoBO obj)
        {
            bool res = false;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_ValidarEmpleado";
                cmd.Connection = objconexion.Conectar();
                cmd.Parameters.AddWithValue("@Usuario", obj.usuario);
                cmd.Parameters.AddWithValue("@Clave", obj.clave);
                dr = cmd.ExecuteReader();
                if (dr.HasRows)
                {
                    res = true;
                }
                else
                {
                    res = false;
                }
                return res;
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
        public int MostrarCodigoEmpleado()
        {
            //declaramos una funcion para el codigo
            int empleados = 0;
            try
            {
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "SP_CodigoEmpleado";
                cmd.Connection = objconexion.Conectar();
                object res = cmd.ExecuteScalar();
                if (res != null)
                {
                    empleados = (int)res;
                }
                return empleados;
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

