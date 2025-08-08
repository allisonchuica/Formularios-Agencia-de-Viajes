using System;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using premiumclasstravel.bal;
using premiumclasstravel.bo;

namespace premiumclasstravel.ui
{
    public partial class frmCliente : System.Web.UI.Page
    {
        private ClienteBAL bal = new ClienteBAL();
        private TipoDocumentoBAL baltpd = new TipoDocumentoBAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtCod.ReadOnly = true;
                CargarClientes();
                CargarCombos();
                Bloquear();
            }
        }

        private void CargarClientes()
        {
            var clientes = bal.MostrarCliente().Select(c => new
            {
                c.Id,
                c.Nombres,
                c.Apellidos,
                c.Nro,
                TipoDocumento = c.TipoDocumento.Nombre,
                c.Telefono,
                c.Email,
            }).ToList();

            dgvCliente.DataSource = clientes;
            dgvCliente.DataBind();
        }

        private void CargarCombos()
        {
            var tipos = baltpd.MostrarTipoDocumento();
            tipos.Insert(0, new TipoDocumentoBO { Id = 0, Nombre = "Seleccione un tipo de documento" });

            cboDocu.DataSource = tipos;
            cboDocu.DataTextField = "Nombre";
            cboDocu.DataValueField = "Id";
            cboDocu.DataBind();
        }

        private void Bloquear()
        {
            txtNombres.Enabled = false;
            txtApellidos.Enabled = false;
            cboDocu.Enabled = false;
            txtNro.Enabled = false;
            txtTelefono.Enabled = false;
            txtEmail.Enabled = false;
            btnRegistrar.Enabled = false;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void Desbloquear()
        {
            txtNombres.Enabled = true;
            txtApellidos.Enabled = true;
            cboDocu.Enabled = true;
            txtNro.Enabled = true;
            txtTelefono.Enabled = true;
            txtEmail.Enabled = true;
            btnRegistrar.Enabled = true;
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Desbloquear();
            txtCod.Text = bal.MostrarCodigoCliente().ToString();
            btnNuevo.Enabled = false;
            lblMensaje.Text = "Formulario preparado para ingreso.";

        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            ClienteBO obj = new ClienteBO
            {
                Nombres = txtNombres.Text,
                Apellidos = txtApellidos.Text,
                Nro = txtNro.Text,
                Telefono = txtTelefono.Text,
                Email = txtEmail.Text,
                TipoDocumento = new TipoDocumentoBO { Id = Convert.ToInt32(cboDocu.SelectedValue) }
            };

            bool res = bal.RegistrarCliente(obj);
            if (res)
            {
                lblMensaje.Text = res ? "Cliente registrado exitosamente." : "Error al registrar cliente.";
                CargarClientes();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("frmMenuPrincipal.aspx");
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ClienteBO obj = new ClienteBO
            {
                Id = Convert.ToInt32(txtCod.Text),
                Nombres = txtNombres.Text,
                Apellidos = txtApellidos.Text,
                Nro = txtNro.Text,
                Telefono = txtTelefono.Text,
                Email = txtEmail.Text,
                TipoDocumento = new TipoDocumentoBO { Id = Convert.ToInt32(cboDocu.SelectedValue) }
            };

            bool res = bal.ActualizarCliente(obj); // <-- AQUÍ se guarda el resultado

            lblMensaje.Text = res ? "Cliente actualizado correctamente." : "Error al actualizar cliente.";

            if (res)
            {
                CargarClientes();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            ClienteBO obj = new ClienteBO { Id = Convert.ToInt32(txtCod.Text) };
            bool res = bal.EliminarCliente(obj); // Guardamos el resultado

            lblMensaje.Text = res ? "Cliente eliminado." : "No se pudo eliminar.";

            if (res)
            {
                CargarClientes();
                Limpiar();
                Bloquear();
                btnNuevo.Enabled = true;
            }
        }

        protected void dgvCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow fila = dgvCliente.SelectedRow;

            // ID desde DataKeyNames
            txtCod.Text = dgvCliente.DataKeys[fila.RowIndex].Value.ToString();

            // Campos usando índices correctos (desplazado por botón "Seleccionar")
            txtNombres.Text = fila.Cells[1].Text.Trim();
            txtApellidos.Text = fila.Cells[2].Text.Trim();
            string tipoDoc = fila.Cells[3].Text.Trim();
            txtNro.Text = fila.Cells[4].Text.Trim();
            txtTelefono.Text = fila.Cells[5].Text.Trim();
            txtEmail.Text = fila.Cells[6].Text.Trim();

            // Selección del tipo de documento
            var tipos = baltpd.MostrarTipoDocumento();
            var encontrado = tipos.FirstOrDefault(t => t.Nombre == tipoDoc);
            cboDocu.SelectedValue = encontrado?.Id.ToString();

            Desbloquear();
            btnRegistrar.Enabled = false;
        }

        private void Limpiar()
        {
            txtCod.Text = "";
            txtNombres.Text = "";
            txtApellidos.Text = "";
            txtNro.Text = "";
            txtTelefono.Text = "";
            txtEmail.Text = "";
            cboDocu.SelectedIndex = 0;
        }
    }
}