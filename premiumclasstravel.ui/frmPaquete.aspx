<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmPaquete.aspx.cs" Inherits="premiumclasstravel.ui.frmPaquete" ValidateRequest="false"%>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Paquetes Turísticos</title>
    <meta charset="utf-8" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            background: linear-gradient(to right, #f0f9ff, #ffffff);
            font-family: 'Segoe UI', sans-serif;
        }
        .form-section {
            max-width: 950px;
            margin: 40px auto;
            background-color: #fff;
            padding: 30px;
            border-radius: 10px;
            box-shadow: 0 10px 20px rgba(0,0,0,0.1);
        }
        .form-control, .form-select {
            margin-bottom: 15px;
        }
        .btn-group .btn {
            margin-right: 8px;
        }
        .table-hover tbody tr:hover {
            background-color: #f0f0f0;
            cursor: pointer;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-section">
            <h2 class="text-center mb-4">🌍 Gestión de Paquetes Turísticos</h2>

            <asp:TextBox ID="txtCod" runat="server" CssClass="form-control" ReadOnly="true" placeholder="Código" />
            <asp:TextBox ID="txtNombres" runat="server" CssClass="form-control" placeholder="Nombre del Paquete" />
            <asp:DropDownList ID="cboDestino" runat="server" CssClass="form-select" />
            <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control" placeholder="Precio" />
            <asp:TextBox ID="txtCupos" runat="server" CssClass="form-control" placeholder="Cupos disponibles" />

            <div class="btn-group mb-4">
                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="btn btn-primary" OnClick="btnNuevo_Click" />
                <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />
                <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="btn btn-warning" OnClick="btnActualizar_Click" />
                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger" OnClick="btnEliminar_Click" />
                    <asp:Button ID="btnVolver" runat="server" Text="Volver al Menú Principal" CssClass="btn btn-secondary" OnClick="btnVolver_Click" />

            </div>

            <asp:GridView ID="dgvPaquete" runat="server" AutoGenerateColumns="False"
                CssClass="table table-bordered table-hover" OnSelectedIndexChanged="dgvPaquete_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="Código" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre del Paquete" />
                    <asp:BoundField DataField="Pais" HeaderText="País" />
                    <asp:BoundField DataField="Ciudad" HeaderText="Ciudad" />
                    <asp:BoundField DataField="Precio" HeaderText="Precio" DataFormatString="{0:C}" />
                    <asp:BoundField DataField="Cupos" HeaderText="Cupos" />
                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                </Columns>
            </asp:GridView>

            <asp:Label ID="lblMensaje" runat="server" CssClass="text-success mt-3 d-block" />
        </div>
    </form>
</body>
</html>