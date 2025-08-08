using premiumclasstravel.bal;
using premiumclasstravel.bo;
using System;
using System.Web.UI;

namespace premiumclasstravel.ui
{
    public partial class frmIngreso : System.Web.UI.Page
    {
        EmpleadoBAL bal = new EmpleadoBAL();
        EmpleadoBO obj = new EmpleadoBO();
        string usu = "", cla = "";
        bool res = false;

        protected void Page_Load(object sender, EventArgs e)
        {


        }
        private void Limpiar()
        {
            txtUsuario.Text = "";
            txtClave.Text = "";
            txtUsuario.Focus();
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            //validando
            if (txtUsuario.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Ingreso al sistema", "alert('Ingrese el nombre de usuario');", true);
                txtUsuario.Focus();
            }
            else if (txtClave.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Ingreso al sistema", "alert('Ingrese la clave');", true);
                txtClave.Focus();
            }
            else
            {
                //captudando valores
                usu = txtUsuario.Text;
                cla = txtClave.Text;
                //enviamos los objetos a la clase
                obj.usuario = usu;
                obj.clave = cla;
                //validamos
                res = bal.ValidarEmpleado(obj);
                if (res == true)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Ingreso al sistema", "alert('Bienvenidos al sistema');", true);
                    Response.Redirect("frmMenuPrincipal.aspx");
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Ingreso al sistema", "alert('Usuario o Clave incorrecta');", true);

                    Limpiar();
                }
            }


        }



    }
}