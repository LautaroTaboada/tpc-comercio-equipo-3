using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using dominio;
using negocio;

namespace ComercioWeb
{
    public partial class Usuarios : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarUsuarios();
                cargarVendedores();
            }
        }


        private void cargarUsuarios()
        {
            UsuarioNegocio negocio = new UsuarioNegocio();

            dgvUsuarios.DataSource = negocio.listarPendientes();
            dgvUsuarios.DataBind();
        }


        private void cargarVendedores()
        {
            UsuarioNegocio negocio = new UsuarioNegocio();

            string filtro = txtBuscarVendedor.Text.Trim();

            if (filtro == "")
            {
                dgvVendedores.DataSource = negocio.listarVendedoresActivos();
            }
            else
            {
                dgvVendedores.DataSource = negocio.buscarVendedoresActivos(filtro);
            }

            dgvVendedores.DataBind();
        }

        protected void dgvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Aprobar")
            {
                int idUsuario = Convert.ToInt32(e.CommandArgument);

                UsuarioNegocio negocio = new UsuarioNegocio();
                negocio.aprobarUsuario(idUsuario);

                cargarUsuarios();
                cargarVendedores();
            }
        }
        protected void dgvVendedores_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Editar")
            {
                Response.Redirect("ModificarVendedor.aspx?id=" + id);
            }

            if (e.CommandName == "Desactivar")
            {
                UsuarioNegocio negocio = new UsuarioNegocio();
                negocio.desactivarVendedor(id);

                cargarVendedores();
            }
        }
        protected void txtBuscarVendedor_TextChanged(object sender, EventArgs e)
        {
            cargarVendedores();
        }
    }
}
