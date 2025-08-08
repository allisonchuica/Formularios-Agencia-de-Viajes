<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmTipoDocumento.aspx.cs" Inherits="premiumclasstravel.ui.frmTipoDocumento"   ValidateRequest="false"%>



<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Tipo de Documento</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container mt-5">

            <h3 class="text-primary mb-4">Gestión de Tipos de Documento</h3>


            <div class="row mb-3">
                <div class="col-md-2">
                    <asp:Label ID="lblCod" runat="server" Text="Código" CssClass="form-label" />
                    <asp:TextBox ID="txtCod" runat="server" CssClass="form-control" ReadOnly="true" />
                </div>

                <div class="col-md-6">
                    <asp:Label ID="lblNombre" runat="server" Text="Nombre" CssClass="form-label" />
                    <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" />
                </div>
            </div>

           <div class="mb-4">
    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" CssClass="btn btn-primary me-2" OnClick="btnNuevo_Click" />
    <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" CssClass="btn btn-success me-2" OnClick="btnRegistrar_Click" />
    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="btn btn-warning me-2" OnClick="btnActualizar_Click" />
    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger me-2" OnClick="btnEliminar_Click" />
    <asp:Button ID="btnVolver" runat="server" Text="Volver al Menú Principal" CssClass="btn btn-secondary" OnClick="btnVolver_Click" />
</div>


            <h5 class="mb-3 text-secondary">Listado de Tipos de Documento</h5>
           <asp:GridView ID="gvTipoDocumento" runat="server" AutoGenerateColumns="False"
    DataKeyNames="Id"
    CssClass="table table-bordered table-hover"
    OnSelectedIndexChanged="gvTipoDocumento_SelectedIndexChanged">
    
    <Columns>
       
        <asp:BoundField DataField="Id" HeaderText="Código" />
        <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
         <asp:CommandField ShowSelectButton="true" ButtonType="Button" SelectText="Seleccionar" />
    </Columns>
</asp:GridView>
<asp:Label ID="lblMensaje" runat="server" CssClass="text-success mt-3 d-block" />

        </div>
    </form>
</body>
</html>