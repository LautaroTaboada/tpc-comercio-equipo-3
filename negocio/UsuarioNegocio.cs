using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dominio;


namespace negocio
{
    public class UsuarioNegocio
    {
        public bool loguear(Usuario usuario)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("SELECT idUsuario, nombreUsuario, nombre, apellido, activo, idPerfil FROM Usuario WHERE nombreUsuario = @nombreUsuario AND password = @password AND activo = 1 AND aprobado = 1");
                datos.setearParametro("@nombreUsuario", usuario.NombreUsuario);
                datos.setearParametro("@password", usuario.Password);

                datos.ejecutarLectura();
                if (datos.Lector.Read())
                {
                    Usuario usuarioLogueado = leerUsuario(datos);

                    usuario.Id = usuarioLogueado.Id;
                    usuario.Nombre = usuarioLogueado.Nombre;
                    usuario.Apellido = usuarioLogueado.Apellido;
                    usuario.Activo = usuarioLogueado.Activo;
                    usuario.TipoUsuario = usuarioLogueado.TipoUsuario;

                    return true;
                }
                return false;
            }
            catch (Exception )
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        public void registrar(Usuario usuario)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("INSERT INTO Usuario (nombreUsuario, password, nombre, apellido, activo, idPerfil, aprobado) VALUES (@nombreUsuario, @password, @nombre, @apellido, 0, 2, 0)");

                datos.setearParametro("@nombreUsuario", usuario.NombreUsuario);
                datos.setearParametro("@password", usuario.Password);
                datos.setearParametro("@nombre", usuario.Nombre);
                datos.setearParametro("@apellido", usuario.Apellido);

                datos.ejecutarAccion();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        public List<Usuario> listarPendientes()
        {
            List<Usuario> lista = new List<Usuario>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("SELECT idUsuario, nombreUsuario, nombre, apellido, activo, idPerfil FROM Usuario WHERE idPerfil = 2 AND aprobado = 0");

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Usuario usuario = leerUsuario(datos);
                    lista.Add(usuario);
                }

                return lista;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public List<Usuario> listarVendedoresActivos()
        {
            List<Usuario> lista = new List<Usuario>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("SELECT idUsuario, nombreUsuario, nombre, apellido, activo, idPerfil FROM Usuario WHERE idPerfil = 2 AND aprobado = 1 AND activo = 1 ORDER BY nombreUsuario");

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Usuario usuario = leerUsuario(datos);
                    lista.Add(usuario);
                }

                return lista;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public List<Usuario> buscarVendedoresActivos(string filtro)
        {
            List<Usuario> lista = new List<Usuario>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta(@"SELECT idUsuario, nombreUsuario, nombre, apellido, activo, idPerfil
                              FROM Usuario
                              WHERE idPerfil = 2
                              AND aprobado = 1
                              AND activo = 1
                              AND (
                                  nombreUsuario LIKE @filtro
                                  OR nombre LIKE @filtro
                                  OR apellido LIKE @filtro
                                  OR nombre + ' ' + apellido LIKE @filtro
                              )
                              ORDER BY nombreUsuario");

                datos.setearParametro("@filtro", "%" + filtro.Trim() + "%");

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Usuario usuario = leerUsuario(datos);
                    lista.Add(usuario);
                }

                return lista;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public List<Usuario> listarVendedoresInactivos()
        {
            List<Usuario> lista = new List<Usuario>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("SELECT idUsuario, nombreUsuario, nombre, apellido, activo, idPerfil FROM Usuario WHERE idPerfil = 2 AND aprobado = 1 AND activo = 0 ORDER BY nombreUsuario");

                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Usuario usuario = leerUsuario(datos);
                    lista.Add(usuario);
                }

                return lista;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        public List<Usuario> listar(bool soloActivos = true)
        {
            List<Usuario> lista = new List<Usuario>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                string consulta = "SELECT idUsuario, nombreUsuario, nombre, apellido, activo, idPerfil FROM Usuario";

                if (soloActivos)
                {
                    consulta += " WHERE activo = 1";
                }

                consulta += " ORDER BY nombreUsuario";

                datos.setearConsulta(consulta);
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Usuario usuario = leerUsuario(datos);
                    lista.Add(usuario);
                }

                return lista;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        public Usuario buscarPorId(int id)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("SELECT idUsuario, nombreUsuario, nombre, apellido, activo, idPerfil FROM Usuario WHERE idUsuario = @idUsuario");
                datos.setearParametro("@idUsuario", id);

                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    return leerUsuario(datos);
                }

