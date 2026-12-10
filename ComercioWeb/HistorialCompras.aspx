<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="HistorialCompras.aspx.cs" Inherits="ComercioWeb.HistorialCompras" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1 class="mb-3">Historial de compras</h1>
    <div class="mb-3 col-md-4">
        <asp:TextBox ID="txtFiltro" runat="server" CssClass="form-control"
            placeholder="Buscar por número o proveedor"
            AutoPostBack="true" OnTextChanged="txtFiltro_TextChanged" />
    </div>
    <asp:GridView ID="gvCompras" runat="server"
        DataKeyNames="Id"
        CssClass="table"
        AutoGenerateColumns="false"
        OnSelectedIndexChanged="gvCompras_SelectedIndexChanged">
        <Columns>
            <asp:BoundField HeaderText="N°" DataField="Id" />
            <asp:BoundField HeaderText="Fecha" DataField="Fecha" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:TemplateField HeaderText="Proveedor">
                <ItemTemplate><%# Eval("Proveedor.RazonSocial") %></ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField HeaderText="Total" DataField="Total" DataFormatString="{0:C2}" />
            <asp:TemplateField HeaderText="Acción" HeaderStyle-CssClass="text-end" ItemStyle-CssClass="text-end">
                <ItemTemplate>
                    <asp:LinkButton runat="server" CommandName="Select" Text="Ver detalle" CssClass="btn btn-sm btn-outline-secondary" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <asp:Panel ID="pnlDetalle" runat="server" Visible="false" CssClass="border p-3 mt-4">
        <h5>Compra del <asp:Label ID="lblFecha" runat="server" /> - Proveedor: <asp:Label ID="lblProveedor" runat="server" /></h5>
        <asp:GridView ID="gvDetalle" runat="server" CssClass="table" AutoGenerateColumns="false" GridLines="None">
            <Columns>
                <asp:TemplateField HeaderText="Producto">
                    <ItemTemplate><%# Eval("Producto.Nombre") %></ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField HeaderText="Cant." DataField="Cantidad" />
                <asp:BoundField HeaderText="Precio de compra" DataField="PrecioCompra" DataFormatString="{0:C2}" />
                <asp:BoundField HeaderText="Subtotal" DataField="Subtotal" DataFormatString="{0:C2}" />
            </Columns>
        </asp:GridView>
        <h5 class="text-end">TOTAL: <asp:Label ID="lblTotal" runat="server" /></h5>
    </asp:Panel>
</asp:Content>