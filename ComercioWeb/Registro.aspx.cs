using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using dominio;
using negocio;

namespace boostrabdesdecero
{
    public partial class Registro : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            Usuario usuario = new Usuario();

            usuario.Nombre = txtNombre.Text.Trim();
            usuario.Apellido = txtApellido.Text.Trim();
            usuario.NombreUsuario = txtUsuario.Text.Trim();
            usuario.Password = txtPassword.Text;

            string repetirPassword = txtRepetirPassword.Text;

            if (usuario.Nombre == "" || usuario.Apellido == "" ||
                usuario.NombreUsuario == "" || usuario.Password == "" ||
                repetirPassword == "")
            {
                mostrarMensaje("Todos los campos son obligatorios.", false); 
                return;
            }

            if (usuario.Password != repetirPassword)
            {
                mostrarMensaje("Las contraseñas no coinciden.", false);
                return;
            }

            UsuarioNegocio negocio = new UsuarioNegocio();

            if (negocio.existeUsuario(usuario.NombreUsuario))
            {
                mostrarMensaje("El nombre de usuario ya existe.", false);
                return;
            }

            negocio.registrar(usuario);
            mostrarMensaje("Usuario registrado correctamente. Tu solicitud está pendiente de aprobación.", true);
        }

        private void mostrarMensaje(string mensaje, bool exito)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = exito ? "d-block mt-2 text-success" : "d-block mt-2 text-danger";
        }
    }
}
