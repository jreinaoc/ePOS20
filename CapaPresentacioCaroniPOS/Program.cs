using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using CapaDatos.DetalleOrden_Datos;
using Script;
using System.Data.SqlClient;


namespace CapaVisual_Login
{
    public class Program
    {
        public static D_DetalleOrden _D_DetalleOrden = new D_DetalleOrden();
        public static V_Actualizar V_Actualizar = new V_Actualizar();
       

        static Mutex mutex = null;

        [STAThread]
        static void Main()
        {
            // 1. Configurar estilos de Windows Forms SIEMPRE al inicio
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1.1. Registrar manejadores globales: cualquier error queda en el archivo de log
            Application.ThreadException += (s, e) => LogEpos.Registrar("Interfaz de usuario (ThreadException)", e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => LogEpos.Registrar("Error no controlado (AppDomain)", e.ExceptionObject as Exception);

            // 2. Declarar el formulario FUERA del try para que sea accesible en el catch
            FrmMensajes _FrmMensajes = new FrmMensajes();

            try
            {
                // Deja rastro del arranque: equipo, version, config y cadena (sin contraseña)
                LogEpos.Info("Inicio de la aplicación");

                // Si falta la cadena de conexión, avisar con un mensaje claro
                // (antes terminaba en NullReferenceException y "Error de inicio")
                if (ConfigurationManager.ConnectionStrings["Epos"] == null)
                {
                    LogEpos.Registrar("Configuración", new ConfigurationErrorsException(
                        "No existe la cadena de conexión 'Epos' en el archivo de configuración."));

                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("No se pudo conectar a la base de datos:");
                    _FrmMensajes.ShowDialog();

                    MessageBox.Show(
                        "El archivo de configuración no tiene la cadena de conexión 'Epos'.\n\n" +
                        "Archivo en uso:\n" + AppDomain.CurrentDomain.SetupInformation.ConfigurationFile,
                        "Conexión ePOS",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                const string appName = "APP_EPOS_2_0";
                bool createdNew;

                mutex = new Mutex(true, appName, out createdNew);

                // Intento de conexión a Base de Datos
                string ValidaInstancia = _D_DetalleOrden.TB_PARAMETRO("ValidaInstancia");

                // Si llegamos acá, la conexión funcionó: queda registrado para comparar PCs
                LogEpos.Info("Conexión a la base de datos establecida");

                if (ValidaInstancia == "1" && !createdNew)
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("La aplicación ya está en ejecución");
                    _FrmMensajes.ShowDialog();
                    return;
                }

                if (!V_Actualizar.ObtieneVersionActualizada())
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("Script desactualizado");
                    _FrmMensajes.ShowDialog();
                    return;
                }

                Application.Run(new FrmLoguin());
            }
            catch (SqlException ex)
            {
                // Se captura la falla de conexión a BD y se registra el detalle completo
                string diagnostico = LogEpos.Registrar("Conexión a la base de datos", ex);

                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("No se pudo conectar a la base de datos:");
                _FrmMensajes.ShowDialog();

                MostrarDetalleConexion(ex, diagnostico);
            }
            catch (Exception ex)
            {
                LogEpos.Registrar("Inicio de la aplicación", ex);

                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje($"Error de inicio:\n{ex.Message}");
                _FrmMensajes.ShowDialog();
            }
        }

        /// <summary>
        /// Muestra en pantalla la causa real de la falla de conexión.
        /// Antes el aviso era genérico y desde la caja no se podía saber qué pasaba.
        /// El detalle completo queda además en el archivo de log.
        /// </summary>
        private static void MostrarDetalleConexion(SqlException ex, string diagnostico)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(LogEpos.Pista(ex));
                sb.AppendLine();
                sb.AppendLine("Error #" + ex.Number + ": " + ex.Message);

                string baseDatos = "";
                string servidor = ex.Server;
                try
                {
                    ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["Epos"];
                    if (cs != null && !string.IsNullOrEmpty(cs.ConnectionString))
                    {
                        SqlConnectionStringBuilder b = new SqlConnectionStringBuilder(cs.ConnectionString);
                        baseDatos = b.InitialCatalog;
                        if (string.IsNullOrEmpty(servidor)) servidor = b.DataSource;
                    }
                }
                catch
                {
                }

                sb.AppendLine();
                sb.AppendLine("Servidor: " + servidor);
                sb.AppendLine("Base    : " + baseDatos);

                if (!string.IsNullOrEmpty(diagnostico))
                {
                    sb.AppendLine();
                    sb.Append(diagnostico);
                }

                sb.AppendLine();
                sb.AppendLine("Detalle completo en:");
                sb.AppendLine(LogEpos.RutaArchivo);

                MessageBox.Show(sb.ToString(), "Detalle de la conexión ePOS",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch
            {
                // si falla el aviso, el log ya quedó escrito
            }
        }
    }
}
