<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmEmpleado.aspx.cs" Inherits="premiumclasstravel.ui.frmEmpleado" ValidateRequest="false"%>


<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Empleados</title>
    <meta charset="utf-8" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            background: linear-gradient(to right, #d9e4f5, #ffffff);
        }
        .container-main {
            max-width: 850px;
            margin-top: 40px;
        }
        .form-control {
            margin-bottom: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container container-main">
            <h2 class="text-center mb-4">👩‍💼 Gestión de Empleados</h2>

            <asp:TextBox ID="txtCod" runat="server" CssClass="form-control" placeholder="Código" ReadOnly="true" />
            <asp:TextBox ID="txtRol" runat="server" CssClass="form-control" placeholder="Rol" />
            <asp:TextBox ID="txtNombres" runat="server" CssClass="form-control" placeholder="Nombres" />
            <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control" placeholder="Apellidos" />
            <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" placeholder="Usuario" />
            <asp:TextBox ID="txtClave" runat="server" CssClass="form-control" placeholder="Clave" TextMode="Password" />

            <div class="btn-group mb-3">
                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="btn btn-primary" OnClick="btnNuevo_Click" />
                <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />
                <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="btn btn-warning" OnClick="btnActualizar_Click" />
                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger" OnClick="btnEliminar_Click" />
                    <asp:Button ID="btnVolver" runat="server" Text="Volver al Menú Principal" CssClass="btn btn-secondary" OnClick="btnVolver_Click" />

            </div>

            <asp:GridView ID="gvEmpleado" runat="server" CssClass="table table-hover table-bordered"
                AutoGenerateColumns="False" OnSelectedIndexChanged="gvEmpleado_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField DataField="Codigo" HeaderText="Código" />
                    <asp:BoundField DataField="Rol" HeaderText="Rol" />
                    <asp:BoundField DataField="Nombres" HeaderText="Nombres" />
                    <asp:BoundField DataField="Apellidos" HeaderText="Apellidos" />
                    <asp:BoundField DataField="Usuario" HeaderText="Usuario" />
                    <asp:BoundField DataField="Clave" HeaderText="Clave" />
                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                </Columns>
            </asp:GridView>

            <asp:Label ID="lblMensaje" runat="server" CssClass="text-success mt-3 d-block" />
        </div>
    </form>
</body>
</html>