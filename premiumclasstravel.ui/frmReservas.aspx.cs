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
    public partial class frmReservas : System.Web.UI.Page
    {
        private static ReservaBAL bal = new ReservaBAL();
        private static ClienteBAL balc = new ClienteBAL();
        private static EstadoReservaBAL bale = new EstadoReservaBAL();
        private static PaqueteBAL balp = new PaqueteBAL();
        private static ReservaBO obj = new ReservaBO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bloquear();
                CargarCombos();
                CargarReservas();
            }
        }

        private void Bloquear()
        {
            txtCod.Enabled = false;
            ddlCliente.Enabled = false;
            ddlEstado.Enabled = false;
            ddlPaquete.Enabled = false;
            txtCantidad.Enabled = false;
            txtTotal.Enabled = false;

            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void Desbloquear()
        {
            ddlCliente.Enabled = true;
            ddlEstado.Enabled = true;
            ddlPaquete.Enabled = true;
            txtCantidad.Enabled = true;

            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void Limpiar()
        {
            txtCod.Text = "";
            ddlCliente.SelectedIndex = 0;
            ddlEstado.SelectedIndex = 0;
            ddlPaquete.SelectedIndex = 0;
            txtCantidad.Text = "1";
            txtTotal.Text = "";
        }

        private void CargarCombos()
        {
            ddlCliente.DataSource = balc.MostrarCliente();
            ddlCliente.DataTextField = "NombresApellidos";
            ddlCliente.DataValueField = "Id";
            ddlCliente.DataBind();
            ddlCliente.Items.Insert(0, new ListItem("Seleccionar cliente", "0"));

            ddlEstado.DataSource = bale.MostrarEstadoReserva();
            ddlEstado.DataTextField = "Nombre_Estado";
            ddlEstado.DataValueField = "Id";
            ddlEstado.DataBind();
            ddlEstado.Items.Insert(0, new ListItem("Seleccionar estado", "0"));

            ddlPaquete.DataSource = balp.MostrarPaquete();
            ddlPaquete.DataTextField = "Nombre";
            ddlPaquete.DataValueField = "Id";
            ddlPaquete.DataBind();
            ddlPaquete.Items.Insert(0, new ListItem("Seleccionar paquete", "0"));
        }

        private void CargarReservas()
        {
            var reservas = bal.MostrarReserva().Select(r => new
            {
                r.Id,
                Cliente = r.Cliente.Nombres + " " + r.Cliente.Apellidos,
                ClienteId = r.Cliente.Id,
                Paquete = r.Paquete.Nombre,
                PaqueteId = r.Paquete.Id,
                r.CantidadPersonas,
                r.FechaReserva,
                Estado = r.Estado.Nombre_Estado,
                EstadoId = r.Estado.Id,
                r.TotalPagar
            }).ToList();

            gvReserva.DataSource = reservas;
            gvReserva.DataBind();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Desbloquear();
            btnNuevo.Enabled = false;
            txtCod.Text = bal.MostrarCodigoReserva().ToString();
            lblMensaje.Text = "Formulario preparado para ingreso.";
        }
        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("frmMenuPrincipal.aspx");
        }
        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            obj.Id = int.Parse(txtCod.Text);
            obj.FechaReserva = DateTime.Now;
            obj.CantidadPersonas = int.Parse(txtCantidad.Text);
            obj.TotalPagar = decimal.Parse(txtTotal.Text);

            obj.Cliente = new ClienteBO { Id = int.Parse(ddlCliente.SelectedValue) };
            obj.Estado = new EstadoReservaBO { Id = int.Parse(ddlEstado.SelectedValue) };
            obj.Paquete = new PaqueteBO { Id = int.Parse(ddlPaquete.SelectedValue) };

            bool res = bal.RegistrarReserva(obj);
            if (res)
            {
                lblMensaje.Text = res ? "Reserva registrada exitosamente." : "Error al registrar reserva.";
                CargarReservas();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            obj.Id = int.Parse(txtCod.Text);
            obj.FechaReserva = DateTime.Now;
            obj.CantidadPersonas = int.Parse(txtCantidad.Text);
            obj.TotalPagar = decimal.Parse(txtTotal.Text);

            obj.Cliente = new ClienteBO { Id = int.Parse(ddlCliente.SelectedValue) };
            obj.Estado = new EstadoReservaBO { Id = int.Parse(ddlEstado.SelectedValue) };
            obj.Paquete = new PaqueteBO { Id = int.Parse(ddlPaquete.SelectedValue) };

            bool res = bal.ActualizarReserva(obj);
            if (res)
            {
                lblMensaje.Text = res ? "Reserva actualizado correctamente." : "Error al actualizar reserva.";
                CargarReservas();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            obj.Id = int.Parse(txtCod.Text);
            bool res = bal.EliminarReserva(obj);
            if (res)
            {
                lblMensaje.Text = res ? "Reserva eliminada." : "No se pudo eliminar.";

                CargarReservas();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }

        protected void gvReserva_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvReserva.SelectedRow;
            int index = fila.RowIndex;
            string id = gvReserva.DataKeys[index]["Id"].ToString();
            string clienteId = gvReserva.DataKeys[index]["ClienteId"].ToString();
            string paqueteId = gvReserva.DataKeys[index]["PaqueteId"].ToString();
            string estadoId = gvReserva.DataKeys[index]["EstadoId"].ToString();

 
            txtCod.Text = id;

            // Asegurarse que los combos estén cargados antes de asignar valor
            CargarCombos();

            // Pintar valores seleccionados en combos
            ddlCliente.SelectedValue = clienteId;
            ddlPaquete.SelectedValue = paqueteId;
            ddlEstado.SelectedValue = estadoId;

            // Otros campos
            txtCantidad.Text = fila.Cells[3].Text;
            txtTotal.Text = fila.Cells[6].Text.Replace("S/", "").Replace("$", "").Trim();

            // Habilitar botones y campos
            Desbloquear();
            btnRegistrar.Enabled = false;
            btnNuevo.Enabled = false;
        }

        protected void ddlPaquete_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        protected void txtCantidad_TextChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void CalcularTotal()
        {
            int cantidad = int.TryParse(txtCantidad.Text, out var c) ? c : 0;
            var idPaquete = int.Parse(ddlPaquete.SelectedValue);
            var paquete = balp.MostrarPaquete().FirstOrDefault(p => p.Id == idPaquete);
            decimal precio = paquete?.Precio ?? 0;
            txtTotal.Text = (cantidad * precio).ToString("F2");
        }
    }
}