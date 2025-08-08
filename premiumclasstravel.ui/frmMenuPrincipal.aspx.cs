
using premiumclasstravel.bal;
using premiumclasstravel.bo;
using System;
using System.Web.UI;

namespace premiumclasstravel.ui
{
    public partial class frmMenuPrincipal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblMensaje.Text = "Seleccione una opción del menú lateral.";
            }
        }

        protected void lnkCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("frmIngreso.aspx");
        }

        protected void lnkSalir_Click(object sender, EventArgs e)
        {
            Response.Write("<script>if(confirm('¿Quieres cerrar el sistema?')) { window.close(); }</script>");
        }

        protected void lnkTipoDocumento_Click(object sender, EventArgs e) => Response.Redirect("frmTipoDocumento.aspx");
        protected void lnkDestino_Click(object sender, EventArgs e) => Response.Redirect("frmDestino.aspx");
        protected void lnkPaquetes_Click(object sender, EventArgs e) => Response.Redirect("frmPaquete.aspx");
        protected void lnkCliente_Click(object sender, EventArgs e) => Response.Redirect("frmCliente.aspx");
        protected void lnkReservas_Click(object sender, EventArgs e) => Response.Redirect("frmReservas.aspx");
        protected void lnkEmpleado_Click(object sender, EventArgs e) => Response.Redirect("frmEmpleado.aspx");
    }
}