using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using CapaDatos.Anulacion;
using CapaEntidades;
using CapaLogica.CierreCaja_Logica;
using CapaLogica.Login_Logica;

namespace CapaVisual_Login
{
    public partial class FrmAsistencia : Form
    {
        private const string PLACEHOLDER_LOGIN = "Código de usuario";
        private const string PLACEHOLDER_PASSWORD = "Contraseña";

        private readonly L_Login _L_Login = new L_Login();
        private readonly L_CierreCaja _L_CierreCaja = new L_CierreCaja();
        private readonly D_Anulacion _D_Anulacion = new D_Anulacion();

        public FrmAsistencia()
        {
            InitializeComponent();
        }

        private void FrmAsistencia_Load(object sender, EventArgs e)
        {
            txtLogin.Text = PLACEHOLDER_LOGIN;
            txtLogin.ForeColor = System.Drawing.Color.Gray;
            txtPassword.Text = PLACEHOLDER_PASSWORD;
            txtPassword.ForeColor = System.Drawing.Color.Gray;
            txtPassword.PasswordChar = '\0';

            txtLogin.Focus();
        }

        #region Placeholders

        private void txtLogin_Enter(object sender, EventArgs e)
        {
            if (txtLogin.Text == PLACEHOLDER_LOGIN)
            {
                txtLogin.Text = string.Empty;
                txtLogin.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void txtLogin_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                txtLogin.Text = PLACEHOLDER_LOGIN;
                txtLogin.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.Text == PLACEHOLDER_PASSWORD)
            {
                txtPassword.Text = string.Empty;
                txtPassword.ForeColor = System.Drawing.Color.Black;
                txtPassword.PasswordChar = '*';
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.PasswordChar = '\0';
                txtPassword.Text = PLACEHOLDER_PASSWORD;
                txtPassword.ForeColor = System.Drawing.Color.Gray;
            }
        }

