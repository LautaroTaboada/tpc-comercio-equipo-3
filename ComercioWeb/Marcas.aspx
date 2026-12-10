<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Marcas.aspx.cs" Inherits="ComercioWeb.Marcas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <div class="d-flex justify-content-between align-items-center mb-3">
    <h1>Marcas</h1>
    <a href="MarcasInactivas.aspx" class="btn btn-outline-secondary">Ver inactivas</a>
</div>
    <div class="row">
        <div class="col-md-4">
            <div class="mb-3">
                <div class="row mb-3">
    <div class="col-md-6">
        <asp:TextBox ID="txtBuscarMarca" runat="server"
            CssClass="form-control"
            placeholder="Buscar marca por nombre..."
            AutoPostBack="true"
            OnTextChanged="txtBuscarMarca_TextChanged" />
    </div>
</div>
                <label class="form-label">Nombre</label>
                <asp:TextBox runat="server" ID="txtNombre" CssClass="form-control" MaxLength="100" />
                <asp:RequiredFieldValidator ErrorMessage="El nombre es obligatorio."
                    ControlToValidate="txtNombre" runat="server" CssClass="text-danger" />
            </div>
            <asp:Button Text="Agregar" runat="server" ID="btnAgregar" CssClass="btn btn-primary" OnClick="btnAgregar_Click" />
            <asp:Label ID="lblMensaje" runat="server" CssClass="d-block mt-2" />
        </div>
        <div class="col-md-8">
            <asp:GridView ID="gvMarcas" runat="server"
    DataKeyNames="Id"
    CssClass="table"
    AutoGenerateColumns="false"
    OnSelectedIndexChanged="gvMarcas_SelectedIndexChanged"
    OnRowDeleting="gvMarcas_RowDeleting">

    <Columns>
        <asp:BoundField
            HeaderText="Nombre"
            DataField="Nombre" />
        <asp:TemplateField HeaderText="Acción" HeaderStyle-CssClass="text-end" ItemStyle-CssClass="text-end text-nowrap">
            <ItemTemplate>
                <asp:LinkButton runat="server" CommandName="Select" Text="✍" CssClass="btn btn-sm btn-outline-secondary" CausesValidation="false" />
                <asp:LinkButton runat="server" CommandName="Delete" Text="Desactivar" CssClass="btn btn-sm btn-outline-danger ms-1" CausesValidation="false" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>

</asp:GridView>
        </div>
    </div>
</asp:Content>