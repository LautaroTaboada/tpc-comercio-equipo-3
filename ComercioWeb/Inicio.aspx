<%@ Page Title="Comercio Web" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="ComercioWeb.Inicio" %>

<asp:Content ID="ContentCSS" ContentPlaceHolderID="head" runat="server">
    <link href="Content/Dashboard.css" rel="stylesheet" />
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="dashboard-container">

        <div class="dashboard-header">
    <h2>
        <asp:Label ID="lblBienvenida" runat="server" />
    </h2>
    <p>
        <asp:Label ID="lblMensajeBienvenida" runat="server" />
    </p>
</div>

        <div class="dashboard-grid">

            <div class="dashboard-card card-ventas">
                <span class="dashboard-card-label">Ventas del día</span>
                <h3>
                    <asp:Label ID="lblVentasDia" runat="server" Text="$ 0,00" /></h3>
                <p>Ingresos registrados hoy</p>
            </div>

            <asp:PlaceHolder ID="phCompras" runat="server">
                <div class="dashboard-card card-compras">
                    <span class="dashboard-card-label">Compras del mes</span>
                    <h3>
                        <asp:Label ID="lblComprasMes" runat="server" Text="$ 0,00" /></h3>
                    <p>Total de compras realizadas</p>
                </div>
            </asp:PlaceHolder>

            <div class="dashboard-card card-stock">
                <span class="dashboard-card-label">Productos con stock bajo</span>
                <h3>
                    <asp:Label ID="lblStockBajo" runat="server" Text="0" /></h3>
                <p>Productos que requieren atención</p>
            </div>

            <asp:PlaceHolder ID="phVendedores" runat="server">
                <div class="dashboard-card card-vendedores">
                    <span class="dashboard-card-label">Vendedores activos</span>
                    <h3>
                        <asp:Label ID="lblVendedoresActivos" runat="server" Text="0" /></h3>
                    <p>Usuarios habilitados</p>
                </div>
            </asp:PlaceHolder>

        </div>
    </div>

</asp:Content>
