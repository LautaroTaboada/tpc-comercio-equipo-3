using negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace ComercioWeb
{
    public partial class UsuariosInactivos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarVendedoresInactivos();
            }
        }

        private void cargarVendedoresInactivos()
        {
            UsuarioNegocio negocio = new UsuarioNegocio();

            gvVendedoresInactivos.DataSource = negocio.listarVendedoresInactivos();
            gvVendedoresInactivos.DataBind();
        }

        protected void gvVendedoresInactivos_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(gvVendedoresInactivos.SelectedDataKey.Value);

            UsuarioNegocio negocio = new UsuarioNegocio();
            negocio.reactivar(id);

            cargarVendedoresInactivos();
        }
    }
}