<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmIngreso.aspx.cs" Inherits="premiumclasstravel.ui.frmIngreso" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Ingreso al Sistema</title>

    <!-- Bootstrap 5 CDN -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background: linear-gradient(to right, #5D9CEC, #4A89DC);
            font-family: 'Segoe UI', sans-serif;
        }
        .login-container {
            margin-top: 100px;
            background-color: white;
            border-radius: 10px;
            padding: 30px;
            box-shadow: 0px 4px 16px rgba(0,0,0,0.2);
            max-width: 400px;
        }
        .btn {
            width: 100%;
        }
        .form-control {
            margin-bottom: 15px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="login-container mx-auto">
                <h3 class="text-center mb-4">Ingreso al Sistema</h3>

                <asp:Label ID="lblUsuario" runat="server" Text="Usuario:" CssClass="form-label" />
                <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control" />

                <asp:Label ID="lblClave" runat="server" Text="Clave:" CssClass="form-label" />
                <asp:TextBox ID="txtClave" runat="server" CssClass="form-control" TextMode="Password" />

                <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn btn-primary mb-2" OnClick="btnIngresar_Click" />

                <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger mt-3 d-block" />
            </div>
        </div>
    </form>
</body>
</html>