        private void txtLogin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                MarcarAsistencia();
            }
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                MarcarAsistencia();
            }
        }

        #endregion

        private void btnMarcarAsistencia_Click(object sender, EventArgs e)
        {
            MarcarAsistencia();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void FrmAsistencia_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void MarcarAsistencia()
        {
            string login = ObtenerTextoLogin();
            string password = ObtenerTextoPassword();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MostrarError("Debe ingresar el código de usuario y la contraseña.");
                return;
            }

            DataRow usuario = _L_Login.AutenticarAsistencia(login, password);
            if (usuario == null)
            {
                MostrarError("Usuario no encontrado o credenciales incorrectas.");
                return;
            }

            if (Convert.ToString(usuario["USER_ST"]).Trim().ToUpper() != "A")
            {
                MostrarError("Este Login y password se encuentran INACTIVOS, por favor verifique");
                return;
            }

            string carnet = Convert.ToString(usuario["COD_EMPLEADO"]).Trim();
            string nombre = (Convert.ToString(usuario["USER_NOMBRE"]).Trim() + " " +
                             Convert.ToString(usuario["USER_APELLIDO"]).Trim()).Trim();

            string sucursal = _L_CierreCaja.ObtenerParametro("SucursalId");
            if (string.IsNullOrWhiteSpace(sucursal))
                sucursal = Convert.ToString(TB_USUARIO.COD_SUCURSAL).Trim();

            string codUsrSesion = Convert.ToString(TB_USUARIO.COD_USR).Trim();

            if (string.IsNullOrEmpty(sucursal) || string.IsNullOrEmpty(codUsrSesion))
            {
                MostrarError("No se pudo determinar la sucursal o el usuario de la sesión.");
                return;
            }

            string fecha = DateTime.Today.ToString("dd/MM/yyyy");
            DataTable asistencia = _L_CierreCaja.ObtenerAsistenciaCarnet(carnet, fecha, sucursal);

            if (asistencia == null)
            {
                MostrarError("No se pudo consultar la asistencia del día.");
                return;
            }

            if (AsistenciaCompleta(asistencia))
            {
                MostrarInformacion("Ud. ya ha marcado todas sus entradas y salidas para el día de hoy." +
                                   Environment.NewLine +
                                   "Verifíquelo en el recuadro Control de Asistencia de esta misma pantalla.");
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            if (!VerificarHoraLibre(usuario, asistencia, sucursal))
                return;

            bool marcado;
            string codAccionAuditoria;

            if (asistencia.Rows.Count == 0)
            {
                marcado = _L_CierreCaja.InsertarAsistenciaManual(
                    codUsrSesion, sucursal, carnet, fecha,
                    _L_CierreCaja.DiaActual(), _L_CierreCaja.HoraActual(), codUsrSesion);
                codAccionAuditoria = "005";
            }
            else
            {
                DataRow fila = asistencia.Rows[0];

                if (!TieneValor(fila["HORASALIDAT1"]))
                {
                    marcado = _L_CierreCaja.ActualizarHoraAsistencia(
                        "HORASALIDAT1", _L_CierreCaja.HoraActual(), sucursal, codUsrSesion, carnet, fecha, codUsrSesion);
                    codAccionAuditoria = "006";
                }
                else if (!TieneValor(fila["HORAENTRADAT2"]))
                {
                    marcado = _L_CierreCaja.ActualizarHoraAsistencia(
                        "HORAENTRADAT2", _L_CierreCaja.HoraActual(), sucursal, codUsrSesion, carnet, fecha, codUsrSesion);
                    codAccionAuditoria = "005";
                }
                else if (!TieneValor(fila["HORASALIDAT2"]))
                {
                    DialogResult respuesta = FrmMensajes.MostrarPregunta(
                        "Este es su último marcaje de asistencia. ¿Desea continuar?",
                        "Asistencia completa");

                    if (respuesta != DialogResult.Yes)
                        return;

                    marcado = _L_CierreCaja.ActualizarHoraAsistencia(
                        "HORASALIDAT2", _L_CierreCaja.HoraActual(), sucursal, codUsrSesion, carnet, fecha, codUsrSesion);
                    codAccionAuditoria = "006";
                }
                else
                {
                    MostrarError("No se realizó el marcaje correspondiente.");
                    return;
                }
            }

            if (!marcado)
            {
                MostrarError("No se realizó el marcaje correspondiente");
                return;
            }

            _D_Anulacion.CaragarAuditor(sucursal, codAccionAuditoria, carnet, "Marcaje de asistencia");

            MostrarInformacion("Asistencia marcada correctamente para " + nombre);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>
        /// Migracion de VerificoHoraLibre (Variables.vb):
        /// - Primera entrada: si no marco la salida del dia anterior, exige clave autorizada.
        /// - Segunda entrada: valida el tiempo minimo de descanso y el tiempo maximo libre.
        /// </summary>
        private bool VerificarHoraLibre(DataRow usuario, DataTable asistencia, string sucursal)
        {
            if (asistencia.Rows.Count == 0 || !TieneValor(asistencia.Rows[0]["HORAENTRADAT1"]))
            {
                string codUsr = Convert.ToString(usuario["COD_USR"]).Trim();
                string permiso = _L_CierreCaja.VerificarUltimaSalida(codUsr);

                if (permiso == "0")
                {
                    using (var frm = new FrmClaveAutorizada(""))
                    {
                        frm.ShowDialog();
                        if (string.IsNullOrEmpty(frm.RetornoClave()))
                            return false;
                    }
                }

                return true;
            }

            DataRow fila = asistencia.Rows[0];

            if (TieneValor(fila["HORAENTRADAT2"]))
                return true;

            if (!TieneValor(fila["HORASALIDAT1"]))
                return true;

            DateTime horaSalida1;
            string textoSalida1 = Convert.ToString(fila["HORASALIDAT1"]).Trim();
            if (!DateTime.TryParse(textoSalida1, CultureInfo.CurrentCulture, DateTimeStyles.None, out horaSalida1) &&
                !DateTime.TryParseExact(textoSalida1, "h:mm tt", CultureInfo.InvariantCulture, DateTimeStyles.None, out horaSalida1))
            {
                return true;
            }

            TimeSpan diferencia = DateTime.Now - horaSalida1;
            int minutosTranscurridos = (diferencia.Hours * 60) + diferencia.Minutes;

            decimal minimoObligatorioHoras;
            decimal maximoLibreHoras;
            decimal.TryParse(_L_CierreCaja.ObtenerParametro("TiempMinObligAl"), out minimoObligatorioHoras);
            decimal.TryParse(_L_CierreCaja.ObtenerParametro("TiempMaxLibre"), out maximoLibreHoras);

            decimal minimoObligatorioMinutos = minimoObligatorioHoras * 60;
            decimal maximoLibreMinutos = maximoLibreHoras * 60;

            if (minutosTranscurridos < minimoObligatorioMinutos)
            {
                MostrarInformacion("El tiempo mínimo de descanso es de " + minimoObligatorioMinutos +
                                   " min y no se ha cumplido. No puede marcar asistencia");
                return false;
            }

            if (minutosTranscurridos < maximoLibreMinutos)
            {
                MostrarInformacion("El tiempo mínimo para volver a marcar la entrada al sistema es de " +
                                   maximoLibreMinutos + " min." + Environment.NewLine +
                                   "Para poder marcar asistencia debe ser autorizado por un gerente de tienda");

                using (var frm = new FrmClaveGerente())
                {
                    frm.ShowDialog();
                    if (string.IsNullOrEmpty(frm.RetornoClave()))
                        return false;
                }
            }

            return true;
        }

        private bool AsistenciaCompleta(DataTable asistencia)
        {
            if (asistencia.Rows.Count == 0)
                return false;

            DataRow fila = asistencia.Rows[0];
            return TieneValor(fila["HORAENTRADAT1"]) &&
                   TieneValor(fila["HORASALIDAT1"]) &&
                   TieneValor(fila["HORAENTRADAT2"]) &&
                   TieneValor(fila["HORASALIDAT2"]);
        }

        private static bool TieneValor(object valor)
        {
            return valor != null && valor != DBNull.Value && !string.IsNullOrWhiteSpace(valor.ToString());
        }

        private string ObtenerTextoLogin()
        {
            string login = txtLogin.Text.Trim();
            return login == PLACEHOLDER_LOGIN ? string.Empty : login;
        }

        private string ObtenerTextoPassword()
        {
            string password = txtPassword.Text;
            return password == PLACEHOLDER_PASSWORD ? string.Empty : password;
        }

        private void MostrarError(string mensaje)
        {
            FrmMensajes.MostrarError(mensaje);
        }

        private void MostrarInformacion(string mensaje)
        {
            FrmMensajes.MostrarInformacion(mensaje);
        }
    }
}
