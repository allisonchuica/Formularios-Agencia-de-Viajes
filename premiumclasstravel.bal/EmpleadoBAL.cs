using premiumclasstravel.bo;
using premiumclasstravel.dal;
using System.Collections.Generic;

namespace premiumclasstravel.bal
{
    public class EmpleadoBAL
    {
        private EmpleadoDAL dal = new EmpleadoDAL();

        public List<EmpleadoBO> MostrarEmpleado()
        {
            return dal.MostrarEmpleado();
        }

        public List<EmpleadoBO> MostrarEmpleadoTodo()
        {
            return dal.MostrarEmpleadoTodo();
        }

        public bool RegistrarEmpleado(EmpleadoBO obj)
        {
            return dal.RegistrarEmpleado(obj);
        }

        public bool ActualizarEmpleado(EmpleadoBO obj)
        {
            return dal.ActualizarEmpleado(obj);
        }

        public bool EliminarEmpleado(EmpleadoBO obj)
        {
            return dal.EliminarEmpleado(obj);
        }

        public bool ValidarEmpleado(EmpleadoBO obj)
        {
            return dal.ValidarEmpleado(obj);
        }
        public int MostrarCodigoEmpleado()
        {
            return dal.MostrarCodigoEmpleado();
        }
    }
}
