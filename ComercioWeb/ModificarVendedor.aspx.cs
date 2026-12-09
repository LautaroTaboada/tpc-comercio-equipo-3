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
    public partial class ModificarVendedor : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string id = Request.QueryString["id"];

                if (string.IsNullOrEmpty(id))
                {
                    Response.Redirect("Usuarios.aspx");
                    return;
                }

                int idUsuario;

                if (!int.TryParse(id, out idUsuario))
                {
                    Response.Redirect("Usuarios.aspx");
                    return;
                }

                UsuarioNegocio negocio = new UsuarioNegocio();
                Usuario seleccionado = negocio.buscarPorId(idUsuario);

                if (seleccionado == null ||
                    seleccionado.TipoUsuario != TipoUsuario.VENDEDOR ||
                    !seleccionado.Activo)
                {
                    Response.Redirect("Usuarios.aspx");
                    return;
                }

                txtId.Text = seleccionado.Id.ToString();
                txtNombre.Text = seleccionado.Nombre;
                txtApellido.Text = seleccionado.Apellido;
                txtNombreUsuario.Text = seleccionado.NombreUsuario;
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Page.Validate();

            if (!Page.IsValid)
                return;

            UsuarioNegocio negocio = new UsuarioNegocio();

            Usuario usuario = new Usuario();

            usuario.Id = int.Parse(txtId.Text);
            usuario.Nombre = txtNombre.Text.Trim();
            usuario.Apellido = txtApellido.Text.Trim();
            usuario.NombreUsuario = txtNombreUsuario.Text.Trim();

            if (negocio.existeUsuario(usuario.NombreUsuario, usuario.Id))
            {
                lblError.Text = "Ese nombre de usuario ya está registrado.";
                lblError.Visible = true;
                return;
            }

            negocio.modificar(usuario);

            if (txtPassword.Text != "")
            {
                negocio.cambiarPassword(usuario.Id, txtPassword.Text);
            }

            Response.Redirect("Usuarios.aspx");
        }
    }
}