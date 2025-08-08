<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmReservas.aspx.cs" Inherits="premiumclasstravel.ui.frmReservas"  ValidateRequest="false"%>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Gestión de Reservas</title>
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
        <div class="container mt-5">
            <h2 class="mb-4 text-primary">Formulario de Reservas</h2>

            <div class="row g-3">
                <div class="col-md-2">
                    <asp:Label ID="lblCod" runat="server" Text="Código" CssClass="form-label" />
                    <asp:TextBox ID="txtCod" runat="server" CssClass="form-control" ReadOnly="true" />
                </div>

                <div class="col-md-4">
                    <asp:Label ID="lblCliente" runat="server" Text="Cliente" CssClass="form-label" />
                    <asp:DropDownList ID="ddlCliente" runat="server" CssClass="form-select" />
                </div>

                <div class="col-md-3">
                    <asp:Label ID="lblEstado" runat="server" Text="Estado" CssClass="form-label" />
                    <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select" />
                </div>

                <div class="col-md-3">
                    <asp:Label ID="lblPaquete" runat="server" Text="Paquete" CssClass="form-label" />
                    <asp:DropDownList ID="ddlPaquete" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPaquete_SelectedIndexChanged" CssClass="form-select" />
                </div>

                <div class="col-md-3">
                    <asp:Label ID="lblCantidad" runat="server" Text="Cantidad" CssClass="form-label" />
                    <asp:TextBox ID="txtCantidad" runat="server" Text="1" AutoPostBack="true" OnTextChanged="txtCantidad_TextChanged" CssClass="form-control" />
                </div>

                <div class="col-md-3">
                    <asp:Label ID="lblTotal" runat="server" Text="Total a Pagar" CssClass="form-label" />
                    <asp:TextBox ID="txtTotal" runat="server" CssClass="form-control" ReadOnly="true" />
                </div>
            </div>

            <div class="mt-4">
                <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="btn btn-primary me-2" OnClick="btnNuevo_Click" />
                <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" CssClass="btn btn-success me-2" OnClick="btnRegistrar_Click" />
                <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="btn btn-warning me-2" OnClick="btnActualizar_Click" />
                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger" OnClick="btnEliminar_Click" />
                <asp:Button ID="btnVolver" runat="server" Text="Volver al Menú Principal" CssClass="btn btn-secondary" OnClick="btnVolver_Click" />
            </div>

            <hr class="my-4" />

            <h4 class="text-secondary mb-3">Listado de Reservas</h4>

            <asp:GridView ID="gvReserva" runat="server" AutoGenerateColumns="False"
                CssClass="table table-bordered table-hover"
                OnSelectedIndexChanged="gvReserva_SelectedIndexChanged"
                DataKeyNames="Id,ClienteId,PaqueteId,EstadoId">

                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="Código" />
                    <asp:BoundField DataField="Cliente" HeaderText="Cliente" />
                    <asp:BoundField DataField="Paquete" HeaderText="Paquete" />
                    <asp:BoundField DataField="CantidadPersonas" HeaderText="Cantidad" />
                    <asp:BoundField DataField="FechaReserva" HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />
                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                    <asp:BoundField DataField="TotalPagar" HeaderText="Total a Pagar" DataFormatString="{0:C}" />
                    <asp:CommandField ShowSelectButton="true" ButtonType="Button" SelectText="Seleccionar" />
                </Columns>
            </asp:GridView>
            <asp:Label ID="lblMensaje" runat="server" CssClass="text-success mt-3 d-block" />
        </div>
    </form>
</body>
</html>