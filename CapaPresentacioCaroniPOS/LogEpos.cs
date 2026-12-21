using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Text;
using Script;

namespace CapaVisual_Login
{
    /// <summary>
    /// Registro de eventos y errores de ePOS en un archivo de texto.
    /// Pensado para diagnosticar fallas de conexión en cajas donde no hay consola.
    ///
    /// - Nunca lanza excepciones: si no puede escribir, se calla.
    /// - Ubicación: primero junto al ejecutable (Logs), luego %ProgramData%,
    ///   %LocalAppData% y por último %TEMP%. La primera carpeta escribible gana.
    /// - Un archivo por día: EPOS_Errores_AAAAMMDD.log
    /// - La contraseña de la cadena de conexión siempre se enmascara.
    /// </summary>
    public static class LogEpos
    {
        private static readonly object _candado = new object();
        private static string _carpeta;

        /// <summary>Carpeta donde se está escribiendo el log.</summary>
        public static string Carpeta
        {
            get
            {
                if (_carpeta == null) _carpeta = ResolverCarpeta();
                return _carpeta;
            }
        }

        /// <summary>Ruta completa del archivo de log del día.</summary>
        public static string RutaArchivo
        {
            get { return Path.Combine(Carpeta, "EPOS_Errores_" + DateTime.Now.ToString("yyyyMMdd") + ".log"); }
        }

