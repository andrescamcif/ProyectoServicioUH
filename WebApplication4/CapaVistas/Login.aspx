<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="WebApplication4.CapaVistas.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="/CSS/Estilo2.css" rel="stylesheet" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container" onclick="onclick">
            <div class="top"></div>
            <div class="bottom"></div>
            <div class="center">
                <h2>Ingreso al sistema</h2>
               <asp:TextBox ID="tusuario" placeholder="usuario:" runat="server"></asp:TextBox>
               <asp:TextBox ID="tclave" placeholder="clave:" runat="server"></asp:TextBox>
                <h2>&nbsp;</h2>
                <asp:Button ID="Bingresar" runat="server" Text="Ingresar" OnClick="Bingresar_Click" />
            </div>

        </div>
    </form>
</body>
</html>
