using premiumclasstravel.bal;
using premiumclasstravel.bo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace premiumclasstravel.ui
{
    public partial class frmTipoDocumento : System.Web.UI.Page
    {
        private static TipoDocumentoBAL bal = new TipoDocumentoBAL();
        private static TipoDocumentoBO obj = new TipoDocumentoBO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bloquear();
                CargarTipoDocumento();
            }
        }

        private void Bloquear()
        {
            txtCod.Enabled = false;
            txtNombre.Enabled = false;
            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void Desbloquear()
        {
            txtNombre.Enabled = true;
            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void Limpiar()
        {
            txtCod.Text = "";
            txtNombre.Text = "";
            txtNombre.Focus();
        }

        private void CargarTipoDocumento()
        {
            var tipos = bal.MostrarTipoDocumento().Select(d => new
            {
                d.Id,
                d.Nombre
            }).ToList();

            gvTipoDocumento.DataSource = tipos;
            gvTipoDocumento.DataBind();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Desbloquear();
            btnNuevo.Enabled = false;
            txtCod.Text = bal.MostrarCodigoTipoDocumento().ToString();
            lblMensaje.Text = "Formulario preparado para ingreso.";
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Ingrese el nombre del tipo de documento');", true);
                return;
            }

            obj.Nombre = txtNombre.Text;

            bool res = bal.RegistrarTipoDocumento(obj);
            if (res)
            {
                lblMensaje.Text = res ? "Tipo Documento  registrado exitosamente." : "Error al registrar tipo documento.";
                CargarTipoDocumento();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            obj.Id = int.Parse(txtCod.Text);
            obj.Nombre = txtNombre.Text;

            bool res = bal.ActualizarTipoDocumento(obj);
            if (res)
            {
                lblMensaje.Text = res ? "Tipo Documento  actualizado correctamente." : "Error al actualizar tipo documento.";
                CargarTipoDocumento();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            obj.Id = int.Parse(txtCod.Text);
            bool res = bal.EliminarTipoDocumento(obj);
            if (res)
            {
                lblMensaje.Text = res ? "Tipo Documento eliminado." : "No se pudo eliminar.";
                CargarTipoDocumento();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }
        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("frmMenuPrincipal.aspx");
        }


        protected void gvTipoDocumento_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvTipoDocumento.SelectedRow;

            txtCod.Text = fila.Cells[0].Text;      // Código
            txtNombre.Text = fila.Cells[1].Text;   // Nombre

            Desbloquear();
            btnRegistrar.Enabled = false;
            btnNuevo.Enabled = false;
        }

    }
}