                return null;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        public void modificar(Usuario usuario)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("UPDATE Usuario SET nombreUsuario = @nombreUsuario, nombre = @nombre, apellido = @apellido WHERE idUsuario = @idUsuario");

                datos.setearParametro("@nombreUsuario", usuario.NombreUsuario);
                datos.setearParametro("@nombre", usuario.Nombre);
                datos.setearParametro("@apellido", usuario.Apellido);
                datos.setearParametro("@idUsuario", usuario.Id);

                datos.ejecutarAccion();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void eliminar(int id)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("UPDATE Usuario SET activo = 0 WHERE idUsuario = @idUsuario");

                datos.setearParametro("@idUsuario", id);

                datos.ejecutarAccion();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void desactivarVendedor(int id)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("UPDATE Usuario SET activo = 0 WHERE idUsuario = @id AND idPerfil = 2 AND aprobado = 1");
                datos.setearParametro("@id", id);

                datos.ejecutarAccion();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }


        public void reactivar(int id)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("UPDATE Usuario SET activo = 1 WHERE idUsuario = @id AND idPerfil = 2 AND aprobado = 1");

                datos.setearParametro("@id", id);

                datos.ejecutarAccion();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }


        public void aprobarUsuario(int idUsuario)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("UPDATE Usuario SET aprobado = 1, activo = 1 WHERE idUsuario = @idUsuario AND idPerfil = 2 AND aprobado = 0");

                datos.setearParametro("@idUsuario", idUsuario);

                datos.ejecutarAccion();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        private Usuario leerUsuario(AccesoDatos datos)
        {
            Usuario usuario = new Usuario();

            usuario.Id = (int)datos.Lector["idUsuario"];
            usuario.NombreUsuario = (string)datos.Lector["nombreUsuario"];
            usuario.Nombre = (string)datos.Lector["nombre"];
            usuario.Apellido = (string)datos.Lector["apellido"];
            usuario.Activo = (bool)datos.Lector["activo"];

            int idPerfil = (int)datos.Lector["idPerfil"];

            usuario.TipoUsuario = idPerfil == 1
                ? TipoUsuario.ADMINISTRADOR
                : TipoUsuario.VENDEDOR;

            return usuario;
        }
        public bool existeUsuario(string nombreUsuario)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("SELECT COUNT(*) FROM Usuario WHERE nombreUsuario = @nombreUsuario");
                datos.setearParametro("@nombreUsuario", nombreUsuario);

                return datos.ejecutarAccionScalar() > 0;
            }
            catch (Exception )
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        public bool existeUsuario(string nombreUsuario, int idExcluir)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("SELECT COUNT(*) FROM Usuario WHERE nombreUsuario = @nombreUsuario AND idUsuario <> @idExcluir");

                datos.setearParametro("@nombreUsuario", nombreUsuario);
                datos.setearParametro("@idExcluir", idExcluir);

                return datos.ejecutarAccionScalar() > 0;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
        public void cambiarPassword(int idUsuario, string password)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("UPDATE Usuario SET password = @password WHERE idUsuario = @idUsuario");
                datos.setearParametro("@password", password);
                datos.setearParametro("@idUsuario", idUsuario);
                datos.ejecutarAccion();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

    }
}