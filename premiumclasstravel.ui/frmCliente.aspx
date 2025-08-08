<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmCliente.aspx.cs" Inherits="premiumclasstravel.ui.frmCliente"  ValidateRequest="false"%>


<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Clientes</title>
    <meta charset="utf-8" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            background: linear-gradient(to right, #e9f7fe, #ffffff);
            font-family: 'Segoe UI', sans-serif;
        }
        .form-section {
            max-width: 850px;
            margin: 40px auto;
            background-color: #fff;
            padding: 30px;
            border-radius: 10px;
            box-shadow: 0 8px 24px rgba(0, 0, 0, 0.1);
        }
        .form-control, .form-select {
            margin-bottom: 15px;
        }
        .btn-group .btn {
            margin-right: 8px;
        }
        .table-hover tbody tr:hover {
            background-color: #f1f1f1;
            cursor: pointer;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-section">
            <h2 class="text-center mb-4">👥 Gestión de Clientes</h2>

            <asp:TextBox ID="txtCod" runat="server" CssClass="form-control" ReadOnly="true" placeholder="Código" />
            <asp:TextBox ID="txtNombres" runat="server" CssClass="form-control" placeholder="Nombres" />
            <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control" placeholder="Apellidos" />
            <asp:DropDownList ID="cboDocu" runat="server" CssClass="form-select" />
            <asp:TextBox ID="txtNro" runat="server" CssClass="form-control" placeholder="Nro Documento" />
            <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" placeholder="Teléfono" />
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Correo Electrónico" />

            <div class="btn-group mb-4">
                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="btn btn-primary" OnClick="btnNuevo_Click" />
                <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />
                <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="btn btn-warning" OnClick="btnActualizar_Click" />
                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger" OnClick="btnEliminar_Click" />
                    <asp:Button ID="btnVolver" runat="server" Text="Volver al Menú Principal" CssClass="btn btn-secondary" OnClick="btnVolver_Click" />

            </div>

            <asp:GridView ID="dgvCliente" runat="server" AutoGenerateColumns="False" CssClass="table table-hover table-bordered"
    OnSelectedIndexChanged="dgvCliente_SelectedIndexChanged" DataKeyNames="Id">

                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="Código" />
                    <asp:BoundField DataField="Nombres" HeaderText="Nombres" />
                    <asp:BoundField DataField="Apellidos" HeaderText="Apellidos" />
                    <asp:BoundField DataField="TipoDocumento" HeaderText="Tipo Documento" />
                    <asp:BoundField DataField="Nro" HeaderText="Nro Documento" />
                    <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                    <asp:BoundField DataField="Email" HeaderText="Correo" />
                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                </Columns>
            </asp:GridView>
            <asp:Label ID="lblMensaje" runat="server" CssClass="text-success mt-3 d-block" />
        </div>
    </form>
</body>
</html>