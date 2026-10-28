using CapaEntidades;
using CapaDatos.Login_Datos;
using CapaLogica.Login_Logica;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;

namespace CapaLogica.Login_Logica
{
    public class L_Login
    {
        //Instanciamos nuestra clase D_Loguin para poder utilizar sus miembros
        private D_Login _usuario = new D_Login();

        //El uso de la clase StringBuilder nos ayudara a devolver los mensajes de las validaciones
        public readonly StringBuilder stringBuilder = new StringBuilder();


        //******** Variables *****************
        public DataTable dt;

        public bool TraerUsuario(string IdUsuario)
        {
            try
            {
                stringBuilder.Clear();

                _usuario.BuscarUsuario(IdUsuario);
                return stringBuilder.Length == 0;
            }

            catch (Exception ex)
            {
                stringBuilder.Append(Environment.NewLine + string.Format("Error: {0}", ex.Message));
                return false;
            }

        }

        /// <summary>
        /// Autentica un usuario para el formulario de asistencia sin modificar la sesion
        /// (TB_USUARIO). Devuelve la fila del usuario o null si las credenciales no son validas.
        /// </summary>
        public DataRow AutenticarAsistencia(string login, string password)
        {
            try
            {
                stringBuilder.Clear();

                DataRow usuario = _usuario.ObtenerUsuarioPorLogin(login);
                if (usuario == null)
                    return null;

                string hash = L_EncriptarDesEscriptar.Encriptar(login + password);
                if (Convert.ToString(usuario["USER_HASH"]) != hash)
                    return null;

                return usuario;
            }
            catch (Exception ex)
            {
                stringBuilder.Append(Environment.NewLine + string.Format("Error: {0}", ex.Message));
                return null;
            }
        }

        public bool BloquearUsuario(string IdUsuario)
        {
            try
            {
                stringBuilder.Clear();

                _usuario.BloquearUsuario(IdUsuario);
                return stringBuilder.Length == 0;
            }
            catch (Exception ex)
            {
                stringBuilder.Append(Environment.NewLine + string.Format("Error: {0}", ex.Message));
                return false;
            }
        }

        public int IntentoLogInMax()
        {
            try
            {
                int intentosPermitidos = _usuario.IntentoLogInMax(); 
                stringBuilder.Clear();
                return intentosPermitidos; 
            }
            catch (Exception ex)
            {
                stringBuilder.Append(Environment.NewLine + $"Error: {ex.Message}");
                return 3; // Retorno por defecto si ocurre un error
            }
        }

        // enviar un textbox como parámetro nota: se debe definir el  using System.Windows.Forms; en el proyecto
        public bool ComprobarCampos(System.Windows.Forms.TextBox TxtLogin, System.Windows.Forms.TextBox TxtClave)
        {
            stringBuilder.Clear();

            if (string.IsNullOrEmpty(TxtLogin.Text) && TxtClave.Text!="") stringBuilder.Append(Environment.NewLine + "El campo codigo de usuario no puede estar en blanco");
            if (string.IsNullOrEmpty(TxtClave.Text) && TxtLogin.Text!= "") stringBuilder.Append(Environment.NewLine + "El campo contraseña no puede estar en blanco");
            if (string.IsNullOrEmpty(TxtClave.Text) && string.IsNullOrEmpty(TxtLogin.Text)) stringBuilder.Append(Environment.NewLine + "Los campos no pueden estar en blanco");

            return stringBuilder.Length == 0;
        }

        public bool ValidarClave(string Clave)
        {
            bool resp = false;

            try
            {
        

            stringBuilder.Clear();
            if (TB_USUARIO.USER_HASH != L_EncriptarDesEscriptar.Encriptar(Clave))

                {
                    stringBuilder.Append(Environment.NewLine + "Datos invalidos");
                    resp = false;
                }
                 



            if (TB_USUARIO.USER_HASH == L_EncriptarDesEscriptar.Encriptar(Clave))

                {
                    stringBuilder.Append(Environment.NewLine + "Bienvenido: " + TB_USUARIO.USER_NOMBRE);
                    resp= true;
                }

                return resp;
            }

            catch (Exception ex)
            {
                stringBuilder.Append(Environment.NewLine + string.Format("Error: {0}", ex.Message));
                return resp;
            }
        }

        public string UsuarioSistema()
        {
            try
            {
                string HASH = _usuario.PaswordSistema();
            return HASH;
            }
        
            catch (Exception ex)
            {
                stringBuilder.Append(Environment.NewLine + string.Format("Error: {0}", ex.Message));
                return null;
            }
        }
    }
}

