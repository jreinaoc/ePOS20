using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CapaDatos.DetalleOrden_Datos;

namespace CapaDatos.CierreCaja_Datos
{
    public class D_CierreCaja
    {
        Conexion.Conexion cn = new Conexion.Conexion();
        private D_DetalleOrden _D_DetalleOrden = new D_DetalleOrden();
        public DataTable ChequeaFacturasdelDia(string fecha, string usuario, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_CHEQUEAFACTURASDELDIA";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Fecha", fecha);
                cmd.Parameters.AddWithValue("@user", usuario);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable ORDSERVCRITERIOSVARIOS(string bandera, string condicion, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_ORDSERVCRITERIOSVARIOS";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BANDERA", bandera);
                cmd.Parameters.AddWithValue("@CONDICION", condicion);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable CierreFueradeHorario(string codsuc, DateTime fechaIni, DateTime fechaFin, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_CPOS_GetCierreSucursal";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CodSuc", codsuc);
                cmd.Parameters.AddWithValue("@FechaIni", fechaIni);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);



                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public void  CierreSucursal_Observacion(string codsuc, DateTime DiaActivo, string UsuarioCreacion, string Observacion, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "pAdd_CierreSucursal";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Cod_Sucursal", codsuc);
                cmd.Parameters.AddWithValue("@fechaDiaActivo", DiaActivo);
                cmd.Parameters.AddWithValue("@fechaCrea", DiaActivo);
                cmd.Parameters.AddWithValue("@USER_Crea", UsuarioCreacion);
                cmd.Parameters.AddWithValue("@Observacion", Observacion);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
            }
        }

        public DataTable CierrePuntodeVenta(string codsuc, string codBanco, string nroLote, DateTime fecha, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_CPOS_GetCierrePtoVta";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CodSuc", codsuc);
                cmd.Parameters.AddWithValue("@CodBanco", codBanco);
                cmd.Parameters.AddWithValue("@NroLote", nroLote);
                cmd.Parameters.AddWithValue("@Fecha", fecha);

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable ObtienePuntosdeVenta(string codPunto, DateTime fecha, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_CPOS_GetPuntosVta";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CodPunto", codPunto);
                cmd.Parameters.AddWithValue("@Fecha", fecha);
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable AgregaPuntosdeVenta(string codBanco, string tipo, DateTime fecha, string nroLote, decimal manualTarjCredito, decimal manualTarjCreditoAmex,
        decimal manualTarjDebito, decimal manualTarjOtros, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "pAddCierrePtoVta";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CodPunto", codBanco);
                cmd.Parameters.AddWithValue("@Tipo", tipo);
                cmd.Parameters.AddWithValue("@Fecha", fecha);
                cmd.Parameters.AddWithValue("@NroLote", nroLote);
                cmd.Parameters.AddWithValue("@ManualTarjCredito", manualTarjCredito);
                cmd.Parameters.AddWithValue("@ManualTarjCreditoAmex", manualTarjCreditoAmex);
                cmd.Parameters.AddWithValue("@ManualTarjDebito", manualTarjDebito);
                cmd.Parameters.AddWithValue("@ManualTarjOtros", manualTarjOtros);
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable ObtineneCambioCierre(DateTime fecha, string codSuc, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "pGetCambioCierre";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Fecha", fecha);
                cmd.Parameters.AddWithValue("@CodSuc", codSuc);



                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable AgregaReferenciaCambioCierre(string codSuc, string orden, string referencia, string bancoEmisor, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "pGetCambioCierre";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CodSuc", codSuc);
                cmd.Parameters.AddWithValue("@NroOs", orden);
                cmd.Parameters.AddWithValue("@Referencia", referencia);
                cmd.Parameters.AddWithValue("@BancoEmisor", bancoEmisor);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable ObtieneBancosPagoMovil(string codSuc, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "pGetCargoBancoPagomovil";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@suc", codSuc);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable AgregaReferenciaPagoMovil(string codSuc, string nroOs, string referencia, string bancoEmisor, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "pAddReferenciaCambio";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CodSuc", codSuc);
                cmd.Parameters.AddWithValue("@NroOs", nroOs);
                cmd.Parameters.AddWithValue("@Referencia", referencia);
                cmd.Parameters.AddWithValue("@BancoEmisor", bancoEmisor);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable VerificaAsistenciaPendiente(string fecha, string tipoAsis, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "pVerificoAsistenciaPend";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FECHA", fecha);
                cmd.Parameters.AddWithValue("@ASIS", "PEND");


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable ActualizaAsistencia(string fecha, string hora, string codEmp, string usuario, string TIPO_HORA, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "pUpdHoraSalidaAsistencia2";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FECHA", fecha);
                cmd.Parameters.AddWithValue("@HORA", hora);
                cmd.Parameters.AddWithValue("@CODEMP", codEmp);
                cmd.Parameters.AddWithValue("@USER", usuario);
                cmd.Parameters.AddWithValue("@TIPO_HORA", TIPO_HORA);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }




        public DataTable ObtenerAsistenciaCarnet(string carnet, string fecha, string sucursal, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();
                cmd.CommandText = @"SELECT COD_USR, COD_SUCURSAL, COD_EMPLEADO, FECHA, ASIS_DIA,
                                           HORAENTRADAT1, HORASALIDAT1, HORAENTRADAT2, HORASALIDAT2,
                                           HORAENTRADAT3, HORASALIDAT3
                                    FROM TB_ASISTENCIA
                                    WHERE COD_EMPLEADO = @Carnet AND FECHA = @Fecha AND COD_SUCURSAL = @Sucursal";
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@Carnet", carnet);
                cmd.Parameters.AddWithValue("@Fecha", fecha);
                cmd.Parameters.AddWithValue("@Sucursal", sucursal);

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;
            }
            catch (Exception ex)
            {
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public bool InsertarAsistenciaManual(string codUsr, string sucursal, string carnet, string fecha,
            string asisDia, string horaEntrada, string usuarioCrea, SqlCommand command = null)
        {
            SqlConnection connection = null;
            try
            {
                SqlCommand cmd;
                if (command == null)
                {
                    connection = cn.LeerCadena();
                    cmd = connection.CreateCommand();
                }
                else
                {
                    cmd = command;
                }
                cmd.Parameters.Clear();

                // El INSERT vive ahora en el SP (Scripts\SP_CPOS_InsertarAsistenciaManual.sql).
                // @CodUsr es el usuario logueado en la caja (sesion), NO el del empleado
                // que marca: el SP resuelve el COD_USR real por COD_EMPLEADO en TB_USUARIO.
                cmd.CommandText = "SP_CPOS_InsertarAsistenciaManual";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CodUsr", codUsr);
                cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                cmd.Parameters.AddWithValue("@Carnet", carnet);
                cmd.Parameters.AddWithValue("@Fecha", fecha);
                cmd.Parameters.AddWithValue("@AsisDia", asisDia);
                cmd.Parameters.AddWithValue("@HoraEntrada", horaEntrada);
                cmd.Parameters.AddWithValue("@UserCrea", usuarioCrea);
                cmd.Parameters.AddWithValue("@FecCrea", DateTime.Today);

                // El SP usa SET NOCOUNT ON, asi que ExecuteNonQuery devuelve -1.
                // Las filas afectadas llegan por el parametro de salida @Filas.
                SqlParameter pFilas = cmd.Parameters.Add("@Filas", SqlDbType.Int);
                pFilas.Direction = ParameterDirection.Output;

                cmd.ExecuteNonQuery();

                int filas = 0;
                if (pFilas.Value != null && pFilas.Value != DBNull.Value)
                    filas = Convert.ToInt32(pFilas.Value);

                cmd.Parameters.Clear();
                return filas > 0;
            }
            catch (Exception ex)
            {
                EscribirLog(ex.Message.ToString());
                return false;
            }
            finally
            {
                if (connection != null)
                    connection.Close();
            }
        }

        public bool ActualizarHoraAsistencia(string columna, string hora, string sucursal,
            string carnet, string fecha, string usuarioMod, SqlCommand command = null)
        {
            SqlConnection connection = null;
            try
            {
                string[] columnasPermitidas = { "HORASALIDAT1", "HORAENTRADAT2", "HORASALIDAT2" };
                if (Array.IndexOf(columnasPermitidas, columna) < 0)
                    return false;

                SqlCommand cmd;
                if (command == null)
                {
                    connection = cn.LeerCadena();
                    cmd = connection.CreateCommand();
                }
                else
                {
                    cmd = command;
                }
                cmd.Parameters.Clear();
                // El marcaje se identifica por sucursal + carnet + fecha. No se filtra
                // por COD_USR: el de la fila es el del empleado (lo resuelve el SP de
                // insercion desde TB_USUARIO), no el del usuario logueado en la caja.
                cmd.CommandText = $@"UPDATE TB_ASISTENCIA
                                     SET {columna} = @Hora, ASIS_Fec_Mod = @FecMod, USER_Mod = @UserMod
                                     WHERE COD_SUCURSAL = @Sucursal
                                       AND COD_EMPLEADO = @Carnet
                                       AND FECHA = @Fecha";
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@Hora", hora);
                cmd.Parameters.AddWithValue("@FecMod", DateTime.Today);
                cmd.Parameters.AddWithValue("@UserMod", usuarioMod);
                cmd.Parameters.AddWithValue("@Sucursal", sucursal);
                cmd.Parameters.AddWithValue("@Fecha", fecha);
                cmd.Parameters.AddWithValue("@Carnet", carnet);

                int rows = cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
                return rows > 0;
            }
            catch (Exception ex)
            {
                EscribirLog(ex.Message.ToString());
                return false;
            }
            finally
            {
                if (connection != null)
                    connection.Close();
            }
        }

        public string VerificarUltimaSalida(string codUsr, SqlCommand command = null)
        {
            SqlConnection connection = null;
            try
            {
                SqlCommand cmd;
                if (command == null)
                {
                    connection = cn.LeerCadena();
                    cmd = connection.CreateCommand();
                }
                else
                {
                    cmd = command;
                }
                cmd.Parameters.Clear();
                cmd.CommandText = "SP_VERIFICA_ULTIMA_SALIDA";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Usuario", codUsr);

                object result = cmd.ExecuteScalar();
                cmd.Parameters.Clear();
                return result == null ? "1" : Convert.ToString(result);
            }
            catch (Exception ex)
            {
                EscribirLog(ex.Message.ToString());
                return "1";
            }
            finally
            {
                if (connection != null)
                    connection.Close();
            }
        }

        public DataTable ConsultaOsDia(DateTime fecha, string suc, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_CONSULTAOSDIA";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@fecha", fecha);
                cmd.Parameters.AddWithValue("@suc", suc);



                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable ModificaVendedor(string order, string codEmpleadoNew, string usuario, string Suc, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_MODIFICACODVENDEDOR";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Orden", order);
                cmd.Parameters.AddWithValue("@CodEmpleadoNuevo", codEmpleadoNew);
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@suc", Suc);



                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataSet CierreDeCaja(DateTime fecha, string codSucursal, decimal M_TotalIngresos, decimal M_Efectivo, decimal M_Cheques,
            decimal M_Cupones, decimal M_TicketsSalud, decimal M_TicketsSaludEfec, decimal M_TarjetaC, decimal M_TarjetaD, decimal M_NotaCredito,
            decimal M_Credito, decimal M_Reintegro, decimal M_Gastos, decimal M_Financiamiento, decimal M_NotaDevolucion, decimal M_OrdenPago,
            decimal M_IVARetenido, decimal M_ISRLRetenido, decimal M_Transferencia, decimal M_Vuelto, string M_Observacion, string M_Usuario,
            bool cierreParcial, bool trabajaDomingos, string userEntrega, string userRecibe, decimal M_ImpuestoMunicipal, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_CierreDeCaja";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Fecha", fecha);
                cmd.Parameters.AddWithValue("@CodSucursal", codSucursal);
                cmd.Parameters.AddWithValue("@MTotalIngresos", M_TotalIngresos);
                cmd.Parameters.AddWithValue("@MEfectivo", M_Efectivo);
                cmd.Parameters.AddWithValue("@MCheques", M_Cheques);
                cmd.Parameters.AddWithValue("@MCupones", M_Cupones);
                cmd.Parameters.AddWithValue("@MTicketsSalud", M_TicketsSalud);
                cmd.Parameters.AddWithValue("@MTicketsSaludEfec", M_TicketsSaludEfec);
                cmd.Parameters.AddWithValue("@MTarjetaC", M_TarjetaC);
                cmd.Parameters.AddWithValue("@MTarjetaD", M_TarjetaD);
                cmd.Parameters.AddWithValue("@MNotaCredito", M_NotaCredito);
                cmd.Parameters.AddWithValue("@MCredito", M_Credito);
                cmd.Parameters.AddWithValue("@MReintegro", M_Reintegro);
                cmd.Parameters.AddWithValue("@MGastos", M_Gastos);
                cmd.Parameters.AddWithValue("@MFinanciamiento", M_Financiamiento);
                cmd.Parameters.AddWithValue("@MNotaDevolucion", M_NotaDevolucion);
                cmd.Parameters.AddWithValue("@MOrdenPago", M_OrdenPago);
                cmd.Parameters.AddWithValue("@MIVARetenido", M_IVARetenido);
                cmd.Parameters.AddWithValue("@MISLRRetenido", M_ISRLRetenido);
                cmd.Parameters.AddWithValue("@MTransferencia", M_Transferencia);
                cmd.Parameters.AddWithValue("@MVuelto", M_Vuelto);
                cmd.Parameters.AddWithValue("@MObservacion", M_Observacion);
                cmd.Parameters.AddWithValue("@MUsuario", M_Usuario);
                cmd.Parameters.AddWithValue("@CierreParcial", cierreParcial);
                cmd.Parameters.AddWithValue("@TrabajaDomingos", trabajaDomingos);
                cmd.Parameters.AddWithValue("@UserEntrega", userEntrega);
                cmd.Parameters.AddWithValue("@UserRecibe", userRecibe);
                cmd.Parameters.AddWithValue("@M_ImpuestoMunicipal", M_ImpuestoMunicipal);


                DataSet dt = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable ActualizarParamCierreCaja(string suc, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "pUpdateParamCierreCaja";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SUC", suc);



                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable DesbloqueSistema(string bloqueo, string sucursal, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_DES_BLOQUEASISTEMA";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Bloqueo", bloqueo);
                cmd.Parameters.AddWithValue("@sucursal", sucursal);



                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable ActualizarFacturas(string sucursal, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                // VERIFICAR COMANDO - EN VARIABLES
                string commandText = cmd.CommandText;
                string commandType = cmd.CommandType.ToString();
                string connectionState = cmd.Connection?.State.ToString();
                cmd.Parameters.Clear();
                cmd.CommandText = "";

                cmd.CommandText = "SP_ACTUALIZAFACTURAS01";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Sucursal", sucursal);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable LibroVenta(DateTime fechaIni, DateTime fechaFin, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_LIBRO_VENTA";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaIni", fechaIni);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable InventarioFaltante(DateTime diaFact, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "pAddMovInventarioFaltante";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DIAFACT", diaFact);

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable ObtieneUsuarios(string suc, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_CPOS_GETUSUARIOS";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@suc", suc);

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable ObtienePagosCierreCaja(string codSuc, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_CPOS_GET_TIPOPAGO";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@suc", codSuc);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable GeneraInvenvioTXT(string codSuc, string fechaCierre, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "pInvenvioMontajetxt";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CODSUCURSAL", codSuc);
                cmd.Parameters.AddWithValue("@FECHACIERRE", fechaCierre);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable CreaAcc(DateTime fecha, int nroDias, string sucursal, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_CREAACC_NEW";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaProc", fecha);
                cmd.Parameters.AddWithValue("@Numerodiasatras", nroDias);
                cmd.Parameters.AddWithValue("@Sucursal", sucursal);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable ObtieneTablasAcc(string tabla, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_CPOS_pGetAccTabla";
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Tabla", tabla);


                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataSet ObtieneAsistenciaPendiente(string fecha, string codUsuario, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_CPOS_GetAsistenciaPend";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FECHA", fecha);
                cmd.Parameters.AddWithValue("@CODUSER", codUsuario);
                cmd.Parameters.AddWithValue("@CodSucursal", _D_DetalleOrden.TB_PARAMETRO("SucursalId"));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet dts = new DataSet();
                da.Fill(dts);
                cmd.Parameters.Clear();
                return dts;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public static void EscribirLog(string mensaje)
        {
            string ruta = "log.txt";
            string entrada = $"[{DateTime.Now}] {mensaje}";
            System.IO.File.AppendAllText(ruta, entrada + Environment.NewLine);
        }

        public DataTable RelacionMonedaEx(string fechaIni, string fechaFin, string codsuc, string docum, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "pGetRepRelacMonedaEx_MontoConfirma";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FechaIni", fechaIni);
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin);
                cmd.Parameters.AddWithValue("@Sucursal", codsuc);
                cmd.Parameters.AddWithValue("@Docum", docum);

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }

        public DataTable FechasTrnSol(string codsuc, SqlCommand command = null)
        {
            try
            {
                if (command == null)
                {
                    SqlConnection connection = cn.LeerCadena();
                    command = connection.CreateCommand();
                }
                SqlCommand cmd = command;
                cmd.Parameters.Clear();

                cmd.CommandText = "SP_CPOS_GetFechasTrnSol";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CODSUC", codsuc);

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                cmd.Parameters.Clear();
                return dt;

            }
            catch (Exception ex)
            {
                string Error = string.Format("Error: {0}", ex.Message);
                EscribirLog(ex.Message.ToString());
                return null;
            }
        }





    }
}
