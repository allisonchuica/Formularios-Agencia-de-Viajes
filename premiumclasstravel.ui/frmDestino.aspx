<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmDestino.aspx.cs" Inherits="premiumclasstravel.ui.frmDestino" ValidateRequest="false"%>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Destinos</title>
    <meta charset="utf-8" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        .container-main {
            max-width: 800px;
            margin-top: 40px;
        }
        .form-control {
            margin-bottom: 10px;
        }
        .btn-group .btn {
            margin-right: 5px;
        }
         .selected-row {
        background-color: #d1ecf1 !important;
        font-weight: bold;
        transition: background-color 0.3s ease;
    }

    .table-hover tbody tr:hover {
        background-color: #e2e6ea;
        cursor: pointer;
    }
    
    body {
         background-color: #f0f4f7;
    }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container container-main">
            <h2 class="text-center mb-4">🌍 Gestión de Destinos</h2>

            <asp:TextBox ID="txtCod" runat="server" CssClass="form-control" placeholder="Código" ReadOnly="true" />
            <asp:TextBox ID="txtPais" runat="server" CssClass="form-control" placeholder="País" />
            <asp:TextBox ID="txtCiudad" runat="server" CssClass="form-control" placeholder="Ciudad" />
            <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" placeholder="Descripción" />

            <div class="btn-group mb-3">
                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="btn btn-primary" OnClick="btnNuevo_Click" />
                <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" CssClass="btn btn-success" OnClick="btnRegistrar_Click" />
                <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="btn btn-warning" OnClick="btnActualizar_Click" />
                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger" OnClick="btnEliminar_Click" />
                    <asp:Button ID="btnVolver" runat="server" Text="Volver al Menú Principal" CssClass="btn btn-secondary" OnClick="btnVolver_Click" />

            </div>
            <asp:GridView ID="gvDestino" runat="server" CssClass="table table-bordered table-hover"
                AutoGenerateColumns="False" OnSelectedIndexChanged="gvDestino_SelectedIndexChanged"
                OnRowDataBound="gvDestino_RowDataBound" OnRowCreated="gvDestino_RowCreated">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="Código" />
                    <asp:BoundField DataField="Pais" HeaderText="País" />
                    <asp:BoundField DataField="Ciudad" HeaderText="Ciudad" />
                    <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                    <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                </Columns>
            </asp:GridView>

            <asp:Label ID="lblMensaje" runat="server" CssClass="text-success mt-3 d-block" />
        </div>
    </form>
</body>
</html>