<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="menu.aspx.cs" Inherits="WebApplication4.CapaVistas.menu" %>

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
            <h1>Sistema de respraciones de equipos
            </h1>

            <ul class="menu">
                <li><a href="#" class="active">Inicio</a></li>
                <li><a href="usuarios.aspx">Usuarios</a></li>
                <li><a href="roles.aspx">Roles</a></li>
                <li><a href="equipos">Equipos</a></li>
                <li class="slider"></li>
            </ul>
        </div>
        <br />
        <div>
            <asp:Label ID="mensaje" runat="server" Text="Label"></asp:Label>
        </div>
    </form>
</body>
</html>
