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
            }
        }
        private void cargarUsuarios()
        {
            UsuarioNegocio negocio = new UsuarioNegocio();

            dgvUsuarios.DataSource = negocio.listarPendientes();
            dgvUsuarios.DataBind();
        }
        protected void dgvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idUsuario = Convert.ToInt32(e.CommandArgument);

            UsuarioNegocio negocio = new UsuarioNegocio();

            if (e.CommandName == "Aprobar")
            {
                negocio.aprobarUsuario(idUsuario);
            }
            else if (e.CommandName == "Rechazar")
            {
                negocio.rechazarUsuario(idUsuario);
            }

            cargarUsuarios();
        }
    }
}