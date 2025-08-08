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
    public partial class frmPaquete : System.Web.UI.Page
    {
        private PaqueteBAL bal = new PaqueteBAL();
        private DestinoBAL baltpd = new DestinoBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtCod.ReadOnly = true;
                CargarPaquetes();
                CargarCombos();
                Bloquear();
            }
        }

        private void Bloquear()
        {
            txtNombres.Enabled = false;
            cboDestino.Enabled = false;
            txtPrecio.Enabled = false;
            txtCupos.Enabled = false;
            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void Desbloquear()
        {
            txtNombres.Enabled = true;
            cboDestino.Enabled = true;
            txtPrecio.Enabled = true;
            txtCupos.Enabled = true;
            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void Limpiar()
        {
            txtCod.Text = "";
            txtNombres.Text = "";
            txtPrecio.Text = "";
            txtCupos.Text = "";
            cboDestino.SelectedIndex = 0;
        }

        private void CargarPaquetes()
        {
            var paquetes = bal.MostrarPaquete().Select(p => new
            {
                p.Id,
                p.Nombre,
                Pais = p.Destino.Pais,
                Ciudad = p.Destino.Ciudad,
                p.Precio,
                p.Cupos
            }).ToList();

            dgvPaquete.DataSource = paquetes;
            dgvPaquete.DataBind();
        }
        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("frmMenuPrincipal.aspx");
        }

        private void CargarCombos()
        {
            var destinos = baltpd.MostrarDestino();
            destinos.Insert(0, new DestinoBO { Id = 0, Pais = "Seleccione un destino", Ciudad = "…" });

            cboDestino.DataSource = destinos;
            cboDestino.DataTextField = "PaisCiudad";
            cboDestino.DataValueField = "Id";
            cboDestino.DataBind();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Desbloquear();
            txtCod.Text = bal.MostrarCodigoPaquete().ToString();
            btnNuevo.Enabled = false;
            lblMensaje.Text = "Formulario preparado para ingreso.";

        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            var obj = new PaqueteBO
            {
                Nombre = txtNombres.Text.Trim(),
                Precio = Convert.ToDecimal(txtPrecio.Text),
                Cupos = Convert.ToInt32(txtCupos.Text),
                Destino = new DestinoBO { Id = Convert.ToInt32(cboDestino.SelectedValue) }
            };

            bool res = bal.RegistrarPaquete(obj); // <-- corregido el nombre del método y se guarda el resultado

            lblMensaje.Text = res ? "Paquete registrado exitosamente." : "Error al registrar paquete.";

            if (res)
            {
                CargarPaquetes();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }


        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            var obj = new PaqueteBO
            {
                Id = Convert.ToInt32(txtCod.Text),
                Nombre = txtNombres.Text.Trim(),
                Precio = Convert.ToDecimal(txtPrecio.Text),
                Cupos = Convert.ToInt32(txtCupos.Text),
                Destino = new DestinoBO { Id = Convert.ToInt32(cboDestino.SelectedValue) }
            };

            bool res = bal.ActualizarPaquete(obj); // <-- aquí se guarda el resultado

            lblMensaje.Text = res ? "Paquete actualizado correctamente." : "Error al actualizar paquete.";

            if (res)
            {
                CargarPaquetes();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }


        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            var obj = new PaqueteBO { Id = Convert.ToInt32(txtCod.Text) };
            bool res = bal.EliminarPaquete(obj);

            lblMensaje.Text = res ? "Paquete eliminado correctamente." : "No se pudo eliminar el paquete.";

            if (res)
            {
                CargarPaquetes();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }


        protected void dgvPaquete_SelectedIndexChanged(object sender, EventArgs e)
        {
            var fila = dgvPaquete.SelectedRow;

            txtCod.Text = fila.Cells[0].Text;
            txtNombres.Text = fila.Cells[1].Text;
            string pais = fila.Cells[2].Text;
            string ciudad = fila.Cells[3].Text;
            txtPrecio.Text = fila.Cells[4].Text.Replace("S/", "").Trim(); // opcional: limpiar símbolo si estás usando formato moneda
            txtCupos.Text = fila.Cells[5].Text;

            var destinos = baltpd.MostrarDestino();
            var destino = destinos.FirstOrDefault(d => d.Pais == pais && d.Ciudad == ciudad);
            cboDestino.SelectedValue = destino != null ? destino.Id.ToString() : "0";

            Desbloquear();
            btnRegistrar.Enabled = false;
        }

    }
}