        private static string ResolverCarpeta()
        {
            List<string> candidatas = new List<string>();
            candidatas.Add(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs"));
            candidatas.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), @"EPOS\Logs"));
            candidatas.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"EPOS\Logs"));
            candidatas.Add(Path.Combine(Path.GetTempPath(), @"EPOS\Logs"));
            candidatas.Add(Path.GetTempPath());

            foreach (string c in candidatas)
            {
                try
                {
                    if (!Directory.Exists(c)) Directory.CreateDirectory(c);
                    string prueba = Path.Combine(c, "prueba_" + Guid.NewGuid().ToString("N") + ".tmp");
                    File.WriteAllText(prueba, "ok");
                    File.Delete(prueba);
                    return c;
                }
                catch
                {
                    // carpeta no escribible: se prueba la siguiente
                }
            }
            return Path.GetTempPath();
        }

        /// <summary>Deja una línea informativa (arranque correcto, conexión OK, etc.).</summary>
        public static void Info(string contexto, string detalle = null)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("==================== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ====================");
                sb.AppendLine("Nivel    : INFO");
                sb.AppendLine("Contexto : " + contexto);
                if (!string.IsNullOrEmpty(detalle)) sb.AppendLine("Detalle  : " + detalle);
                sb.AppendLine("Equipo   : " + Environment.MachineName + " / " + Environment.UserName);
                sb.AppendLine("Version  : " + VersionAplicacion() + "   (actualizador " + VersionActualizador() + ")");
                sb.AppendLine("Config   : " + ArchivoConfiguracion());
                sb.AppendLine("Conexion : " + CadenaConexionEnmascarada());
                Escribir(sb.ToString());
            }
            catch
            {
                // el log nunca debe romper la aplicación
            }
        }

        /// <summary>
        /// Registra una excepción con todo el detalle y devuelve el diagnóstico
        /// adicional (texto corto) para poder mostrarlo en pantalla.
        /// </summary>
        public static string Registrar(string contexto, Exception ex)
        {
            string diagnostico = null;
            try
            {
                SqlException sqle = BuscarSqlException(ex);
                if (sqle != null)
                {
                    try { diagnostico = DiagnosticoAdicional(sqle); }
                    catch (Exception e2) { diagnostico = "(no se pudo completar el diagnostico: " + e2.Message + ")"; }
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("==================== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ====================");
                sb.AppendLine("Nivel    : ERROR");
                sb.AppendLine("Contexto : " + contexto);
                sb.AppendLine("Equipo   : " + Environment.MachineName + " / " + Environment.UserName);
                sb.AppendLine("Proceso  : " + ProcesoActual());
                sb.AppendLine("Version  : " + VersionAplicacion() + "   (actualizador " + VersionActualizador() + ")");
                sb.AppendLine("Windows  : " + Environment.OSVersion.VersionString);
                sb.AppendLine(".NET     : " + Environment.Version);
                sb.AppendLine("Config   : " + ArchivoConfiguracion());
                sb.AppendLine("Conexion : " + CadenaConexionEnmascarada());
                sb.AppendLine("--- Excepcion ---");
                sb.AppendLine(Describir(ex, string.Empty));
                if (!string.IsNullOrEmpty(diagnostico))
                {
                    sb.AppendLine("--- Diagnostico ---");
                    sb.AppendLine(diagnostico);
                }
                Escribir(sb.ToString());
            }
            catch
            {
                // el log nunca debe romper la aplicación
            }
            return diagnostico;
        }

        private static void Escribir(string bloque)
        {
            lock (_candado)
            {
                try
                {
                    File.AppendAllText(RutaArchivo, bloque, Encoding.UTF8);
                }
                catch
                {
                    // último recurso: intentar en TEMP
                    try
                    {
                        File.AppendAllText(Path.Combine(Path.GetTempPath(), "EPOS_Errores.log"), bloque, Encoding.UTF8);
                    }
                    catch
                    {
                    }
                }
            }
        }

        private static string Describir(Exception ex, string sangria)
        {
            if (ex == null) return sangria + "(sin excepcion)";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(sangria + "Tipo     : " + ex.GetType().FullName);
            sb.AppendLine(sangria + "Mensaje  : " + ex.Message);

            SqlException sqle = ex as SqlException;
            if (sqle != null)
            {
                sb.AppendLine(sangria + "Numero   : " + sqle.Number + "   Clase: " + sqle.Class + "   Estado: " + sqle.State);
                sb.AppendLine(sangria + "Servidor : " + sqle.Server);
                try { sb.AppendLine(sangria + "Procedim.: " + sqle.Procedure + "   Linea: " + sqle.LineNumber); } catch { }
                if (sqle.Errors != null)
                {
                    for (int i = 0; i < sqle.Errors.Count; i++)
                    {
                        sb.AppendLine(sangria + "  [" + i + "] #" + sqle.Errors[i].Number + " " + sqle.Errors[i].Message);
                    }
                }
            }

            if (ex.InnerException != null)
            {
                sb.AppendLine(sangria + "--- InnerException ---");
                sb.Append(Describir(ex.InnerException, sangria + "  "));
            }

            if (!string.IsNullOrEmpty(ex.StackTrace))
            {
                sb.AppendLine(sangria + "--- StackTrace ---");
                sb.AppendLine(sangria + ex.StackTrace);
            }
            return sb.ToString();
        }

        private static SqlException BuscarSqlException(Exception ex)
        {
            Exception actual = ex;
            while (actual != null)
            {
                SqlException sqle = actual as SqlException;
                if (sqle != null) return sqle;
                actual = actual.InnerException;
            }
            return null;
        }

        /// <summary>Traduce el número de error de SQL a una causa probable, en una línea.</summary>
        public static string Pista(Exception ex)
        {
            SqlException sqle = BuscarSqlException(ex);
            if (sqle == null) return "Error no relacionado con SQL Server.";

            switch (sqle.Number)
            {
                case 4060:
                    return "La base de datos indicada no existe en ese servidor o el usuario no tiene acceso.";
                case 18456:
                    return "Usuario o contrasena de SQL rechazados.";
                case 18452:
                    return "El servidor solo acepta autenticacion de Windows y la aplicacion usa usuario SQL.";
                case 26:
                case 40:
                    return "No se encontro la instancia: puerto dinamico o SQL Browser bloqueado.";
                case 53:
                    return "No se encontro el servidor: problema de red o de nombre (DNS).";
                case 233:
                case 10054:
                case 10061:
                    return "El servidor rechazo o corto la conexion (firewall, TLS o servicio detenido).";
                case -2:
                    return "Tiempo de espera agotado: no hay ruta de red hasta el servidor.";
                case -1:
                    return "No se pudo conectar al servidor (red, firewall o instancia apagada).";
                default:
                    if (sqle.Message.IndexOf("SSL", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        sqle.Message.IndexOf("algoritmo", StringComparison.OrdinalIgnoreCase) >= 0)
                        return "El cliente y el servidor no acuerdan el protocolo TLS.";
                    return "Error de SQL Server #" + sqle.Number + ".";
            }
        }

        /// <summary>
        /// Prueba adicional: si el login llega al servidor (base master), lista si la base
        /// existe y si el usuario tiene acceso. Todo con tiempo de espera corto.
        /// </summary>
        private static string DiagnosticoAdicional(SqlException ex)
        {
            StringBuilder sb = new StringBuilder();
            string cadena = CadenaConexion();
            if (string.IsNullOrEmpty(cadena))
                return "No existe la cadena de conexion 'Epos' en el archivo de configuracion.";

            SqlConnectionStringBuilder b;
            try { b = new SqlConnectionStringBuilder(cadena); }
            catch (Exception e) { return "La cadena de conexion no es valida: " + e.Message; }

            string baseDatos = b.InitialCatalog;
            sb.AppendLine("Base configurada  : " + baseDatos);
            sb.AppendLine("Servidor          : " + b.DataSource);
            sb.AppendLine("Usuario           : " + b.UserID);
            sb.AppendLine("Pista             : " + Pista(ex));
            sb.AppendLine();

            if (string.IsNullOrEmpty(baseDatos) || string.Equals(baseDatos, "master", StringComparison.OrdinalIgnoreCase))
            {
                sb.AppendLine("No se puede profundizar: la base configurada es master o esta vacia.");
                return sb.ToString();
            }

            SqlConnectionStringBuilder bMaster = new SqlConnectionStringBuilder(cadena);
            bMaster.InitialCatalog = "master";
            bMaster.ConnectTimeout = 5;

            SqlConnection cn = null;
            try
            {
                cn = new SqlConnection(bMaster.ConnectionString);
                cn.Open();
                sb.AppendLine("Prueba a master   : OK (el servidor responde con estas credenciales)");

                using (SqlCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "SELECT HAS_DBACCESS(@bd)";
                    cmd.Parameters.AddWithValue("@bd", baseDatos);
                    object r = cmd.ExecuteScalar();
                    if (r == null || r == DBNull.Value)
                        sb.AppendLine("HAS_DBACCESS      : NULL (la base no existe)");
                    else if (Convert.ToInt32(r) == 1)
                        sb.AppendLine("HAS_DBACCESS      : 1 (la base existe y el usuario tiene acceso) -> la falla es de otra indole");
                    else
                        sb.AppendLine("HAS_DBACCESS      : 0 (la base existe pero el usuario NO tiene acceso)");
                }

                using (SqlCommand cmd = cn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM sys.databases WHERE name = @bd";
                    cmd.Parameters.AddWithValue("@bd", baseDatos);
                    sb.AppendLine("Existe la base    : " + (Convert.ToInt32(cmd.ExecuteScalar()) > 0 ? "SI" : "NO"));
                }

                using (SqlCommand cmd = cn.CreateCommand())
                {
                    string prefijo = baseDatos.Length >= 5 ? baseDatos.Substring(0, 5) : baseDatos;
                    cmd.CommandText = "SELECT name FROM sys.databases WHERE name LIKE @p ORDER BY name";
                    cmd.Parameters.AddWithValue("@p", prefijo + "%");
                    StringBuilder nombres = new StringBuilder();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            if (nombres.Length > 0) nombres.Append(", ");
                            nombres.Append(Convert.ToString(dr["name"]));
                        }
                    }
                    sb.AppendLine("Bases parecidas   : " + (nombres.Length == 0 ? "(ninguna)" : nombres.ToString()));
                }
            }
            catch (SqlException exMaster)
            {
                sb.AppendLine("Prueba a master   : FALLA (el servidor no es alcanzable con estas credenciales)");
                sb.AppendLine("  Error maestro   : #" + exMaster.Number + " " + exMaster.Message);
                sb.AppendLine("  Conclusion      : el problema es de servidor/red/credenciales, no de la base.");
            }
            catch (Exception exMaster)
            {
                sb.AppendLine("Prueba a master   : FALLA (" + exMaster.Message + ")");
            }
            finally
            {
                if (cn != null)
                {
                    try { if (cn.State == System.Data.ConnectionState.Open) cn.Close(); } catch { }
                    cn.Dispose();
                }
            }
            return sb.ToString();
        }

        /// <summary>Cadena de conexión sin la contraseña, para poder pegarla en un correo.</summary>
        public static string CadenaConexionEnmascarada()
        {
            string cadena = CadenaConexion();
            if (string.IsNullOrEmpty(cadena)) return "(sin cadena 'Epos' en el config)";
            string oculta = System.Text.RegularExpressions.Regex.Replace(
                cadena,
                "(?i)(password|pwd)\\s*=\\s*[^;]*",
                "$1=*****");
            return oculta;
        }

        private static string CadenaConexion()
        {
            try
            {
                ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["Epos"];
                return cs == null ? null : cs.ConnectionString;
            }
            catch
            {
                return null;
            }
        }

        private static string ArchivoConfiguracion()
        {
            try
            {
                return AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
            }
            catch
            {
                return "(desconocido)";
            }
        }

        private static string ProcesoActual()
        {
            try
            {
                return Assembly.GetEntryAssembly() == null
                    ? AppDomain.CurrentDomain.FriendlyName
                    : Assembly.GetEntryAssembly().Location;
            }
            catch
            {
                return AppDomain.CurrentDomain.FriendlyName;
            }
        }

        private static string VersionAplicacion()
        {
            try
            {
                Assembly ensamblado = Assembly.GetEntryAssembly();
                if (ensamblado == null) return "(desconocida)";
                return ensamblado.GetName().Version.ToString();
            }
            catch
            {
                return "(desconocida)";
            }
        }

        /// <summary>
        /// Versión del ensamblado Script (actualizador): es el número que se maneja
        /// como versión de la liberación de ePOS (1.0.1.8, 1.0.1.9, ...).
        /// </summary>
        private static string VersionActualizador()
        {
            try
            {
                Assembly ensamblado = typeof(V_Actualizar).Assembly;
                return ensamblado.GetName().Version.ToString();
            }
            catch
            {
                return "(desconocida)";
            }
        }
    }
}
