<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmMenuPrincipal.aspx.cs" Inherits="premiumclasstravel.ui.frmMenuPrincipal" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Menú Principal</title>

    <!-- Bootstrap 5 CDN -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            background-color: #f8f9fa;
        }
        .sidebar {
            width: 250px;
            background-color: #343a40;
            color: white;
            min-height: 100vh;
            padding-top: 20px;
        }
        .nav-link {
            color: white;
        }
        .nav-link:hover {
            background-color: #495057;
        }
        .main-content {
            padding: 30px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="d-flex">
            <!-- Sidebar -->
            <div class="sidebar">
                <h4 class="text-center">🌍 Premium Travel</h4>
                <nav class="nav flex-column px-3">
                    <asp:LinkButton ID="lnkTipoDocumento" runat="server" CssClass="nav-link" OnClick="lnkTipoDocumento_Click">📄 Tipo Documento</asp:LinkButton>
                    <asp:LinkButton ID="lnkDestino" runat="server" CssClass="nav-link" OnClick="lnkDestino_Click">🗺️ Destinos</asp:LinkButton>
                    <asp:LinkButton ID="lnkPaquetes" runat="server" CssClass="nav-link" OnClick="lnkPaquetes_Click">🎒 Paquetes Turísticos</asp:LinkButton>
                    <asp:LinkButton ID="lnkCliente" runat="server" CssClass="nav-link" OnClick="lnkCliente_Click">🧍 Clientes</asp:LinkButton>
                    <asp:LinkButton ID="lnkReservas" runat="server" CssClass="nav-link" OnClick="lnkReservas_Click">📆 Reservas</asp:LinkButton>
                    <asp:LinkButton ID="lnkEmpleado" runat="server" CssClass="nav-link" OnClick="lnkEmpleado_Click">🧑‍💼 Empleados</asp:LinkButton>
                    <hr class="bg-light" />
                    <asp:LinkButton ID="lnkCerrarSesion" runat="server" CssClass="nav-link text-warning" OnClick="lnkCerrarSesion_Click">🔒 Cerrar Sesión</asp:LinkButton>

                </nav>
            </div>

            <!-- Content Area -->
            <div class="main-content flex-fill">
                <h2 class="mb-4">👋 Bienvenido al Menú Principal</h2>
                <asp:Label ID="lblMensaje" runat="server" CssClass="fs-5 text-success" />

            </div>
        </div>
    </form>
</body>
</html>
