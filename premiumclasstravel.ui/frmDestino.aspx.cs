using System;
using System.Web;
using System.Web.UI.WebControls;
using premiumclasstravel.bal;
using premiumclasstravel.bo;

namespace premiumclasstravel.ui
{
    public partial class frmDestino : System.Web.UI.Page
    {
        private DestinoBAL bal = new DestinoBAL();
        private DestinoBO obj = new DestinoBO();
        private int filaSeleccionada = -1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bloquear();
                CargarDestino();
            }
        }
        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("frmMenuPrincipal.aspx");
        }


        private void CargarDestino()
        {
            gvDestino.DataSource = bal.MostrarDestino();
            gvDestino.DataBind();
        }

        private void Bloquear()
        {
            txtPais.Enabled = false;
            txtCiudad.Enabled = false;
            txtDescripcion.Enabled = false;
            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void Desbloquear()
        {
            txtPais.Enabled = true;
            txtCiudad.Enabled = true;
            txtDescripcion.Enabled = true;
            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Desbloquear();
            txtCod.Text = bal.MostrarCodigoDestino().ToString();
            lblMensaje.Text = "Formulario preparado para ingreso.";
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            obj.Pais = HtmlDecode(txtPais.Text);
            obj.Ciudad = HtmlDecode(txtCiudad.Text);
            obj.Descripcion = HtmlDecode(txtDescripcion.Text);

            bool res = bal.RegistrarDestino(obj);
            lblMensaje.Text = res ? "Destino registrado exitosamente." : "Error al registrar destino.";

            CargarDestino();
            Bloquear();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            obj.Id = Convert.ToInt32(txtCod.Text);
            obj.Pais = HtmlDecode(txtPais.Text);
            obj.Ciudad = HtmlDecode(txtCiudad.Text);
            obj.Descripcion = HtmlDecode(txtDescripcion.Text);

            bool res = bal.ActualizarDestino(obj);
            lblMensaje.Text = res ? "Destino actualizado correctamente." : "Error al actualizar destino.";

            CargarDestino();
            Bloquear();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            obj.Id = Convert.ToInt32(txtCod.Text);
            bool res = bal.EliminarDestino(obj);
            lblMensaje.Text = res ? "Destino eliminado." : "No se pudo eliminar.";

            CargarDestino();
            Bloquear();
        }

        protected void gvDestino_SelectedIndexChanged(object sender, EventArgs e)
        {
            filaSeleccionada = gvDestino.SelectedIndex;
            Desbloquear();
            btnRegistrar.Enabled = false;

            var row = gvDestino.SelectedRow;
            txtCod.Text = row.Cells[0].Text;
            txtPais.Text = HtmlDecode(row.Cells[1].Text);
            txtCiudad.Text = HtmlDecode(row.Cells[2].Text);
            txtDescripcion.Text = HtmlDecode(row.Cells[3].Text);
        }
        protected void gvDestino_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && e.Row.RowIndex == filaSeleccionada)
            {
                e.Row.CssClass = "selected-row";
            }
        }
        protected void gvDestino_RowCreated(object sender, GridViewRowEventArgs e)
        {
            // Esto asegura que el estado visual se mantenga
            if (e.Row.RowType == DataControlRowType.DataRow && e.Row.RowIndex == filaSeleccionada)
            {
                e.Row.CssClass = "selected-row";
            }
        }

        private string HtmlDecode(string texto)
        {
            return HttpUtility.HtmlDecode(texto.Trim());
        }
    }
}