<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="menu2.aspx.cs" Inherits="WebApplication4.CapaVistas.menu2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <link href="/CSS/Estilo.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Sistema de respraciones de equipos </h1>

            <ul class="menu">
                <li><a href="#" class="active">Inicio</a></li>
                <li><a href="usuarios.aspx">Usuarios</a></li>
                <li class="slider"></li>
            </ul>
        </div>
        <br />
        <div>
            <asp:Label ID="mensaje" runat="server" Text=""></asp:Label>
        </div>
    </form>
</body>
</html>
