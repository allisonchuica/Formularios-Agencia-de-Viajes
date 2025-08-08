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
    public partial class frmEmpleado : System.Web.UI.Page
    {
        private static EmpleadoBAL bal = new EmpleadoBAL();
        private static EmpleadoBO obj = new EmpleadoBO();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bloquear();
                CargarEmpleados();
            }
        }

        private void Bloquear()
        {
            txtCod.Enabled = false;
            txtRol.Enabled = false;
            txtNombres.Enabled = false;
            txtApellidos.Enabled = false;
            txtUsuario.Enabled = false;
            txtClave.Enabled = false;

            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void Desbloquear()
        {
            txtRol.Enabled = true;
            txtNombres.Enabled = true;
            txtApellidos.Enabled = true;
            txtUsuario.Enabled = true;
            txtClave.Enabled = true;

            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        private void Limpiar()
        {
            txtCod.Text = "";
            txtRol.Text = "";
            txtNombres.Text = "";
            txtApellidos.Text = "";
            txtUsuario.Text = "";
            txtClave.Text = "";
        }

        private void CargarEmpleados()
        {
            var empleados = bal.MostrarEmpleado().Select(e => new
            {
                e.codigo,
                e.rol,
                e.nombres,
                e.apellidos,
                e.usuario,
                e.clave
            }).ToList();

            gvEmpleado.DataSource = empleados;
            gvEmpleado.DataBind();
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Desbloquear();
            btnNuevo.Enabled = false;
            txtCod.Text = bal.MostrarCodigoEmpleado().ToString();
            lblMensaje.Text = "Formulario preparado para ingreso.";
        }
        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("frmMenuPrincipal.aspx");
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRol.Text) ||
                string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtClave.Text))
            {
                // Mostrar mensaje de validación
                return;
            }

            obj.rol = txtRol.Text;
            obj.nombres = txtNombres.Text;
            obj.apellidos = txtApellidos.Text;
            obj.usuario = txtUsuario.Text;
            obj.clave = txtClave.Text;

            bool res = bal.RegistrarEmpleado(obj);
            if (res)
            {
                lblMensaje.Text = res ? "Empleado registrado exitosamente." : "Error al registrar empleado.";
                CargarEmpleados();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRol.Text) ||
                string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtClave.Text))
            {
                // Mostrar mensaje de validación
                return;
            }

            obj.codigo = int.Parse(txtCod.Text);
            obj.rol = txtRol.Text;
            obj.nombres = txtNombres.Text;
            obj.apellidos = txtApellidos.Text;
            obj.usuario = txtUsuario.Text;
            obj.clave = txtClave.Text;

            bool res = bal.ActualizarEmpleado(obj);
            if (res)
            {
                lblMensaje.Text = res ? "Empleado actualizado correctamente." : "Error al actualizar empleado.";
                CargarEmpleados();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            obj.codigo = int.Parse(txtCod.Text);

            bool res = bal.EliminarEmpleado(obj);
            if (res)
            {
                lblMensaje.Text = res ? "Empleado eliminado." : "No se pudo eliminar.";

                CargarEmpleados();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }

        protected void gvEmpleado_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = gvEmpleado.SelectedRow;

            txtCod.Text = fila.Cells[0].Text;
            txtRol.Text = fila.Cells[1].Text;
            txtNombres.Text = fila.Cells[2].Text;
            txtApellidos.Text = fila.Cells[3].Text;
            txtUsuario.Text = fila.Cells[4].Text;
            txtClave.Text = fila.Cells[5].Text;

            Desbloquear();
            btnNuevo.Enabled = false;
            btnRegistrar.Enabled = false;
        }
    }
}