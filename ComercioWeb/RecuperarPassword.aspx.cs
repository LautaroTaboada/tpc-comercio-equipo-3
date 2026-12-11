using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using negocio;

namespace boostrabdesdecero
{
    public partial class RecuperarPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSolicitar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                lblMensaje.Text = "Ingresá tu nombre de usuario.";
                lblMensaje.CssClass = "d-block mt-3 text-danger";
                return;
            }

            lblMensaje.Text = "Tu nombre de usuario es: " + Server.HtmlEncode(txtUsuario.Text.Trim()) +
                ". Comunicate con el administrador para solicitar una nueva contraseña.";

            lblMensaje.CssClass = "d-block mt-3 text-success";
        }
    }
}
