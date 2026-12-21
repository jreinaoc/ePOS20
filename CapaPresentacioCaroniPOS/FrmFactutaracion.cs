using CapaDatos.DetalleOrden_Datos;
using CapaEntidades;
using CapaLogica.DetalleOrden_Logica;
using CapaLogica.Impresora_Fiscal;
using CapaLogica.Anulacion_Logica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaDatos.Inicio_Datos;
using CapaLogica.Login_Logica;
using CapaDatos.Anulacion;
using CapaLogica.DanaService_Logic;
using CapaDatos.DanaService_Datos;
using CapaLogica.ListaOrden_Logica;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using CapaDatos.Conexion;
using System.Threading;
using CapaLogica.CierreCaja_Logica;
using CapaLogica.Cashea_Logica;
using CapaLogica.GiftCard_Logica;
using CapaLogica; // Para ver a _logicaCashea
using CapaServiciosExternos.Modelos; // Para reconocer el tipo PointOfSale
using CapaLogica.CargarClientes_Logica;

namespace CapaVisual_Login
{
    public partial class FrmFacturacion : Form
    {
        private readonly L_Cashea _logicaCashea = new L_Cashea();
        // Colócalo junto a tus otras declaraciones de lógica en FrmFactutaracion.cs
        private readonly L_GiftCard _lGiftCard = new L_GiftCard();
        public FrmFacturacion()
        {
            InitializeComponent();
            ttMensaje.SetToolTip(this.btnExamen, "Examen");
            ttMensaje.SetToolTip(this.btnDetalleOrden, "Detalle de la orden");
            ttMensaje.SetToolTip(this.btnPrincipal, "Principal");


        }
        private int glbPuertoCOM = Convert.ToInt16(ConfigurationManager.AppSettings.Get("PuertoCOMimpresora"));

        L_Anulacion _LAnulacion = new L_Anulacion();
        public static FrmPrincipal _FrmPrincipal = new FrmPrincipal();
        public static FrmPrincipal GetInstancia()//para cargar formulario de busqueda de modelos
        {
            if (_FrmPrincipal == null)//sino se ha cargado el formulario buscar
            {
                _FrmPrincipal = new FrmPrincipal(); //que cree una nueva isndtancia del mismo
            }

            return _FrmPrincipal;

        }

        FrmMostarDeclaracion _FrmMostarDeclaracion = new FrmMostarDeclaracion();
        FrmRepOrden _FrmRepOrden = new FrmRepOrden();
        FrmRepOrdenTContact _FrmRepOrdenTContact = new FrmRepOrdenTContact();
        FrmMostrarReporte _FrmMostrarReporte = new FrmMostrarReporte();
        FrmRepContratGart _FrmRepContrat = new FrmRepContratGart();
        FrmAnulacion _FrmAnulacion = new FrmAnulacion();
        FrmClaveGerente _FrmClaveGerente = new FrmClaveGerente();
        D_Anulacion _D_Anulacion = new D_Anulacion();
        D_Dana _D_Dana = new D_Dana();
        L_DanaService _L_DanaService = new L_DanaService();
        FrmMostrarRep _FrmMostrarRep = new FrmMostrarRep();
        private L_CierreCaja _L_CierreCaja = new L_CierreCaja();
        private L_Cliente _L_Cliente = new L_Cliente();
        D_Inicio _D_Inicio = new D_Inicio();
        private L_Facturacion _L_Facturacion = new L_Facturacion();
        private L_ListaOrdenes _L_ListaOrdenes = new L_ListaOrdenes();
        private Impresora_Fiscal _Impresora_Fiscal = new Impresora_Fiscal();
        private FrmMensajes _FrmMensajes = new FrmMensajes();
        private D_DetalleOrden _D_DetalleOrden = new D_DetalleOrden();
        public DataTable Dt_Abonos = new DataTable();
        public DataTable Dt_Billetes = new DataTable();
        public DataTable Dt_PagoMovil = new DataTable();
        string ClienteAnterior;
        string CedulaAnterior;
        string TlfAnterior;
        string CorreoAnterior;
        public bool FalBod = false;
        bool MovInventarioo = false;
        private string Medio_Pago = "";
        private string mensaje = "";
        private string NumeroComprobanteFiscal = "";
        private string UltimoNumeroFacturaCancelado2;
        private bool FacturaManual;
        private bool ImprimirFacturaFiscall;
        private string TotalFacturaFiscal = "";
        private string NotaNumFactura = "";
        private string NotaNumOrden = "";
        private string NotaNumNota = "";
        private decimal NotaMontoAplicado = 0;
        private string NotaNumNotaDevolucion = "";
        private string PosicionInical = "";
        private string PosicionInicalNotaDevolucion = "";
        private string MotivoNota = "";
        private string MotivoNotaDevolucion = "";
        //--------colocar la referencia 
        private VmaxComVe.VmaxComClass objVmax = new VmaxComVe.VmaxComClass();
        private string Num_Factura = "";
        public bool ModoClaro = true;
        private bool rollbackRealizado = false;
        //---------AGREGADO POR Angel Hernandez para controlar ciertas funcionalidades del btn de eliminar pagos
        public bool HabEliminarPagos = false;

        ToolTip toolTip1 = new ToolTip();
        ToolTip toolTip2 = new ToolTip();
        public int CantAbonosPrevios = 0;
        public int idAbonoPagoMovil = 0;
        public string CedulaCtePagador;
        public string NombreCtePagador;
        // Cliente pagador que corresponde al convenio de alianza (008/009/010) del cliente
        // de la orden. Se guarda aparte porque el patron "guardar / cargar / restaurar" de
        // btnIngresar_Click restaura despues el valor previo de txtCedula y ese restore
        // dejaria sin efecto al pagador del convenio.
        public string CedulaCtePagadorAlianza;
        // Nombre del cliente pagador del convenio de alianza. Se guarda junto con la
        // cedula porque el patron "guardar / cargar / restaurar" de btnIngresar_Click
        // restaura la cedula y el nombre por separado: si solo se restaurara la cedula
        // del pagador quedaria el nombre del cliente de la orden (desincronizado).
        public string NombreCtePagadorAlianza;

        //private readonly string _cashea_Uuid_Caja = ConfigurationManager.AppSettings["Cashea_Uuid_Caja"];
        //private readonly string _cashea_Uuid_Caja = ConfigCashea.UuidCaja;

        private L_Cashea _L_Cashea = new L_Cashea();
        private int reintentosCashea = 0;
        int maxCantidadReintentosCahea;
        int segundosTotalesCashea = 300;
        string CasheainicialAPP;

        // Se activa cuando el SP detecta que la orden ya tiene una factura vigente.
        // Sirve para no postear la factura, no auditar 071 y no insertar la 'I' del reverso.
        private bool _facturaDuplicadaAbortada = false;

        // Variables de estado de la Gift Card a nivel de clase
        private decimal? _saldoGiftCardActual = null;
        private string _codigoGiftCardValidado = string.Empty;
        private int _idgiftCardWebValidado = 0;
        private decimal _montoAplicadoGiftCardValidado = 0;

        // Cache de la promocion Seguros Mercantil (259) para no consultar
        // la base de datos en cada tecla del campo N° Transferencia.
        private string _clavePromoSegurosMercantil = "";
        private bool _promoSegurosMercantilOrden = false;

        private void FrmDetalleOrden_Load(object sender, EventArgs e)
        {
            maxCantidadReintentosCahea = Convert.ToInt32(_D_DetalleOrden.TB_PARAMETRO("CantReintCashea"));
            LimpiaVariablesIdAbonoPagoMovil();
            tabControl.SelectTab(0);

            LimpiarGrid();
            _L_Facturacion.CargarTasa();

            GbxVentasDia.Size = new System.Drawing.Size(1048, 154);
            _L_Facturacion.ComboboxTipoMoneda(CbxMoneda);
            _L_Facturacion.LLenarComboboxPagos(CbxMetodosPago);
            _L_Facturacion.LLenarComboboxPagos(CbxMetodosPago2);
            FormatoTexbox();
            _L_Facturacion.CrearTabla(Dt_Abonos);
            _L_Facturacion.CrearTablaPagoMovil(Dt_PagoMovil);
            DgvAbonos.DataSource = Dt_Abonos;
            FormatoDataGrid();
            lbTasa.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round(Convert.ToDouble(TB_TASA_Dolar.Tasa), 2)).Replace(".", ",");
            _L_Facturacion.ComboboxTipoTarjeta(CbxTarjeta);
            DtpFecha.Text = DateTime.Now.ToShortDateString();
            //CbxMetodosPago.SelectedIndex = 2;
            TxtNumFact.Text = _D_DetalleOrden.ParametroSerieManual();

            // Monto de los billetes
            CbxBillete.Items.Add("20");
            CbxBillete.Items.Add("50");
            CbxBillete.Items.Add("100");
            _L_Facturacion.CrearTablaBilletes(Dt_Billetes);

            CargarConfiguracionCashea();
            CargarConfiguracionGiftCard();
        }

        public void ColorearStatus()
        {
            System.Drawing.Color colfact = System.Drawing.ColorTranslator.FromHtml("#84fb6c");
            System.Drawing.Color colabon = System.Drawing.ColorTranslator.FromHtml("#f59e51");
            System.Drawing.Color colporp = System.Drawing.ColorTranslator.FromHtml("#e9e9e9");
            System.Drawing.Color colanul = System.Drawing.ColorTranslator.FromHtml("#ff353a");
            System.Drawing.Color colrevers = System.Drawing.ColorTranslator.FromHtml("#ff1493");


            try
            {

                if (TxtStatus.Text == "Facturada")
                {
                    TxtStatus.BackColor = colfact;
                }

                if (TxtStatus.Text == "Anulada")
                {
                    TxtStatus.BackColor = colanul;
                }

                if (TxtStatus.Text == "Reversada")
                {
                    TxtStatus.BackColor = colrevers;
                }

                if (TxtStatus.Text == "Por pagar")
                {
                    TxtStatus.BackColor = colporp;
                }

                if (TxtStatus.Text == "Abonada")
                {
                    TxtStatus.BackColor = colabon;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Error: {0}", ex.Message), "Error inesperado");
            }
        }

        private DialogResult mostrarPregunta(string mensaje, string titulo)
        {
            return FrmMensajes.MostrarPregunta(mensaje, titulo);
        }

        private void mostrarError(string mensaje)
        {
            FrmMensajes.MostrarError(mensaje);
        }

        private void mostrarErrorAsistencia(string mensaje)
        {
            FrmMensajes.MostrarErrorAsistencia(mensaje);
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            //Validar que no haya sido facturada, para casos donde tienen 2 impresoras fiscales  y la emiten al mismo tiempo, sale por una pc/impresora y en la otra pc/impresora sale anulada y queda por pagar, cuando le vuelven a dar procesar debe validar que no fue facturada previamente
            _L_Facturacion.LLenarComboboxPagos(CbxMetodosPago);
            CedulaCtePagador = txtCedula.Text;
            NombreCtePagador = txtNombreCliente.Text ;
            CargarDatosOrden(TB_CAORDSER.NumOrdserv, TB_CAORDSER.Cod_DetVta, TB_CAORDSER.Revision);
            txtCedula.Text = CedulaCtePagador;
            txtNombreCliente.Text = NombreCtePagador;

            // El restore de arriba deja el valor que habia antes de recargar la orden. Si ese
            // valor es el mismo cliente de la orden (es decir, el usuario no eligio otro
            // cliente pagador a mano) y el cliente tiene convenio de alianza con cliente
            // pagador, se deja el pagador del convenio que aplico CargarDatosOrden. Si el
            // usuario si habia elegido otro pagador, se respeta su eleccion.
            // Se reponen la cedula Y el nombre del pagador para que no queden
            // desincronizados (cedula del pagador con nombre del cliente de la orden).
            if (!string.IsNullOrEmpty(CedulaCtePagadorAlianza)
                && string.Equals((CedulaCtePagador ?? "").Replace(" ", ""), (TB_CAORDSER.CTE_Nacio + "-" + TB_CAORDSER.CTE_CedIden).Replace(" ", ""), StringComparison.OrdinalIgnoreCase))
            {
                txtCedula.Text = CedulaCtePagadorAlianza;

                // El nombre del pagador solo se repone si se pudo resolver desde
                // TB_CTEPPAL; si no, se conserva el nombre previo (el del cliente de la
                // orden) en lugar de dejar un nombre inventado.
                if (!string.IsNullOrEmpty(NombreCtePagadorAlianza))
                {
                    txtNombreCliente.Text = NombreCtePagadorAlianza;
                }
            }

            if (TB_CAORDSER.OrSer_Status == "004" && TB_CAORDSER.Cod_DetVta != "02")
            {
                string Rep = Verificar_Existencia(TB_CAORDSER.NumOrdserv, TB_CAORDSER.Cod_DetVta, TB_CAORDSER.OrSer_Status);
                if (Rep != "SATISFACTORIO")
                {
                    return;
                }
            }

            if (TB_CAORDSER.OrSer_Status == "002")
            {
                // Cargar los Pagos de la orden 
                DgvListadoOrdenes.DataSource = _D_DetalleOrden.CargarPagosGrid(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision);
                if (DgvListadoOrdenes.Rows.Count > 0)
                {
                    //_FrmFacturacion.LimpiarGrid();
                    CrearObjetos();
                }
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("La orden ya fue facturada");
                _FrmMensajes.ShowDialog();
                return;
            }


            LimpiaVariablesIdAbonoPagoMovil();
            //Validacion del dia activo 
            string DiaActual = (DateTime.Now.ToString("dd/MM/yyyy"));
            string DiaActivo = _D_Inicio.DiaActivo().ToShortDateString();

            string bloqFacturacion = _D_DetalleOrden.TB_PARAMETRO("FactEliminada");

            if (bloqFacturacion == "1")
            {
                mensaje = "Se eliminaron registros de la base de datos, comuníquese con el Departamento de sistemas";
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(mensaje);
                _FrmMensajes.StartPosition = FormStartPosition.Manual; // Permite posicionarlo manualmente
                _FrmMensajes.Location = new System.Drawing.Point(600, 300); // Coordenadas específ
                _FrmMensajes.ShowDialog();
                return;
            }

           
            if (TB_USUARIO.COD_EMPLEADO != "99999")
            {
                if (DiaActivo != DiaActual)
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("Debe cerrar caja del día anterior para continuar");
                    _FrmMensajes.ShowDialog();
                    return;

                }
            }

            if (_D_DetalleOrden.TB_PARAMETRO("AmbDesarrollo") == "0")
            {
                
                if (TB_USUARIO.COD_EMPLEADO == "99999")
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("Este usuario no tiene autorización");
                    _FrmMensajes.ShowDialog();
                    return; // Salir 
                }

                //**** Se creo una nueva Funcion para validar la Asistencia 
                if (!_L_CierreCaja.BuscoAsistencia(DateTime.Now.ToString("yyyyMMdd"), mostrarPregunta, mostrarError, mostrarErrorAsistencia: mostrarErrorAsistencia))
                    return;
            }

           

            //validar si es factura manual 

            if (_L_Facturacion.ValidaFactManual() == false)
            {
                if (_L_Facturacion.stringBuilder.ToString().Length > 2)
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje(_L_Facturacion.stringBuilder.ToString());
                    _FrmMensajes.ShowDialog();
                    return;
                }

                LblNroFactura.Visible = false;
                TxtNumFact.Visible = false;

                LblNroCorrelativo.Visible = false;
                TxtNroCorrelativo.Visible = false;
            }
            else
            {
                LblNroFactura.Visible = true;
                TxtNumFact.Visible = true;

                LblNroCorrelativo.Visible = true;
                TxtNroCorrelativo.Visible = true;


            }

            VisualizarPanel("MostrarPanelPrincipal");
            Double Valor = _D_DetalleOrden.MontoMinimoAbono();
            lbMinAbo.Text = Convert.ToString(Math.Round(Valor * Convert.ToDouble((String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TB_CAORDSER.VtaTotal).Replace(".", ",")).Replace(".", ",")), 2));
            HabilitacionControl("Bloquear"); // inhabilita  los controles de atras 


            if (TB_CAORDSER.OrSer_Status != "004")
            {
                label25.Visible = false;
                label25.Enabled = false;
                lbMinAbo.Visible = false;
                lbMinAbo.Enabled = false;
            }
            BolivaresConveridos(TB_CAORDSER.OrSer_Saldo, txtMontoBs);
            //-----------ConvertirBolivares---------------------------
            //txtMontoBs.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TB_CAORDSER.OrSer_Saldo).Replace(".", ",");

        }

        public void VisualizarPanel(string Case)
        {

            switch (Case)
            {
                case "MostrarPanelPrincipal":
                    this.PnlPrimario.Enabled = true;
                    this.PnlPrimario.Visible = true;
                    this.PnlPrimario.Location = new Point(316, 1);
                    this.PnlPrimario.BringToFront();
                    this.PnlSecundario.Visible = false;
                    this.PnlSecundario.Enabled = false;
                    _L_Facturacion.ComboboxTipoMoneda(CbxMoneda);
                    break;

                case "MostrarPanelSecundario":
                    this.PnlSecundario.Enabled = true;
                    this.PnlSecundario.Visible = true;
                    this.PnlSecundario.Location = new Point(250, 1);
                    this.PnlSecundario.BringToFront();
                    this.PnlPrimario.Visible = false;
                    this.PnlPrimario.Enabled = false;

                    break;

                case "MostrarFormulario":
                    this.PnlPrimario.Visible = false;
                    this.PnlPrimario.Enabled = false;
                    this.PnlSecundario.Visible = false;
                    this.PnlSecundario.Enabled = false;
                    Dt_Abonos.Rows.Clear();
                    break;

                case "MostrarNotasCredito":
                    this.PnlNotaCredito.Enabled = true;
                    this.PnlNotaCredito.Visible = true;
                    this.PnlNotaCredito.Location = new Point(316, 1);
                    this.PnlNotaCredito.BringToFront();
                    this.PnlPrimario.Visible = false;
                    this.PnlPrimario.Enabled = false;

                    break;

                case "MostrarNotasDevolucion":
                    this.PnlNotaDevolucion.Enabled = true;
                    this.PnlNotaDevolucion.Visible = true;
                    this.PnlNotaDevolucion.Location = new Point(316, 1);
                    this.PnlNotaDevolucion.BringToFront();
                    this.PnlPrimario.Visible = false;
                    this.PnlPrimario.Enabled = false;

                    break;

                default:
                    break;
            }


        }


        private void txtRef_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 8)
            {
                e.Handled = false;
                return;
            }


            bool IsDec = false;
            int nroDec = 0;


            if (txtRef.SelectionLength <= 0)
            {

                for (int i = 0; i < txtRef.Text.Length; i++)
                {
                    if (txtRef.Text[i] == ',')
                        IsDec = true;

                    if (IsDec && nroDec++ >= 2)
                    {
                        e.Handled = true;
                        return;
                    }


                }

            }

            if (e.KeyChar >= 44 && e.KeyChar <= 57)
                e.Handled = false;
            else if (e.KeyChar == 46)
                e.Handled = (IsDec) ? true : false;
            else
                e.Handled = true;


            //para que solo acepte numeros y una sola coma
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if (e.KeyChar == ',' && (sender as TextBox).Text.IndexOf(',') > -1)
            {
                e.Handled = true;
            }


            if (txtRef.Text.Contains("") && e.KeyChar == 44)
            {
                //separamos por punto
                string[] parts = txtRef.Text.Split(',');
                //si el primer elemento está vacío, significa que no se escribió nada antes de, entonces, añadimos el cero al textbox.
                if (parts[0].Length <= 0)
                {
                    txtRef.Text = "0" + txtRef.Text;
                    //UPDATE: colocamos el cursor al final del texto
                    txtRef.SelectionStart = txtRef.Text.Length;
                }
            }

            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                //-----------ConvertirBolivares---------------------------
                //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);
                
                string Resultado_Parametro = _D_DetalleOrden.TB_PARAMETRO("ActivaIGTF");
                bool Cobro_IGTF = Convert.ToBoolean(Convert.ToInt32(Resultado_Parametro));
                double MontoFaltanteIgtfbs = 0.00;
                if (Cobro_IGTF == true)
                {
                    MontoFaltanteIgtfbs = Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) * 0.03;
                }
                else
                {
                    MontoFaltanteIgtfbs = 0.00;
                }

                double IgtfAbonado = Convert.ToDouble(TxtIgtfOrd.Text.Replace(".", "")) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos).Replace(".", ""));
                if (CbxMoneda.SelectedIndex.ToString() == "0")
                {

                    if (Math.Round((double)((Convert.ToDouble(txtMontoBs.Text.Replace(".","")) - IgtfAbonado) / TB_TASA_Dolar.Tasa), 2) >= (txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)))
                    {
                        _L_Facturacion.ConvertirDolaresBolivares(txtRef, txtMonto2Bs, CbxMoneda.Text);
                        txtIGTF.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", _L_Facturacion.CalculoIgtf(txtNumeroOrden, txtMonto2Bs.Text.Replace(".", ""), DgvAbonos)).Replace(".", ",");
                        txtTranferencia.Focus();

                        if (Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text)) >= Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)))
                        {
                            TxtVuelto.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)), 2));
                            //TxtMontoPagoMovil.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round(Convert.ToDouble(TB_TASA_Dolar.Tasa) * ((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text))), 2));
                            Double OtrosAbonos = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));
                            string saldo_bolivares = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")))), 2));
                            //fact solo con divisa o haciendo un pago sin cambiar el monto
                            //if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text))
                            //{
                            //    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - (Convert.ToDouble(TxtSaldoOrd.Text) + Convert.ToDouble(txtIGTF.Text)), 2));
                            //}
                            //else
                            //{
                            if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text) || OtrosAbonos > 0)
                            {
                                TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(saldo_bolivares) - OtrosAbonos) + Convert.ToDouble(txtIGTF.Text)), 2));
                            }
                            else
                            {
                                TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(txtRef.Text)) * Convert.ToDouble(txtTasaFact.Text)), 2));
                            }
                        }

                    }
                    else
                    {

                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("El monto a pagar deber ser menor o igual a su saldo sin IGTF");
                        _FrmMensajes.ShowDialog();
                        txtRef.Text = "";
                        txtRef.Focus();

                    }
                }

                if (CbxMoneda.SelectedIndex.ToString() == "1")
                {
                    if (TB_TASA_Euro.Tasa != 0 && TB_TASA_Euro.Tasa != null)
                    {
                        if (Math.Round((double)((Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - IgtfAbonado) / TB_TASA_Euro.Tasa), 2) >= (txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)))
                        {
                            _L_Facturacion.ConvertirDolaresBolivares(txtRef, txtMonto2Bs, CbxMoneda.Text);
                            txtIGTF.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", _L_Facturacion.CalculoIgtf(txtNumeroOrden, txtMonto2Bs.Text.Replace(".", ""), DgvAbonos)).Replace(".", ",");
                            txtTranferencia.Focus();


                            if (Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text)) >= Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)))
                            {
                                TxtVuelto.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)), 2));
                                //TxtMontoPagoMovil.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round(Convert.ToDouble(TB_TASA_Euro.Tasa) * ((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text))), 2));
                                Double OtrosAbonos = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));
                                string saldo_bolivares = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")))), 2));
                                //fact solo con divisa o haciendo un pago sin cambiar el monto
                                //if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text))
                                //{
                                //    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - (Convert.ToDouble(TxtSaldoOrd.Text) + Convert.ToDouble(txtIGTF.Text)), 2));
                                //}
                                //else
                                //{
                                if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text) || OtrosAbonos > 0)
                                {
                                    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(saldo_bolivares) - OtrosAbonos) + Convert.ToDouble(txtIGTF.Text)), 2));
                                }
                                else
                                {
                                    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(txtRef.Text)) * Convert.ToDouble(txtTasaFact.Text)), 2));
                                }
                            }

                        }

                        else
                        {

                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El monto a pagar deber ser menor o igual a su saldo sin IGTF");
                            _FrmMensajes.ShowDialog();
                            txtRef.Text = "";
                            txtRef.Focus();

                        }

                    }

                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe Actualizar la Tasa de las Monedas y Activación de Secuencia Diaria, verifique");
                        _FrmMensajes.ShowDialog();
                    }


                }

                txtTotalRef.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(Convert.ToDouble(txtRef.Text.Replace(".", "")) + Convert.ToDouble(txtIGTF.Text.Replace(".", ""))));


            }

        }

        private void FormatoTexbox()
        {
            try
            {
                if (string.IsNullOrEmpty(txtRef.Text) && txtRef.Text == "") txtRef.Text = "0.00";
                if (string.IsNullOrEmpty(txtMonto2Bs.Text) && txtRef.Text == "") txtMonto2Bs.Text = "0,00";
                if (string.IsNullOrEmpty(txtIGTF.Text) && txtRef.Text == "") txtIGTF.Text = "0.00";
                if (string.IsNullOrEmpty(TxtVuelto.Text) && txtRef.Text == "") TxtVuelto.Text = "0.00";


            }
            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();

            }

        }


        private void txtRef_Click(object sender, EventArgs e)
        {
            txtMonto2Bs.Text = "0,00";
            txtIGTF.Text = "0.00";
            TxtVuelto.Text = "0.00";
            txtTranferencia.Text = "";
            txtRef.Text = "";

        }

        private void txtMonto2Bs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 8)
            {
                e.Handled = false;
                return;
            }


            bool IsDec = false;
            int nroDec = 0;

            if (txtMonto2Bs.SelectionLength <= 0)
            {

                for (int i = 0; i < txtMonto2Bs.Text.Length; i++)
                {
                    if (txtMonto2Bs.Text[i] == ',')
                        IsDec = true;

                    if (IsDec && nroDec++ >= 2)
                    {
                        e.Handled = true;
                        return;
                    }


                }
            }

            if (e.KeyChar >= 44 && e.KeyChar <= 57)
                e.Handled = false;
            else if (e.KeyChar == 46)
                e.Handled = (IsDec) ? true : false;
            else
                e.Handled = true;


            //para que solo acepte numeros y una sola coma
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if (e.KeyChar == ',' && (sender as TextBox).Text.IndexOf(',') > -1)
            {
                e.Handled = true;
            }


            if (txtMonto2Bs.Text.Contains("") && e.KeyChar == 44)
            {
                //separamos por punto
                string[] parts = txtMonto2Bs.Text.Split(',');
                //si el primer elemento está vacío, significa que no se escribió nada antes de, entonces, añadimos el cero al textbox.
                if (parts[0].Length <= 0)
                {
                    txtMonto2Bs.Text = "0" + txtMonto2Bs.Text;
                    //UPDATE: colocamos el cursor al final del texto
                    txtMonto2Bs.SelectionStart = txtMonto2Bs.Text.Length;
                }
            }

        }

        private void txtMonto2Bs_Click(object sender, EventArgs e)
        {
            txtMonto2Bs.Text = "";
        }

        /// <summary>
        /// Cuando el metodo de pago es Cashea mas cuotas ("025") y se presiona Enter
        /// en el monto, mueve el foco a la caja de referencia (txtTranferencia).
        /// </summary>
        private void txtMonto2Bs_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            if (CbxMetodosPago.SelectedValue == null)
                return;

            if (CbxMetodosPago.SelectedValue.ToString() != "025")
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;
            txtTranferencia.Focus();
        }

        private void TxtVuelto_Click(object sender, EventArgs e)
        {
            TxtVuelto.Text = "";
        }

        private void TxtVuelto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 8)
            {
                e.Handled = false;
                return;
            }


            bool IsDec = false;
            int nroDec = 0;

            for (int i = 0; i < TxtVuelto.Text.Length; i++)
            {
                if (TxtVuelto.Text[i] == ',')

                    IsDec = true;

                if (IsDec && nroDec++ >= 2)
                {
                    e.Handled = true;
                    return;
                }
            }


            if (e.KeyChar >= 44 && e.KeyChar <= 57)
                e.Handled = false;
            else if (e.KeyChar == 46)
                e.Handled = (IsDec) ? true : false;
            else
                e.Handled = true;


            //para que solo acepte numeros y una sola coma
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if (e.KeyChar == ',' && (sender as TextBox).Text.IndexOf(',') > -1)
            {
                e.Handled = true;
            }


            if (TxtVuelto.Text.Contains("") && e.KeyChar == 44)
            {
                //separamos por punto
                string[] parts = TxtVuelto.Text.Split(',');
                //si el primer elemento está vacío, significa que no se escribió nada antes de, entonces, añadimos el cero al textbox.
                if (parts[0].Length <= 0)
                {
                    TxtVuelto.Text = "0" + TxtVuelto.Text;
                    //UPDATE: colocamos el cursor al final del texto
                    TxtVuelto.SelectionStart = TxtVuelto.Text.Length;
                }
            }


        }

        private void txtTranferencia_Enter(object sender, EventArgs e)
        {
            ConfigurarCampoTransferenciaSeguros();
        }

        private void txtTranferencia_TextChanged(object sender, EventArgs e)
        {
            //En modo Seguros Mercantil el campo solo admite A + 10 digitos.
            //Este filtro tambien cubre el pegado de texto con el mouse.
            if (!EsTransferenciaSegurosMercantil())
                return;

            //Si el campo se esta limpiando, la A se coloca al enfocar (Enter/Click).
            if (string.IsNullOrEmpty(txtTranferencia.Text))
                return;

            string digitos = SoloDigitos(txtTranferencia.Text);
            if (digitos.Length > 10)
                digitos = digitos.Substring(0, 10);

            string valorNormalizado = "A" + digitos;

            if (txtTranferencia.Text != valorNormalizado)
            {
                txtTranferencia.Text = valorNormalizado;
                txtTranferencia.SelectionStart = valorNormalizado.Length;
            }
        }

        private void txtTranferencia_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtTranferencia.ForeColor = System.Drawing.Color.Black;

            if (EsTransferenciaSegurosMercantil())
            {
                if (e.KeyChar == 13)
                {
                    DtpFecha.Focus();
                    e.Handled = true;
                    return;
                }

                //Se permiten teclas de control (borrar, flechas, Ctrl+V).
                //El prefijo A se restaura en txtTranferencia_TextChanged.
                if (char.IsControl(e.KeyChar))
                    return;

                if (!char.IsDigit(e.KeyChar))
                    e.Handled = true;

                return;
            }

            if (CbxMetodosPago2.Text == "Transferencia Divisa" | (CbxMetodosPago2.Text.Trim() == "Transferencia" && CbxBancoRecp.SelectedValue.ToString() == "112" | CbxBancoRecp.Text == "SEGUROS MERCANTIL") || (CbxMetodosPago2.Text.Trim() == "Transferencia" && CbxBanco.SelectedValue.ToString() == "112" || CbxBanco.Text == "SEGUROS MERCANTIL"))
            { 


            }

            else
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }

                if (e.KeyChar == 13)
                {
                    DtpFecha.Focus();
                }
            }
        }

        private void txtIGTF_KeyPress(object sender, KeyPressEventArgs e)
        {
            //para que solo acepte numeros y una sola coma
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if (e.KeyChar == ',' && (sender as TextBox).Text.IndexOf(',') > -1)
            {
                e.Handled = true;
            }

            if (e.KeyChar == 13)
            {
                txtMonto2Bs.Focus();
            }
        }

        private void txtIGTF_Click(object sender, EventArgs e)
        {
            //txtIGTF.Text = "";
        }

        private void txtMontoBs_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 8)
            {
                e.Handled = false;
                return;
            }


            bool IsDec = false;
            int nroDec = 0;


            if (txtMontoBs.SelectionLength <= 0)
            {

                for (int i = 0; i < txtMontoBs.Text.Length; i++)
                {
                    if (txtMontoBs.Text[i] == ',')
                        IsDec = true;

                    if (IsDec && nroDec++ >= 2)
                    {
                        e.Handled = true;
                        return;
                    }


                }
            }

            if (e.KeyChar >= 44 && e.KeyChar <= 57)
                e.Handled = false;
            ///46 = .
            ///46 = ,
            else if (e.KeyChar == 46)
                e.Handled = (IsDec) ? true : false;
            else
                e.Handled = true;


            //para que solo acepte numeros y una sola coma
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if (e.KeyChar == ',' && (sender as TextBox).Text.IndexOf(',') > -1)
            {
                e.Handled = true;
            }


            if (txtMontoBs.Text.Contains("") && e.KeyChar == 44)
            {
                //separamos por punto
                string[] parts = txtMontoBs.Text.Split(',');
                //si el primer elemento está vacío, significa que no se escribió nada antes de, entonces, añadimos el cero al textbox.
                if (parts[0].Length <= 0)
                {
                    txtMontoBs.Text = "0" + txtMontoBs.Text;
                    //UPDATE: colocamos el cursor al final del texto
                    txtMontoBs.SelectionStart = txtMontoBs.Text.Length;
                }
            }
        }


        private void btnCancelar2_Click(object sender, EventArgs e)
        {
            
            LimpiaVariablesIdAbonoPagoMovil();
            VisualizarPanel("MostrarPanelPrincipal");
            LimpiarTxbox();
        }

        
        public void LimpiarTxbox()
        {
            btnProcesar2.Enabled = true;
            txtMonto2Bs.Enabled = true;

            this.PnlSecundario.Visible = false;
            this.PnlNotaCredito.Visible = false;
            this.PnlNotaDevolucion.Visible = false;
            txtRef.Text = "0.00";
            txtMonto2Bs.Text = "0,00";
            txtIGTF.Text = "0.00";
            TxtVuelto.Text = "0.00";
            txtTranferencia.Text = "";
            
            //CbxMetodosPago.SelectedIndex = 2;
            txtCVC.Text = "";
            txtCheque.Text = "";
            txtVence.Text = "";
            txtNroNota.Text = "";
            txtNroNotaDevolucion.Text = "";
            txtBsNotaCredito.Text = "0,00";
            txtBsNotaDevolucion.Text = "0,00";

            txtRef.Visible = true;
            label4.Visible = true;

            txtCheque.Enabled = false;
            txtCheque.Visible = false;
            label24.Visible = false;

            label26.Visible = false;
            txtCVC.Enabled = false;
            txtCVC.Visible = false;
            CbxTarjeta.Visible = false;
            CbxTarjeta.Enabled = false;
            label27.Visible = false;
            txtVence.Enabled = false;
            txtVence.Visible = false;
            label49.Visible = false;
            CbxPunto_Venta.Visible = false;
            CbxBanco.Enabled = true;

            //Pago Movil 
            lbCedulaPago.Visible = false;
            CbxNacionalidadPagoMovil.Visible = false;
            TxtCedulaPagoMovil.Visible = false;
            lbCedularPago.Visible = false;
            CbxCelularPagoMovil.Visible = false;
            TxtCedularPagoMovil.Visible = false;
            lbMontoPago.Visible = false;
            TxtMontoPagoMovil.Visible = false;
            lbBancoPago.Visible = false;
            CbxBancoPagoMovil.Visible = false;


            CbxBanco.Visible = true;
            CbxBanco.Location = new Point(8, 124);
            label45.Visible = true;
            label45.Location = new Point(4, 102);
            txtMonto2Bs.Location = new Point(279, 124);
            Bs.Location = new Point(278, 102);
            label42.Location = new Point(183, 102);
            txtIGTF.Location = new Point(187, 124);
            label28.Visible = true;
            label28.Location = new Point(5, 157);
            txtTranferencia.Visible = true;
            txtTranferencia.Location = new Point(8, 178);
            label21.Visible = true;
            label21.Location = new Point(199, 156);
            DtpFecha.Visible = true;
            DtpFecha.Location = new Point(203, 178);
            label6.Location = new Point(32, 184);
            TxtVuelto.Location = new Point(328, 178);
            label22.Visible = true;
            label71.Visible = false;
            TxtRecibidoREF.Visible = false;
            CbxNacionalidadPagoMovil.Enabled = false;
            CbxCelularPagoMovil.Enabled = false;

            TxtMontoPagoMovil.Text = "0.00";
            TxtCedulaPagoMovil.Text = "";
            TxtCedularPagoMovil.Text = "";
            TxtRecibidoREF.Text = "";

            DtpFecha.Text = DateTime.Now.ToShortDateString();

            // ----------------------14/08/2023--------------------------------------
            label41.Location = new Point(4, 43);
            CbxMetodosPago2.Location = new Point(8, 66);
            Bs.Text = "Monto en Bs";
            txtTranferencia.Size = new Size(175, 21);

            pnlMontoCashea.Visible = false;
            pnlQrCashea.Visible = false;
            txtCodigoSeguridadCashea.Text = "";
            rbCodigoQR.Checked = true;
            lblStatusInicial.Text = "";


        }
        private bool _procesandoPagoCashea = false;
        private async void btnProcesar2_Click(object sender, EventArgs e)
        {

            try
            {
                //Banco 112 (SEGUROS MERCANTIL) solo se permite en ordenes con la promo 259
                if (!ValidarBancoSegurosMercantil()) return;

                //Promocion Seguros Mercantil + Transferencia: el numero debe ser A + 10 digitos
                if (EsTransferenciaSegurosMercantil() && !ValidarNroTransferenciaSeguros())
                    return;

                //CbxBanco.SelectedIndex = 0;
                LimpiaVariablesIdAbonoPagoMovil();
                Double Bolivares = 0.00;
                Double TotalAbono = 0.00;
                Bolivares = (txtMonto2Bs.Text == "" ? (Double)0.00 : Convert.ToDouble(txtMonto2Bs.Text.Replace(".", "")));
                TotalAbono = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));

                //if (CbxBanco.Text == "Seguros Mercantil" | CbxBanco.Text == "SEGUROS MERCANTIL")
                //{
                //    if (CbxMetodosPago2.Text != "Transferencia")
                //    {
                //        _FrmMensajes.co = 1;
                //        _FrmMensajes.avisomensaje("No puede usar este banco en este tipo de pago");
                //        _FrmMensajes.ShowDialog();
                //        return;
                //    }
                //}

                //if (CbxBanco.Text == "Gift Card" | CbxBanco.Text == "GIFT CARD")
                //{
                //    if (CbxMetodosPago2.Text != "Transferencia")
                //    {
                //        _FrmMensajes.co = 1;
                //        _FrmMensajes.avisomensaje("No puede usar este banco en este tipo de pago");
                //        _FrmMensajes.ShowDialog();
                //        return;
                //    }
                //}

                if (CbxMetodosPago2.Text == "Transferencia Divisa" && CbxMetodosPago.Text == "Transferencia Divisa")
                {

                    //'Si los campos poseen valores proceso los datos
                    if (txtRef.Text.Trim() != "0.00" && txtMonto2Bs.Text.Trim() != "0,00" && txtTranferencia.Text.Trim() != "" && CbxBanco.Text.Trim() != "" && Convert.ToDouble(txtMonto2Bs.Text.Trim().Replace(".", "")) >= 1)
                    {

                        if (Bolivares > (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)) + Convert.ToDouble(txtIGTF.Text.Replace(".", ","))) - TotalAbono, 2)))
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                            _FrmMensajes.ShowDialog();
                            return;

                        }

                        _L_Facturacion.GuardarAbonoGrid(CantAbonosPrevios + Dt_Abonos.Rows.Count + 1, Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, CbxBanco.Text, txtMonto2Bs.Text, txtTranferencia.Text, DtpFecha.Value.ToString(), CbxMetodosPago2.SelectedValue.ToString(), CbxBanco.SelectedValue.ToString(), "", TxtVuelto.Text, txtRef.Text, txtIGTF.Text);
                        
                        BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                        //-----------ConvertirBolivares---------------------------
                        //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                        lbMinAbo.Text = Convert.ToString(Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)));
                        VisualizarPanel("MostrarPanelPrincipal");
                        LimpiarTxbox();
                        //CbxMetodosPago.SelectedIndex = 2;


                    }

                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe llenar todos los campos para continuar");
                        _FrmMensajes.ShowDialog();
                        return;

                    }


                }


                if (CbxMetodosPago2.Text == "Transferencia")
                {
                    // Cupon requiere un pago de CASHEA previo en la orden
                    if (CbxBanco.SelectedValue?.ToString() == "117" | CbxBancoRecp.SelectedValue?.ToString() == "117")
                    {
                        if (!ExistePagoCashea(DgvAbonos))
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("No puede agregar un cupón sin tener un pago de cashea previo");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        // Corrección IA: MaxCasheaCupon ahora es un monto fijo en dolares (ya no es porcentaje del saldo).
                        // El tope del cupon en bolivares = valor del parametro (USD) * tasa.
                        Double MaxCasheaCuponUsd = 0;
                        Double.TryParse(_D_DetalleOrden.TB_PARAMETRO("MaxCasheaCupon"), out MaxCasheaCuponUsd);
                        Double MontoMaxCuponDolar = Math.Round(MaxCasheaCuponUsd, 2);
                        Double MontoMaxCuponBs = Math.Round(MontoMaxCuponDolar * Convert.ToDouble(TB_TASA_Dolar.Tasa), 2);

                        if (Bolivares > MontoMaxCuponBs)
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El monto del cupón supera el máximo permitido");
                            _FrmMensajes.ShowDialog();
                            return;
                        }
                    }

                    //Corrección IA: Si promo 259 y saldo ref <= 300, solo puede usar Seguros Mercantil
                    if (_D_DetalleOrden.OrdenTieneProm259(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv) && Math.Round(TB_CAORDSER.OrSer_Saldo_Mon ?? 0, 2) <= 300
                        && (CbxBanco.SelectedValue?.ToString() != "112" || CbxBancoRecp.SelectedValue?.ToString() != "112"))
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Solo puede usar el banco Seguros Mercantil en esta orden");
                        _FrmMensajes.ShowDialog();
                        return;
                    }
                    //Fin Corrección IA

                    // Promocion Seguros Mercantil Nuevo desarrollo 12/05/2026
                    if(CbxBanco.SelectedValue?.ToString()== "112" | CbxBancoRecp.SelectedValue?.ToString()=="112" )
                    {
                        // Validamos que selecionaran banco seguros mercantil en banco resecto y banco emisor 

                        if (CbxBanco.SelectedValue?.ToString() == "112" && CbxBancoRecp.SelectedValue?.ToString() != "112" || CbxBanco.SelectedValue?.ToString() != "112" && CbxBancoRecp.SelectedValue?.ToString() == "112")
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("Debe selecionar Seguros Mercantil en ambos bancos");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        if (Bolivares > (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        string Resultado_Parametro = _D_DetalleOrden.TB_PARAMETRO("MontoMaxSegMer");
                        Double MontoMaximoSeguroMercantil = Convert.ToDouble(Resultado_Parametro);

                        if (Convert.ToDouble(txtMonto2Bs.Text.Trim().Replace(".", "")) > MontoMaximoSeguroMercantil * TB_TASA_Dolar.Tasa | !ValidarPagosPromocionesRealizados(DgvAbonos, Convert.ToDouble(MontoMaximoSeguroMercantil * TB_TASA_Dolar.Tasa)))
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("Sobrepasa el monto permitido ");
                            _FrmMensajes.ShowDialog();

                            string DescripAuditorAbono = "OS: " + TB_CAORDSER.NumOrdserv + ", Monto ingresado no permitido: " + txtMonto2Bs.Text.Trim().Replace(".", "");
                            _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "311", TB_USUARIO.COD_EMPLEADO, DescripAuditorAbono);
                            return;
                        }


                        //La validacion del numero de transferencia Seguros Mercantil
                        //se centralizo al inicio de btnProcesar2_Click.
                    }

                    if (CbxBanco.SelectedValue?.ToString() == "115" | CbxBancoRecp.SelectedValue?.ToString() == "115")
                    {
                        if (CbxBanco.SelectedValue?.ToString() == "115" && CbxBancoRecp.SelectedValue?.ToString() != "115" || CbxBanco.SelectedValue?.ToString() != "115" && CbxBancoRecp.SelectedValue?.ToString() == "115")
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("Debe selecionar Gift Card en ambos bancos");
                            _FrmMensajes.ShowDialog();
                            return;
                        }
                    }

                    //'Si los campos poseen valores proceso los datos
                    if (txtMonto2Bs.Text.Trim() != "0.00" && txtTranferencia.Text.Trim() != "" && CbxBanco.Text.Trim() != "" && Convert.ToDouble(txtMonto2Bs.Text.Trim().Replace(".", "")) > 0)
                    {
                        if (Bolivares > (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        _L_Facturacion.GuardarAbonoGrid(2,Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, CbxBanco.Text, txtMonto2Bs.Text, txtTranferencia.Text, DtpFecha.Value.ToString(), CbxMetodosPago2.SelectedValue.ToString(), CbxBanco.SelectedValue.ToString(), CbxBancoRecp.SelectedValue.ToString(), TxtVuelto.Text);
                        
                        BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                        //-----------ConvertirBolivares---------------------------
                        //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                        lbMinAbo.Text = Convert.ToString(Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)));
                        VisualizarPanel("MostrarPanelPrincipal");
                        LimpiarTxbox();
                        //CbxMetodosPago.SelectedIndex = 2;
                    }

                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe llenar todos los campos para continuar");
                        _FrmMensajes.ShowDialog();
                        return;

                    }

                }


                if (CbxMetodosPago2.Text == "Debito")
                {
                    //'Si los campos poseen valores proceso los datos
                    if (txtMonto2Bs.Text.Trim() != "" && txtMonto2Bs.Text.Trim() != "0,00" && txtTranferencia.Text.Trim() != "" && CbxBanco.Text.Trim() != "" && Convert.ToDouble(txtMonto2Bs.Text.Trim().Replace(".", "")) > 0 && !string.IsNullOrEmpty(CbxPunto_Venta.Text.Trim()))
                    {
                        if (Bolivares > (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        if (txtTranferencia.Text.Length >= 6)
                        {
                            _L_Facturacion.GuardarAbonoGrid(2,Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, CbxBanco.Text, txtMonto2Bs.Text, txtTranferencia.Text, DtpFecha.Value.ToString(), CbxMetodosPago2.SelectedValue.ToString(), CbxBanco.SelectedValue.ToString(), "", TxtVuelto.Text, "", "", txtCVC.Text, txtVence.Text, "", "", CbxPunto_Venta.SelectedValue.ToString());
                            BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                            //-----------ConvertirBolivares---------------------------
                            //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                            lbMinAbo.Text = Convert.ToString(Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)));
                            VisualizarPanel("MostrarPanelPrincipal");
                            LimpiarTxbox();
                            //CbxMetodosPago.SelectedIndex = 2;

                        }

                        else
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El N° de tarjeta debe tener 6 o más dígitos para continuar");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                    }

                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe llenar todos los campos para continuar");
                        _FrmMensajes.ShowDialog();
                        return;

                    }

                }


                if (CbxMetodosPago2.SelectedValue.ToString() == "025")
                {
                    //'Si los campos poseen valores proceso los datos
                    if (txtMonto2Bs.Text.Trim() != "" && txtMonto2Bs.Text.Trim() != "0,00" && txtTranferencia.Text.Trim() != "" && CbxBanco.Text.Trim() != "" && (txtTranferencia.Text.Trim().Replace(" ", "")).Length > 3 && Convert.ToDouble(txtMonto2Bs.Text.Trim().Replace(".", "")) > 0)
                    {
                        bool casheaAceptaTotalFinancido = _D_DetalleOrden.TB_PARAMETRO("CasheaTotalFina").ToString().Trim() == "1";

                        if (!casheaAceptaTotalFinancido)
                        {
                            if (Bolivares >= (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                            {
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje("El monto debe ser  menor al saldo de la orden");
                                _FrmMensajes.ShowDialog();
                                txtMonto2Bs.Focus();
                                return;

                            }
                        }

                       

                        if (txtTranferencia.Text.Trim().Length >= 4)
                        {
                            //CbxMetodosPago2.SelectedIndex = 10;


                            /*JM:100226  sustituir "021" con CbxMetodosPago2.SelectedValue.ToString()
                            _L_Facturacion.GuardarAbonoGrid(2,Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, "CASHEA", txtMonto2Bs.Text, txtTranferencia.Text, DtpFecha.Value.ToString(), "021", "110", "110", TxtVuelto.Text, "", "", "", "", "", "", "000"); */

                            _L_Facturacion.GuardarAbonoGrid(2, Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, "", txtMonto2Bs.Text, txtTranferencia.Text, DtpFecha.Value.ToString(), CbxMetodosPago2.SelectedValue.ToString(), "110", "110", TxtVuelto.Text, "", "", "", "", "", "", "000");


                             BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                            //-----------ConvertirBolivares---------------------------
                            //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                            lbMinAbo.Text = Convert.ToString(Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)));
                            VisualizarPanel("MostrarPanelPrincipal");
                            LimpiarTxbox();
                            //CbxMetodosPago.SelectedIndex = 2;

                        }

                        else
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El N° de Referencia debe ser mayor a 4 digitos, Verifique");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                    }

                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe llenar todos los campos para continuar");
                        _FrmMensajes.ShowDialog();
                        return;

                    }


                    if (Bolivares > (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                        _FrmMensajes.ShowDialog();
                        return;
                    }
                }


                if (CbxMetodosPago2.Text == "Pago Móvil")
                {
                    //'Si los campos poseen valores proceso los datos
                    if (txtMonto2Bs.Text.Trim() != "0,00" && txtTranferencia.Text.Trim() != "" && CbxBanco.Text.Trim() != "" && Convert.ToDouble(txtMonto2Bs.Text.Trim().Replace(".", "")) > 0)
                    {
                        if (Bolivares > (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        //CbxMetodosPago2.SelectedIndex = 10;
                        _L_Facturacion.GuardarAbonoGrid(2,Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, CbxBanco.Text, txtMonto2Bs.Text, txtTranferencia.Text, DtpFecha.Value.ToString(),"021", CbxBanco.SelectedValue.ToString(), CbxBancoRecp.SelectedValue.ToString(), TxtVuelto.Text);
                        
                        BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                        //-----------ConvertirBolivares---------------------------
                        //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                        lbMinAbo.Text = Convert.ToString(Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)));
                        VisualizarPanel("MostrarPanelPrincipal");
                        LimpiarTxbox();
                        //CbxMetodosPago.SelectedIndex = 2;
                    }

                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe llenar todos los campos para continuar");
                        _FrmMensajes.ShowDialog();
                        return;

                    }
                }


                // Nuevo 09- 08- 2023 Efectivo Divisas  Guardar el abono 
                if (CbxMetodosPago2.Text == "Efectivo Divisa" && CbxMetodosPago.Text == "Efectivo Divisa")
                {
                
                    //'Si los campos poseen valores proceso los datos
                    if (txtRef.Text.Trim() != "0.00" && txtMonto2Bs.Text.Trim() != "0,00"  && CbxBanco.Text.Trim() != "" && Convert.ToDouble(txtMonto2Bs.Text.Trim().Replace(".", "")) > 0)
                    {


                        if (Bolivares > (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)) + Convert.ToDouble(txtIGTF.Text.Replace(".", ","))) - TotalAbono, 2)))
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        if (TxtRecibidoREF.Text.Trim() != "" && TxtRecibidoREF.Text.Trim() != "0.00")
                        {
                            if ( (TxtCedulaPagoMovil.Text != "" && TxtCedulaPagoMovil.TextLength > 1 && (TxtCedulaPagoMovil.Text.Replace(" ", "")).Length > 1 && TxtMontoPagoMovil.Text != "0.00"
                                                                && TxtCedularPagoMovil.Text != "" && TxtCedularPagoMovil.TextLength > 1 && (TxtCedularPagoMovil.Text.Replace(" ", "")).Length > 1 && TxtMontoPagoMovil.Text != "" && CbxCelularPagoMovil.Text != ""))
                            {
                                
                            }

                            else
                            {
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje("Debe llenar todos los campos para continuar");
                                _FrmMensajes.ShowDialog();
                                return;

                            }
                        }

                        if (TxtRecibidoREF.Text.Trim() != "" && TxtRecibidoREF.Text.Trim() != "0.00")
                        {
                            if ((CbxNacionalidadPagoMovil.Text + "-" + TxtCedulaPagoMovil.Text).Replace(" ", "") != (txtCedula.Text).Replace(" ", "") | (TxtTelefono.Text).Replace(" ", "") != (CbxCelularPagoMovil.Text + "-" + TxtCedularPagoMovil.Text).Replace(" ", ""))
                            {
                                // Pasas el parámetro directamente en el constructor
                                FrmClaveAutorizada __FrmClaveAutorizada = new FrmClaveAutorizada("005");
                                __FrmClaveAutorizada.ShowDialog();

                                if (__FrmClaveAutorizada.DialogResult == DialogResult.OK)
                                {
                                    if (__FrmClaveAutorizada.ClaveCorrecta == true)
                                    {
                                        string Autorizaa = VariablesGlobales.UsuarioAutorizado_FrmClaveAutorizada;
                                        string DescripAuditorAbono = "OS: " + TB_CAORDSER.NumOrdserv + ", Autorizado por: " + Autorizaa;
                                        _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "086", TB_USUARIO.COD_EMPLEADO, DescripAuditorAbono);
                                    }
                                    else
                                    {
                                        return;
                                    }
                                }
                                else
                                {
                                    return;
                                }
                            }
                            

                        }





                        if (TxtRecibidoREF.Text.Trim() != "" && TxtRecibidoREF.Text.Trim() != "0.00")
                        {
                            _FrmMensajes.co = 3;
                            _FrmMensajes.avisomensaje("¿Está seguro que estos son los datos para realizar el pago móvil de la orden " + txtNumeroOrden.Text + "?");
                            _FrmMensajes.ShowDialog();

                            //Preguta
                            if (_FrmMensajes.DialogResult == DialogResult.OK)
                            {

                                //'Valido que recibido ref no este vacio para guardar el pago si no continuo mi proceso normal 
                                if (TxtRecibidoREF.Text.Trim() != "" && TxtRecibidoREF.Text.Trim() != "0.00")
                                {

                                    if (Convert.ToDouble(TxtRecibidoREF.Text) <= Convert.ToDouble(txtRef.Text) && TB_CAORDSER.Cod_DetVta != "10")
                                    {
                                        _FrmMensajes.co = 2;
                                        _FrmMensajes.avisomensaje("El Monto recibido debe ser mayor a: " + txtRef.Text + "");
                                        _FrmMensajes.ShowDialog();
                                        TxtRecibidoREF.Text = "";
                                        TxtRecibidoREF.Focus();
                                        return;

                                    }


                                }

                                DataTable Pagos = _L_Facturacion.MostarPagosGrid(TB_CAORDSER.Cod_Sucursal, txtNumeroOrden.Text, TB_CAORDSER.Revision);

                                if (Pagos.Rows.Count > 0)
                                {
                                    CantAbonosPrevios = Pagos.Rows.Count;

                                }
                                idAbonoPagoMovil = CantAbonosPrevios + Dt_Abonos.Rows.Count + 1;

                                double recibidoREF = 0; ;
                                if (TxtRecibidoREF.Text.Trim() != "" && TxtRecibidoREF.Text.Trim() != "0.00")
                                {
                                    double reftotal = Convert.ToDouble(TxtRecibidoREF.Text.Replace(".", ""));
                                    double tasa = Convert.ToDouble(txtTasaFact.Text.Replace(".", ""));
                                    recibidoREF = reftotal * tasa;
                                }
                                //Guardo el Pago Movil 
                                _L_Facturacion.GuardarPagoMovilTabla(idAbonoPagoMovil, Dt_PagoMovil, CbxNacionalidadPagoMovil.Text, TxtCedulaPagoMovil.Text, CbxCelularPagoMovil.Text, TxtCedularPagoMovil.Text, TxtMontoPagoMovil.Text, CbxBancoPagoMovil.SelectedValue.ToString(), TxtRecibidoREF.Text, TxtVuelto.Text, CbxMoneda.Text);

                                // Guardo el Abono y retotno a la pantalla principal 

                                /*JM:100226  sustituir "021" con CbxMetodosPago2.SelectedValue.ToString()
                                _L_Facturacion.GuardarAbonoGrid(idAbonoPagoMovil, Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, CbxBanco.Text, txtMonto2Bs.Text, "0000", DtpFecha.Value.ToString(), "021", CbxBanco.SelectedValue.ToString(), "", TxtVuelto.Text, txtRef.Text, txtIGTF.Text,"","","","","000", Convert.ToString(recibidoREF));  */

                                _L_Facturacion.GuardarAbonoGrid(idAbonoPagoMovil, Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, CbxBanco.Text, txtMonto2Bs.Text, "0000", DtpFecha.Value.ToString(), CbxMetodosPago2.SelectedValue.ToString(), CbxBanco.SelectedValue.ToString(), "", TxtVuelto.Text, txtRef.Text, txtIGTF.Text, "", "", "", "", "000", Convert.ToString(recibidoREF));



                                BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                                //-----------ConvertirBolivares---------------------------
                                //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                                lbMinAbo.Text = Convert.ToString(Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)));
                                VisualizarPanel("MostrarPanelPrincipal");
                                LimpiarTxbox();
                                //CbxMetodosPago.SelectedIndex = 2;
                            }
                            else
                            {
                                return;
                            }
                        } 
                        else
                        {
                            //Guarda abono
                            DataTable Pagos = _L_Facturacion.MostarPagosGrid(TB_CAORDSER.Cod_Sucursal, txtNumeroOrden.Text, TB_CAORDSER.Revision);

                            if (Pagos.Rows.Count > 0)
                            {
                                CantAbonosPrevios = Pagos.Rows.Count;

                            }
                            idAbonoPagoMovil = CantAbonosPrevios + Dt_Abonos.Rows.Count + 1;
                            // Guardo el Abono y retotno a la pantalla principal 

                            /*JM:100226  sustituir "021" con CbxMetodosPago2.SelectedValue.ToString()
                            _L_Facturacion.GuardarAbonoGrid(idAbonoPagoMovil, Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, CbxBanco.Text, txtMonto2Bs.Text, "0000", DtpFecha.Value.ToString(), "021", CbxBanco.SelectedValue.ToString(), "", TxtVuelto.Text, txtRef.Text, txtIGTF.Text);*/

                            _L_Facturacion.GuardarAbonoGrid(idAbonoPagoMovil, Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, CbxBanco.Text, txtMonto2Bs.Text, "0000", DtpFecha.Value.ToString(), CbxMetodosPago2.SelectedValue.ToString(), "007", "007", TxtVuelto.Text, txtRef.Text, txtIGTF.Text);

                            BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                            //-----------ConvertirBolivares---------------------------
                            //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                            lbMinAbo.Text = Convert.ToString(Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)));
                            VisualizarPanel("MostrarPanelPrincipal");
                            LimpiarTxbox();
                            //CbxMetodosPago.SelectedIndex = 2;
                        }

                    }
                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe llenar todos los campos para continuar");
                        _FrmMensajes.ShowDialog();
                        return;

                    }

                }


                if (CbxMetodosPago2.Text == "Tarjeta de Credito")
                {
                    //'Si los campos poseen valores proceso los datos
                    if (!string.IsNullOrEmpty(CbxPunto_Venta.Text.Trim()) && txtMonto2Bs.Text.Trim() != "0,00" && txtTranferencia.Text.Trim() != "" && CbxBanco.Text.Trim() != "" && txtCVC.Text.Length == 3 && txtCVC.Text.Trim() != "" && txtVence.Text.Trim() != "" && Bolivares <= (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                    {

                        //Obtengo el año actual 
                        string yearactual = DateTime.Now.Year.ToString();
                        //Obtengo los dos ultimos digitos del año para validar 
                        yearactual = yearactual.Substring(2, 2);

                        // Valido que el campo vence tenga exactamente 4 caracteres (MMAA)
                        // para evitar que Substring(2,2) lanze excepcion con datos incompletos
                        if (txtVence.Text.Trim().Length != 4)
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El formato del campo vence debe ser mes año (MMAA)" +
                                "");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        // Obtengo los dos primeros digitos del campo vence para validar el mes 
                        string mesvence = txtVence.Text.Substring(0, 2);
                        // Obtengo los doa ultimos digitos del campo vence para validar el año 
                        string anvence = txtVence.Text.Substring(2, 2);

                        if (Convert.ToInt32(anvence) < Convert.ToInt32(yearactual))
                        { // valido que el año no sea menor al año actual 
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El año esta errado, no puede ser menor al año actual");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        if (Convert.ToInt32(mesvence) > 12)
                        {
                            // valido que el numero del mes no sea mayor a 12

                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El valor del mes esta errado, no puede ser mayor a 12");
                            _FrmMensajes.ShowDialog();
                            return;

                        }

                        if (txtTranferencia.Text.Trim().Length >= 6) // Valida que el Numero de TC Sea minimo de 12 digitos
                        {
                            // Si es de 12 digitos se valida el comienzo de la tarjeta dependiendo del tipo de tarjeta
                            if (_L_Facturacion.ValidoNumeroTarjeta_Credito(txtTranferencia.Text, CbxTarjeta.Text) == true)
                            {
                                _L_Facturacion.GuardarAbonoGrid(2,Dt_Abonos, CbxTarjeta.Text, CbxMoneda.Text, CbxBanco.Text, txtMonto2Bs.Text, txtTranferencia.Text, DtpFecha.Value.ToString(), CbxMetodosPago2.SelectedValue.ToString(), CbxBanco.SelectedValue.ToString(), "", TxtVuelto.Text, "", "", txtCVC.Text, txtVence.Text, "", "", CbxPunto_Venta.SelectedValue.ToString());
                                
                                BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                                //-----------ConvertirBolivares---------------------------
                                //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                                lbMinAbo.Text = Convert.ToString(Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)));
                                VisualizarPanel("MostrarPanelPrincipal");
                                LimpiarTxbox();
                               //CbxMetodosPago.SelectedIndex = 2;
                            }


                            // Si es de 12 digitos pero los primeros numeros son invalidos segun el tipo de tarjeta> Se pide clave de gerente
                            else
                            {
                                _FrmMensajes.co = 3;
                                _FrmMensajes.avisomensaje("Número de tarjeta no válido, debe introducir clave de Gerente para continuar");
                                _FrmMensajes.ShowDialog();


                                if (_FrmMensajes.DialogResult == DialogResult.OK) // si presiona que si le muestro la clave de gerente 
                                {
                                    _FrmClaveGerente.ShowDialog();
                                    if (_FrmClaveGerente.ClaveCorrecta == true)
                                    {
                                        //if (_L_Facturacion.ValidoNumeroTarjeta_Credito(txtTranferencia.Text, CbxTarjeta.Text) == true)
                                        //{
                                        _L_Facturacion.GuardarAbonoGrid(2,Dt_Abonos, CbxTarjeta.Text, CbxMoneda.Text, CbxBanco.Text, txtMonto2Bs.Text, txtTranferencia.Text, DtpFecha.Value.ToString(), CbxMetodosPago2.SelectedValue.ToString(), CbxBanco.SelectedValue.ToString(), "", TxtVuelto.Text, "", "", txtCVC.Text, txtVence.Text, "", "", CbxPunto_Venta.SelectedValue.ToString());
                                        
                                        BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                                        //-----------ConvertirBolivares---------------------------
                                        //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                                        lbMinAbo.Text = Convert.ToString(Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)));
                                        VisualizarPanel("MostrarPanelPrincipal");
                                        LimpiarTxbox();
                                        //CbxMetodosPago.SelectedIndex = 2;
                                        //}

                                        // else
                                        //{
                                        //  _FrmMensajes.co = 2;
                                        //_FrmMensajes.avisomensaje("Número de tarjeta no válida");
                                        //_FrmMensajes.ShowDialog();
                                        //}
                                    }

                                    else
                                    {
                                        return; // si la  clave es invalida termina el proceso 

                                    }

                                }
                                else
                                {

                                    return; // Si presiona no salgo de la ventana de pagos 
                                }

                            }
                        }
                        else //Si el numero de TC es menor de 12 digitos 
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("Número de tarjeta no válido");
                            _FrmMensajes.ShowDialog();
                        }
                    }
                    else // Si alguno de los campos validados se encuentran vacios.
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe llenar todos los campos para continuar");
                        _FrmMensajes.ShowDialog();
                        return;

                    }


                    if (Bolivares > (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                        _FrmMensajes.ShowDialog();
                        return;
                    }
                }

                if (CbxMetodosPago2.SelectedValue.ToString() == "024")
                {
                    // Si ya hay un proceso corriendo, REBOTA aquí y no hace absolutamente nada
                    if (_procesandoPagoCashea) return;

                    // Encendemos el semáforo y apagamos el botón
                    _procesandoPagoCashea = true;
                    btnProcesar2.Enabled = false;
                    //btnProcesar2.Refresh();

                    reintentosCashea = 0;
                        txtCodigoSeguridadCashea.Text = "";
                        rbCodigoQR.Checked = true;
                        string cedulaCashea = txtCedula.Text.Substring(2, txtCedula.Text.Length - 2);
                        CrearOrdenCashea(Convert.ToDouble(TB_CAORDSER.Orser_Total_Mon), TB_CAORDSER.NumOrdserv, cedulaCashea);
                    System.Threading.Thread.Sleep(30);

                }

                if (CbxMetodosPago2.SelectedValue.ToString() == "027")
                {
                    //'Si los campos poseen valores proceso los datos
                    if (txtMonto2Bs.Text.Trim() != "" && txtMonto2Bs.Text.Trim() != "0,00" && txtTranferencia.Text.Trim() != ""  && Convert.ToDouble(txtMonto2Bs.Text.Trim().Replace(".", "")) > 0)
                    {
                        if (!_saldoGiftCardActual.HasValue)
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("Debe consultar y validar la Gift Card antes de procesar el pago.");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        // 2. Candado Anti-Fraude: Validar que no hayan cambiado el texto del código tras la consulta
                        if (txtTranferencia.Text.Trim() != _codigoGiftCardValidado)
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El código de la tarjeta fue modificado. Debe volver a consultarlo.");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        // 3. Validar el monto que el operador va a gastar realmente
                        if (!decimal.TryParse(txtMonto2Bs.Text, out decimal montoAPagar) || montoAPagar <= 0)
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("Por favor, ingrese un monto válido a pagar.");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        // 4. Validar que no intente gastar más de lo que tiene la tarjeta
                        if (montoAPagar > _saldoGiftCardActual.Value)
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje($"El monto a pagar {montoAPagar:N2} supera el saldo disponible de la Gift Card {_saldoGiftCardActual.Value:N2}");
                            _FrmMensajes.ShowDialog();
                            txtMonto2Bs.Text = (Convert.ToDouble(_saldoGiftCardActual.Value).ToString("N2"));
                            return;
                        }

                        if (montoAPagar > Convert.ToDecimal(TxtSaldoRef_2.Text))
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje($"El monto a pagar {montoAPagar:N2} supera el saldo de la orden {TxtSaldoRef_2.Text:N2}");
                            _FrmMensajes.ShowDialog();
                            return;
                        }

                        //CbxMetodosPago2.SelectedIndex = 10;
                        //DataTable OsGiftCard = _lGiftCard.ObtenerGiftCard(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, txtTranferencia.Text.ToString());

                        //if (OsGiftCard.Rows.Count  > 0)
                        //{
                        //    int idGiftCard = (int)Convert.ToDecimal(OsGiftCard.Rows[0]["IdGiftCard"]);

                        // _saldoGiftCardActual = await ConsultarGiftCard(txtTranferencia.Text.Trim());

                        // 2. Si no es null, significa que la tarjeta pasó todas las validaciones con éxito
                        if (_saldoGiftCardActual.HasValue)
                        {
                             
                            Double tasa = Convert.ToDouble(TB_TASA_Dolar.Tasa.ToString());
                            _montoAplicadoGiftCardValidado = Convert.ToDecimal(txtMonto2Bs.Text.ToString());
                            if (montoAPagar == Convert.ToDecimal(TxtSaldoRef_2.Text))
                            {
                                _L_Facturacion.GuardarAbonoGrid(2, Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, "", Convert.ToDouble(TxtSaldoOrd_2.Text.ToString()).ToString("N2"), txtTranferencia.Text, DtpFecha.Value.ToString(), CbxMetodosPago2.SelectedValue.ToString(), "115", "115", TxtVuelto.Text, "", "", "", "", "", "", "000");
                            }
                            else
                            {
                                _L_Facturacion.GuardarAbonoGrid(2, Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, "", (Convert.ToDouble(txtMonto2Bs.Text.ToString()) * tasa).ToString("N2"), txtTranferencia.Text, DtpFecha.Value.ToString(), CbxMetodosPago2.SelectedValue.ToString(), "115", "115", TxtVuelto.Text, "", "", "", "", "", "", "000");
                            }

                                BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                           
                                lbMinAbo.Text = Convert.ToString(Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)));
                                VisualizarPanel("MostrarPanelPrincipal");
                                LimpiarTxbox();
                            }
                                //else
                                //{
                                //    _FrmMensajes.co = 2;
                                //    _FrmMensajes.avisomensaje("El código de la Gift Card no es válido");
                                //    _FrmMensajes.ShowDialog();
                                //    return;
                                //}
                            //}


                       

                    }

                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe llenar todos los campos para continuar");
                        _FrmMensajes.ShowDialog();
                        return;

                    }

                }


            }

            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }
            finally
            {
                //_procesandoPagoCashea = false;
                //// 4. IMPORTANTE: Reactivar el botón y el cursor al terminar todo el proceso
                //btnProcesar2.Enabled = true;
                //this.Cursor = Cursors.Default;
            }
        }

        private async void btnProcesar1_Click(object sender, EventArgs e)
        {
            // Blindaje: si la orden ya tiene factura en la base, no se procesa de nuevo.
            // Se consulta DIRECTAMENTE a la base porque TB_CAORDSER puede estar
            // desactualizado si CargarDatosOrden fallo despues de una facturacion previa.
            // (Caso reproducido: la factura se emitio y la pantalla seguia en 004/005.)
            string statusDbFacturacion = _D_DetalleOrden.ObtieneStatusOrden(
                TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision);

            // Segunda validacion, contra la tabla de facturas: cubre el caso en que
            // el estado de la orden quedo inconsistente (p. ej. 005) pero la factura
            // ya existe.
            bool yaTieneFactura = _D_DetalleOrden.TieneFacturaVigente(
                TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision);

            if (statusDbFacturacion == "002" || yaTieneFactura)
            {
                mensaje = "La orden ya fue facturada";
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(mensaje);
                _FrmMensajes.ShowDialog();
                return;
            }

            bool ReversoAutomatico = false;
            string Resultado_Parametro = _D_DetalleOrden.TB_PARAMETRO("ReversoAuto");
            ReversoAutomatico = Convert.ToBoolean(Convert.ToInt32(Resultado_Parametro));

            Conexion cn = new Conexion();
            SqlConnection connection = cn.LeerCadena();
            SqlCommand command = connection.CreateCommand();
            SqlTransaction transaction;
            transaction = connection.BeginTransaction();
            command.Connection = connection;
            command.Transaction = transaction;
            command.Parameters.Clear();
            command.CommandTimeout = 120;

            //this.Enabled = false;
            LimpiaVariablesIdAbonoPagoMovil();
          
            //Cursor.Current = new Cursor(Properties.Resources.relojArena__1_.Handle);
            //this.Cursor = new Cursor(Properties.Resources.relojArena__1_.Handle);
            // 1. Cargar el cursor personalizado
            IntPtr cursorHandle = Properties.Resources.relojArena__1_.Handle;
            Cursor customCursor = new Cursor(cursorHandle);

            string rept = "";
            string Estado = "";

            bool completo;
            string concat = TB_CAORDSER.Cod_Sucursal + TB_CAORDSER.NumOrdserv + TB_CAORDSER.Revision;

            try
            {
                // 2. ACTIVACIÓN DEL ESTADO DE ESPA
                // Usamos la propiedad global que te funcionó mejor, 
                // pero le asignamos TU cursor al objeto Cursor.Current
                Application.UseWaitCursor = true;
                Cursor.Current = customCursor;
                this.Cursor = customCursor;

                this.Enabled = false;
                Application.DoEvents();


                double TotalAbono;
                double MinAbono;
                double TotalOrden;
                double MenorMinimoAbono;
                TotalAbono = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));
                //MinAbono = Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos));
                MinAbono = Math.Round(0.80 * Convert.ToDouble((String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TB_CAORDSER.VtaTotal).Replace(".", ",")).Replace(".", ",")), 2);
                MenorMinimoAbono = Math.Round(0.50 * Convert.ToDouble((String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TB_CAORDSER.VtaTotal).Replace(".", ",")).Replace(".", ",")), 2);
                TotalOrden = Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos));
                bool Negaivo = _L_Facturacion.VerificarAbonoNegativo(DgvAbonos);
                completo = _L_Facturacion.ValidacionNumFact(TxtNumFact, TxtNroCorrelativo); // SE valida que sea factura manual y que el campo numero de factura este debidamente lleno

                // Validar que el total de los abonos no sea Negativo
                if (Negaivo == false)
                {

                    
                    //Validar que existan datos en el entidad Tb Tasa
                    if (TB_TASA_Dolar.Tasa == 0.00 | TB_TASA_Dolar.Tasa == null | TB_TASA_Euro.Tasa == null | TB_TASA_Euro.Tasa == 0.00)
                    {
                        mensaje = "Debe actualizar la tasa de las divisas y secuencia diaria";
                        rept = "Error";
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje(mensaje);
                        _FrmMensajes.ShowDialog();
                        btnCancelar1.PerformClick();
                        return;
                    }

                    //Validar que el cliente pagador no sea un Niño
                    if (txtCedula.Text.Substring(0, (txtCedula.Text.Length) - (txtCedula.Text.Length - 1)) == "N" | txtCedula.Text.Substring(0, (txtCedula.Text.Length) - (txtCedula.Text.Length - 1)) == "n")
                    {
                        mensaje = "No está permitido emitir una factura a nombre de un menor de edad, modifique el cliente pagador";
                        rept = "Error";
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje(mensaje);
                        _FrmMensajes.ShowDialog();
                        btnCancelar1.PerformClick();
                        return;
                    }

                    //Validar que Exista existencia de inventario para empezar el proceso Solo para ordener PorPagar 
                    if(TB_CAORDSER.OrSer_Status == "004" && TB_CAORDSER.Cod_DetVta!= "02")
                    {
                        string Rep= Verificar_Existencia(TB_CAORDSER.NumOrdserv, TB_CAORDSER.Cod_DetVta, TB_CAORDSER.OrSer_Status);
                        if(Rep !="SATISFACTORIO")
                        {
                            return;
                        }
                    }


                    // Valido si el el saldo es 0 para relizar la validacion de la impresora 
                    if (TotalAbono == Math.Round(TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)), 2) && TB_CAORDSER.Cod_DetVta != "10")
                    {
                        if (_L_Facturacion.ValidaFactManual() == false)
                        {
                            if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar() == false)
                            {
                                ImprimirFacturaFiscall = false;
                                mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                                rept = "Error";
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(mensaje);
                                _FrmMensajes.ShowDialog();
                                btnCancelar1.PerformClick();
                                return;
                            }
                        }

                    }


                    // limpiamos TEMP_ABONO
                    _D_DetalleOrden.Limpiar_TEMP_ABONO(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision);

                    
                    // Agregamos los abonos que se encuentran en Tb_ABONO a la tabla Temporal
                    _D_DetalleOrden.InsertarDatos_TEMP_ABONO(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision);

                    if (TB_CAORDSER.Cod_Venta == "001") // Venta directa
                    {
                        if (TotalAbono == Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2)) //Factura
                        {
                            //Se valida que sea factura manual  y que el campo este vacio y que vaya a facturar para que pueda dar error 
                            if (TB_CAORDSER.Cod_DetVta != "10" && completo == false && TotalAbono == Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2))
                            {
                                mensaje = "El número de factura debe tener 7 dígitos y el número de control 10 dígitos";
                                rept = "Error";
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(mensaje);
                                _FrmMensajes.ShowDialog();
                                return;

                            }


                            //Registro los pagos en una tabla temporal 
                            rept = _L_Facturacion.LLenadoParametros(DgvAbonos);

                            // funcion para ejecutar todo el proceso de Facturacion en una sola transaccion 
                            if (rept == "SATISFACTORIO")
                            {
                                // validar el numero de factura, solo para impprimir factura manual 
                                completo = _L_Facturacion.ValidacionNumFact(TxtNumFact, TxtNroCorrelativo);

                                //// insertar abonos, actualizar caorser, ejecutar movimiento, insertar los billetes TB_BILLETE , emitir factura, Imprimir reporte, Enviar Dana, Actualizar fecha ofrecida
                                //string Estado = ProcesarPagos(TotalAbono, Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2), ReversoAutomatico, command);
                                //return;

                                bool existeCashea = Dt_Abonos.AsEnumerable()
                                         .Any(row => row.Field<string>("CodPago") == "024");

                                if (existeCashea)
                                {
                                    bool casheaOk = false;
                                    

                                    if (casheaStatusPago == "PENDING")
                                    {
                                        casheaOk = await ConfirmarOrdenCashea();
                                    }
                                    else
                                    {
                                        casheaOk = true;
                                    }

                                    // REAFIRMAR CURSOR AQUÍ
                                    Cursor.Current = customCursor;
                                    if (casheaOk)
                                    {
                                        // insertar abonos, actualizar caorser, ejecutar movimiento, insertar los billetes TB_BILLETE , emitir factura, Imprimir reporte, Enviar Dana, Actualizar fecha ofrecida
                                        Estado = await ProcesarPagos(TotalAbono, Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2), ReversoAutomatico, command);

                                        if (Estado == "SATISFACTORIO")
                                        {
                                            // RegistrarCuotasCashea
                                            ObtenerOrdenCashea();
                                            // REAFIRMAR CURSOR AQUÍ
                                            Cursor.Current = customCursor;
                                            ActualizarNroFacturaCashea();
                                            // REAFIRMAR CURSOR AQUÍ
                                            Cursor.Current = customCursor;
                                            return;
                                        }
                                        
                                    }
                                    else
                                    {
                                        return;
                                    }
                                }
                                else
                                {
                                    Estado = await ProcesarPagos(TotalAbono, Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2), ReversoAutomatico, command);
                                    return;
                                }
                            }


                        }
                        else //Abono
                        {
                            //mensaje = "El abono debe ser igual al total de la Orden" + lbMinAbo.Text + ",verifique";
                            mensaje = "No se permite abonar en venta directa";
                            rept = "Error";
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje(mensaje);
                            _FrmMensajes.ShowDialog();
                        }

                    }

                    if (TB_CAORDSER.Cod_Venta == "002" | TB_CAORDSER.Cod_Venta == "003" | TB_CAORDSER.Cod_Venta == "004") // trabajo convencional, lente contacto y reparacion
                    {
                        if (TB_CAORDSER.OrSer_Status == "004")
                        {
                            //Cashea  nuevo 07-06-2023
                            if (ValidarPagosIva(DgvAbonos) == true)
                            {
                                //Valido que se cancele el total de la orden
                                if (TotalAbono != Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2))
                                {
                                    mensaje = "No se permite abonar cuando se utiliza: " + Medio_Pago + " ,como medio de pago";
                                    rept = "Error";
                                    _FrmMensajes.co = 2;
                                    _FrmMensajes.avisomensaje(mensaje);
                                    _FrmMensajes.ShowDialog();
                                    return;
                                }
                            }

                            if (ValidarPagosCASHEA(DgvAbonos) == true)
                            {
                                //Valido que se cancele el total de la orden
                                if (TotalAbono != Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2))
                                {
                                    mensaje = "No se permite abonar con Cashea";
                                    rept = "Error";
                                    _FrmMensajes.co = 2;
                                    _FrmMensajes.avisomensaje(mensaje);
                                    _FrmMensajes.ShowDialog();
                                    return;
                                }
                            }

                            //if (!ValidarPagosPromociones(DgvAbonos))
                            //{
                            // return;                             
                            //}
                            if (TotalAbono == 0)
                            {
                                return;
                            }

                            bool tieneProm259 = _D_DetalleOrden.OrdenTieneProm259(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv);
                            bool exentoAuthPorProm259 = tieneProm259;

                            // REGLA: Promo 259 (Seguros Mercantil) con total de orden > $300 no puede
                            // facturarse en un solo proceso. La orden debe estar en estado "Abonada" (005),
                            // es decir, debe existir un abono previo antes de facturar el saldo completo.
                            // La venta directa (001) no aplica para esta promo y no se toca.
                            double totalOrdenUsd = Math.Round(TB_CAORDSER.Orser_Total_Mon ?? 0, 2);
                            double saldoConIgtf = Math.Round(TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)), 2);
                            if (tieneProm259 && totalOrdenUsd > 300 && TotalAbono >= saldoConIgtf)
                            {
                                mensaje = "No se puede emitir la factura de esta orden sin un abono previo";
                                rept = "Error";
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(mensaje);
                                _FrmMensajes.ShowDialog();
                                return;
                            }

                            if ((TotalAbono >= Convert.ToDouble(MinAbono) || exentoAuthPorProm259) && TotalAbono <= Math.Round(TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)), 2))
                            {
                                //Se valida que sea factura manual  y que el campo este vacio y que vaya a facturar para que pueda dar error 
                                if (completo == false && TotalAbono == Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2))
                                {
                                    mensaje = "El número de factura debe tener 7 dígitos y el número de control 10 dígitos";
                                    rept = "Error";
                                    _FrmMensajes.co = 2;
                                    _FrmMensajes.avisomensaje(mensaje);
                                    _FrmMensajes.ShowDialog();
                                    return;

                                }

                                //Registro los pagos en una tabla temporal 
                                rept = _L_Facturacion.LLenadoParametros(DgvAbonos);

                                // funcion para ejecutar todo el proceso de Facturacion en una sola transaccion 
                                if (rept == "SATISFACTORIO")
                                {
                                    // validar el numero de factura, solo para impprimir factura manual 
                                    completo = _L_Facturacion.ValidacionNumFact(TxtNumFact, TxtNroCorrelativo);
                                   
                                    bool existeCashea = Dt_Abonos.AsEnumerable()
                                         .Any(row => row.Field<string>("CodPago") == "024");

                                    
                                    if (existeCashea)
                                    {
                                        bool casheaOk = false;


                                        if (casheaStatusPago == "PENDING")
                                        {
                                            casheaOk = await ConfirmarOrdenCashea();
                                        }
                                        else
                                        {
                                            casheaOk = true;
                                        }

                                        if (casheaOk)
                                        {
                                            // insertar abonos, actualizar caorser, ejecutar movimiento, insertar los billetes TB_BILLETE , emitir factura, Imprimir reporte, Enviar Dana, Actualizar fecha ofrecida
                                            Estado = await ProcesarPagos(TotalAbono, Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2), ReversoAutomatico, command);

                                            // RegistrarCuotasCashea
                                            ObtenerOrdenCashea();
                                            // REAFIRMAR CURSOR AQUÍ
                                            Cursor.Current = customCursor;
                                            ActualizarNroFacturaCashea();
                                            // REAFIRMAR CURSOR AQUÍ
                                            Cursor.Current = customCursor;
                                            return;
                                        }
                                        else
                                        {
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        Estado = await ProcesarPagos(TotalAbono, Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2), ReversoAutomatico, command);
                                        return;
                                    }





                                }

                            }
                            else
                            {
                                //mensaje = "El abono debe ser igual o mayor al monto minimo " + lbMinAbo.Text + ", No esta autorizado a hacer este proceso, ¿Desea introducir una clave Autorizada para continuar ? , Seleccione una opcion";
                                mensaje = "El abono debe ser igual o mayor al 80% del total de la orden, de lo contrario debe solicitar clave autorizada. ¿Desea continuar?";
                                rept = "";

                                // Promo 259: exento de clave autorizada en cualquier abono (<80%, <50%, etc).
                                // No se muestra el aviso de clave; se procesa directo.
                                if (!tieneProm259)
                                {
                                    _FrmMensajes.co = 3;
                                    _FrmMensajes.avisomensaje(mensaje);
                                    _FrmMensajes.ShowDialog();
                                }

                                if (tieneProm259 || _FrmMensajes.DialogResult == DialogResult.OK)
                                {
                                    string Autoriza = "";
                                    Estado = "";

                                    // Pasas el parámetro directamente en el constructor
                                    FrmClaveAutorizada _FrmClaveAutorizada = new FrmClaveAutorizada("004");

                                    if (tieneProm259)
                                    {
                                        // Promo 259: exento de cualquier clave autorizada en cualquier abono (<80%, <50%, etc)
                                        Autoriza = "EXENTO PROMO 259";
                                        rept = _L_Facturacion.LLenadoParametros(DgvAbonos);
                                        _FrmClaveAutorizada.ClaveCorrecta = true;
                                    }
                                    else
                                    {
                                        // Lógica original sin promo 259
                                        //if (TotalAbono < Convert.ToDouble(MenorMinimoAbono))
                                        if (TotalAbono >= Convert.ToDouble(MenorMinimoAbono))
                                        {

                                            _FrmClaveGerente.ShowDialog();
                                            if (_FrmClaveGerente.ClaveCorrecta == true)

                                            {
                                                Autoriza = VariablesGlobales.UsuarioAutorizado_FrmClaveGerente;
                                                //Autoriza = _FrmClaveAutorizada.RetornoNombreUsuario();

                                                //Registro los pagos en una tabla temporal 
                                                rept = _L_Facturacion.LLenadoParametros(DgvAbonos);


                                            }

                                        }

                                        //else if (TotalAbono >= Convert.ToDouble(MenorMinimoAbono))
                                        else if (TotalAbono < Convert.ToDouble(MenorMinimoAbono))
                                        {
                                            _FrmClaveAutorizada.ShowDialog();

                                            if (_FrmClaveAutorizada.ClaveCorrecta == true)
                                            {
                                                //Autoriza = _FrmClaveGerente.RetornoNombreUsuario();
                                                Autoriza = VariablesGlobales.UsuarioAutorizado_FrmClaveAutorizada;

                                                //Registro los pagos en una tabla temporal 
                                                rept = _L_Facturacion.LLenadoParametros(DgvAbonos);


                                            }

                                        }
                                    }

                                    // funcion para ejecutar todo el proceso de Facturacion en una sola transaccion 
                                        if (rept == "SATISFACTORIO" && (_FrmClaveAutorizada.ClaveCorrecta == true || _FrmClaveGerente.ClaveCorrecta == true))
                                    {
                                        // validar el numero de factura, solo para impprimir factura manual 
                                        completo = _L_Facturacion.ValidacionNumFact(TxtNumFact, TxtNroCorrelativo);

                                        // insertar abonos, actualizar caorser, ejecutar movimiento, insertar los billetes TB_BILLETE , emitir factura, Imprimir reporte, Enviar Dana, Actualizar fecha ofrecida
                                        Estado = await ProcesarPagos(TotalAbono, Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2), ReversoAutomatico, command);

                                        if (Estado == "SATISFACTORIO")
                                        {
                                            string DescripAuditorAbono = "OS: " + TB_CAORDSER.NumOrdserv + ", Monto abono: " + Convert.ToString(TotalAbono) + ", Autoriza: " + Autoriza;
                                            _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "060", TB_USUARIO.COD_EMPLEADO, DescripAuditorAbono);
                                            return;
                                        }

                                    }
                                }

                            }

                            return;
                        }

                        if (TB_CAORDSER.OrSer_Status == "005") //Abonada
                        {
                            if (ValidarPagosIva(DgvAbonos) == true)
                            {
                                //Valido que se cancele el total de la orden
                                if (TotalAbono != Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2))
                                {
                                    mensaje = "No se permite abonar cuando se utiliza: " + Medio_Pago + " ,como medio de pago";
                                    rept = "Error";
                                    _FrmMensajes.co = 2;
                                    _FrmMensajes.avisomensaje(mensaje);
                                    _FrmMensajes.ShowDialog();
                                    return;
                                }
                            }

                            if (ValidarPagosCASHEA(DgvAbonos) == true)
                            {
                                //Valido que se cancele el total de la orden
                                if (TotalAbono != Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2))
                                {
                                    mensaje = "No se permite abonar con Cashea";
                                    rept = "Error";
                                    _FrmMensajes.co = 2;
                                    _FrmMensajes.avisomensaje(mensaje);
                                    _FrmMensajes.ShowDialog();
                                    return;
                                }
                            }

                            //if (!ValidarPagosPromociones(DgvAbonos))
                            //{
                            //    return;
                            //}

                            if (TotalAbono <= Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2))
                            {
                                //Se valida que sea factura manual  y que el campo este vacio y que vaya a facturar para que pueda dar error
                                if (completo == false && TotalAbono == Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2))
                                {
                                    mensaje = "El número de factura debe tener 7 dígitos y el número de control 10 dígitos";
                                    rept = "Error";
                                    _FrmMensajes.co = 2;
                                    _FrmMensajes.avisomensaje(mensaje);
                                    _FrmMensajes.ShowDialog();
                                    return;

                                }

                                //Registro los pagos en una tabla temporal 
                                rept = _L_Facturacion.LLenadoParametros(DgvAbonos);

                                // funcion para ejecutar todo el proceso en una sola transaccion 
                                if (rept == "SATISFACTORIO")
                                {
                                    // validar el numero de factura, solo para impprimir factura manual 
                                    completo = _L_Facturacion.ValidacionNumFact(TxtNumFact, TxtNroCorrelativo);

                                    // insertar abonos, actualizar caorser, ejecutar movimiento, insertar los billetes TB_BILLETE , emitir factura
                                    Estado = await ProcesarPagos(TotalAbono, Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2), ReversoAutomatico, command);
                                    return;
                                }

                            }

                            else
                            {
                                mensaje = "El abono debe ser menor al saldo total de la orden " + TB_CAORDSER.OrSer_Saldo.ToString() + ", verifique";
                                rept = "Error";
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(mensaje);
                                _FrmMensajes.ShowDialog();
                            }

                        }

                    }

                }


            }

            catch (Exception ex)
            {
                transaction.Rollback();

                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }

            finally
            {
                try
                {
                //    if (Estado == "SATISFACTORIO")
                //        command.Transaction.Commit();
                //    else
                //if ((command.Transaction != null && !rollbackRealizado))
                //    {
                //        command.Transaction.Rollback();
                //    }

                    LimpiarGrid();

                DataTable Pagos = _L_Facturacion.MostarPagosGrid(TB_CAORDSER.Cod_Sucursal, txtNumeroOrden.Text, TB_CAORDSER.Revision);

                if (Pagos != null && Pagos.Rows.Count > 0)
                {
                    CantAbonosPrevios = Pagos.Rows.Count;
                    DgvListadoOrdenes.DataSource = Pagos;
                    CrearObjetos();
                }

                CargarDatosOrden(txtNumeroOrden.Text, txtNombreCliente.Text, TB_CAORDSER.Revision);

                    this.Enabled = true;
                if (Estado == "SATISFACTORIO")//(rept == "SATISFACTORIO" || rept == "" || rept == "Error")
                {
                    btnCancelar1.PerformClick();

                       

                        HabilitacionControl("Habilitar");
                }
                else

                {
                    HabilitacionControl("Bloquear");
                }

                if (TxtStatus.Text == "Facturada" || TxtStatus.Text == "Anulada" )
                {
                    btnIngresar.Enabled = false;
                    BtnClientePagador.Visible = false;
                }

                else
                {
                    btnIngresar.Enabled = true;
                    BtnClientePagador.Visible = true;
                }

                    // 3. LIMPIEZA
                    Application.UseWaitCursor = false;
                    this.Cursor = Cursors.Default;
                    Cursor.Current = Cursors.Default;
                    this.Enabled = true;


                }

                catch (Exception ex)
                {
                    // Manejo de excepciones dentro del bloque finally
                    Console.WriteLine("Ocurrió un error en el boton btnProcesar1, bloque finally: " + ex.Message);
                    // Puedes registrar el error o mostrar un mensaje al usuario
                }
            }

           
        }

        public void CargarDatosOrden(string NumeroOrden, String NombreCliente, string Revison)
        {
            try
            {
                // Refresca la configuracion de servicios externos (CASHEA / GIFTCARD) cada
                // vez que se abre una orden. La instancia de FrmFacturacion la crea
                // FrmListaOrdenes una sola vez (L53), asi que el constructor corre una
                // unica vez y los cambios en TB_CONFIG_SERVICIOSEXTERNOS no se tomaban
                // hasta reiniciar la aplicacion. Se recarga aqui para tomar los cambios
                // en cada entrada a la orden sin reiniciar.
                CargarConfiguracionCashea();
                CargarConfiguracionGiftCard();

                // Si la configuracion de los metodos de pago externos no quedo cargada, la
                // orden NO se abre: sin BaseUrl no se puede cobrar con Cashea ni GiftCard.
                // Se corta antes de tocar la orden para no dejarla cargada a medias.
                if (string.IsNullOrWhiteSpace(ConfigServiciosExternos.Cashea_BaseUrl)
                    || string.IsNullOrWhiteSpace(ConfigServiciosExternos.GiftCard_BaseUrl))
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("Error: no se pudo cargar la configuracion de los metodos de pago externos (Cashea / GiftCard). No se puede abrir la orden.");
                    _FrmMensajes.ShowDialog();
                    return;
                }

                txtMontoBs.Enabled = false;
                // Actualizar la entidad TB_tasa 
                DateTime FechaActiva = _D_Inicio.DiaActivo();
                _D_Inicio.TasaDiaEuroEntidad(FechaActiva.ToString("yyyyMMdd"));
                _D_Inicio.TasaDiaDolarEntidad(FechaActiva.ToString("yyyyMMdd"));

                btnPrincipal.PerformClick();
                btnExamen.Enabled = false;
                btnDetalleOrden.Enabled = false;
                _L_Facturacion.DatosOrden(NumeroOrden, Revison);

                // Cambia la línea 2376 a esto:
                TB_FACTURAS.Nota  = null;
                _D_DetalleOrden.ObtenerFactura(TB_CAORDSER.NumOrdserv);

                ////agregado 19-05-2023 Para que se Actualize el Igtf de la Orden que viene de Epos
                if (TB_CAORDSER.OrSer_Status == "005" && TB_CAORDSER.Cod_DetVta !="10")
                {
                    DataTable Abonos = _D_DetalleOrden.RevisarAbonosIGTF_Epos(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision);
                    bool Actualizar = false;
                    if (Abonos != null)
                    {
                        foreach (DataRow drIgtf in Abonos.Rows)
                        {
                            if (drIgtf["Abo_IGTF"].ToString() == null | drIgtf["Abo_IGTF"].ToString() == "0,000000" | drIgtf["Abo_IGTF"].ToString() == "" | drIgtf["Abo_IGTF"].ToString() == "0.000000")
                            {
                                Actualizar = true;
                            }
                        }


                    }

                    if (Actualizar == true)
                    {
                        _D_DetalleOrden.ActualizarIgtf(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, TB_USUARIO.COD_USR);
                        //Actualizo la entidad TB_CAORDSER
                        _L_Facturacion.DatosOrden(NumeroOrden, Revison);
                    }
                }
                //Fin de lo agregado


                txtNumeroOrden.Text = TB_CAORDSER.NumOrdserv;
                //txtNombreVendedor.Text = TB_USUARIO.USER_NOMBRE + " " + TB_USUARIO.USER_APELLIDO; Muestra El usuario logeado y tiene que aparecer quien creo la orden
                txtNombreVendedor.Text = _D_DetalleOrden.BuscarUsuarioOrden(TB_CAORDSER.USER_Crea);
                txtCedula.Text = TB_CAORDSER.CTE_Nacio + "-" + TB_CAORDSER.CTE_CedIden;

                TxtFecha.Text = Convert.ToString(TB_CAORDSER.Fecha).Substring(0, 11);
                TxtStatus.Text = _L_Facturacion.StatusOrde(TB_CAORDSER.OrSer_Status);
                TxtMontoBs2.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TB_CAORDSER.VtaTotal).Replace(".", ",");
                TxtSaldoOrd.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TB_CAORDSER.OrSer_Saldo).Replace(".", ",");
                TxtMontoRef.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TB_CAORDSER.Orser_Total_Mon).Replace(".", ",");


                DataTable dtCliente = _D_DetalleOrden.BucarTB_CTEPPAL(TB_CAORDSER.CTE_CedIden, TB_CAORDSER.CTE_Nacio);

                if (dtCliente.Rows.Count > 0)
                {
                    foreach (DataRow drItem in dtCliente.Rows)
                    {
                        string PrimerNombre = drItem["CTE_PNombre"].ToString();
                        string PrimerApellido = drItem["CTE_PApellido"].ToString();
                        txtNombreCliente.Text = PrimerNombre + " " + PrimerApellido;
                        break;
                    }

                }
                else
                {
                    txtNombreCliente.Text = NombreCliente;
                }

                // Corrección IA: Autocompletar cliente pagador si la orden tiene alguna línea con promoción 259
                // y se inactiva el botón BtnClientePagador en ese caso; en ordenes normales se habilita de nuevo
                if (_D_DetalleOrden.OrdenTieneProm259(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv) && Math.Round(TB_CAORDSER.OrSer_Saldo_Mon ?? 0, 2) <= 300)
                {
                    txtCedula.Text = "J-000901805";

                    // IA: el nombre del cliente pagador se lee desde TB_CTEPPAL (J-000901805) en lugar de quedar fijo
                    DataTable dtSegurosMercantil = _D_DetalleOrden.BucarTB_CTEPPAL("000901805", "J");
                    string nombreMercantil = "MERCANTIL SEGUROS, C.A.";
                    if (dtSegurosMercantil != null && dtSegurosMercantil.Rows.Count > 0)
                    {
                        string pNombre = dtSegurosMercantil.Rows[0]["CTE_PNombre"].ToString().Trim();
                        string pApellido = dtSegurosMercantil.Rows[0]["CTE_PApellido"].ToString().Trim();
                        string nombreCompleto = (pNombre + " " + pApellido).Trim();
                        if (!string.IsNullOrEmpty(nombreCompleto))
                            nombreMercantil = nombreCompleto;
                    }
                    txtNombreCliente.Text = nombreMercantil;
                    BtnClientePagador.Enabled = false;
                }
                else
                {
                    BtnClientePagador.Enabled = true;
                }

                // Si el cliente de la orden tiene convenio de alianza (008 Alianza Condominio,
                // 009 Alianza Topochal, 010 Alianza Parkplay) y ese convenio tiene cliente
                // pagador, se muestran la cedula y el nombre del pagador del convenio en
                // lugar del cliente de la orden.
                //
                // Se aplica DESPUES del bloque de Seguro Mercantil (promocion 259 con saldo
                // <= 300) porque cuando hay convenio de alianza el pagador del convenio
                // manda sobre el pagador de la promocion. Cuando no hay convenio de
                // alianza, el comportamiento es exactamente el de antes.
                AplicarClientePagadorAlianza(TB_CAORDSER.CTE_CedIden, TB_CAORDSER.CTE_Nacio);

                _L_Facturacion.BuscarTlfCorreo(NumeroOrden);
                TxtTelefono.Text = _L_Facturacion.TlfCliente;
                TxtCorreo.TextAlign = HorizontalAlignment.Center;

                TxtCorreo.Text = _L_Facturacion.CorreoCliente;

                if (TB_CAORDSER.OrSer_Saldo != 0)
                {
                    DataTable dtPago = _D_DetalleOrden.TEMP_ABONO(TB_CAORDSER.Cod_Sucursal, txtNumeroOrden.Text, TB_CAORDSER.Revision);
                    Double totalpagos = 0;
                    foreach (DataRow drPago in dtPago.Rows)
                    {
                        totalpagos = totalpagos + (Convert.ToDouble(drPago["Abo_Monto"].ToString()));
                    }

                    TxtAbono.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", totalpagos).Replace(".", ",");
                }

                else
                {
                    TxtAbono.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TB_CAORDSER.OrSer_Saldo).Replace(".", ",");
                }

                TxtSaldoRef.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TB_CAORDSER.OrSer_Saldo_Mon).Replace(".", ",");

                if (TB_CAORDSER.OrSer_Saldo_Mon != 0)
                {
                    TxtAbonoRef.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", (TB_CAORDSER.Orser_Total_Mon - TB_CAORDSER.OrSer_Saldo_Mon)).Replace(".", ",");
                }

                else
                {
                    TxtAbonoRef.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", (TB_CAORDSER.OrSer_Saldo_Mon)).Replace(".", ",");
                }

                TxtIgtfOrd.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", (Math.Round(Convert.ToDecimal(TB_CAORDSER.VtaImpuestoIGTF), 2))).Replace(".", ",");
              

                if (TxtStatus.Text == "Facturada" || TxtStatus.Text == "Anulada")
                {
                    btnIngresar.Enabled = false;
                    BtnClientePagador.Visible = false;
                }

                else
                {
                    btnIngresar.Enabled = true;
                    BtnClientePagador.Visible = true;
                }

                ColorearStatus();

                //Cargar el Examen y el Detalle de la orden ( LLenar el TabPage )

                LLenar_Datos_Convencional();
                LLenar_Datos_Orden();

                // si la orden es Contacto no mostrar las medidas de la montura 
                if (TxtTrabajo.Text.Replace(" ", "") == "CONTACTO")
                {
                    label67.Visible = false;
                    DgvMontura.Visible = false;
                    label69.Location = new Point(-4, 212);
                    DgvObservaMon.Location = new Point(-4, 243);
                }
                else
                {
                    label67.Visible = true;
                    DgvMontura.Visible = true;
                    label67.Location = new Point(-4, 212);
                    DgvMontura.Location = new Point(-4, 243);
                    label69.Location = new Point(-4, 294);
                    DgvObservaMon.Location = new Point(-4, 325);

                }

                //El numero de Factura a las ordenes Facturadas o Anuladas 
                if (TB_CAORDSER.OrSer_Status == "002" | TB_CAORDSER.OrSer_Status == "003")
                {
                    //_D_DetalleOrden.ObtenerFactura(TB_CAORDSER.NumOrdserv);
                    label3.Location = new Point(20, 12);
                    txtNumeroOrden.Location = new Point(24, 37);
                    txtNumeroFactura.Text = TB_FACTURAS.Fact_Num;
                    label72.Location = new Point(126, 12);
                    txtNumeroFactura.Location = new Point(130, 37);

                    if (TB_CAORDSER.OrSer_Status == "002" || (TB_CAORDSER.OrSer_Status == "003" && TB_CAORDSER.Nota == true))
                    {
                        txtNombreVendedor.Text = _D_DetalleOrden.BuscarUsuarioOrden(TB_FACTURAS.USER_Crea);
                        txtNumeroFactura.Visible = true;
                        label72.Visible = true;
                    }
                    else
                    {
                        txtNombreVendedor.Text = _D_DetalleOrden.BuscarUsuarioOrden(TB_CAORDSER.USER_Crea);
                        txtNumeroFactura.Visible = false;
                        label72.Visible = false;
                    }


                }
                else
                {
                    label3.Location = new Point(45, 12);
                    txtNumeroOrden.Location = new Point(48, 37);
                    label72.Visible = false;
                    txtNumeroFactura.Visible = false;
                }


                if (TxtStatus.Text == "Facturada" || TxtStatus.Text == "Anulada")
                {
                    toolTip1.ShowAlways = false;
                    toolTip1.Active = false;

                      if ( (TB_TASA_Dolar.Tasa is null) | (TB_TASA_Euro.Tasa is null) )
                      {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe registrar la tasa del día");
                        _FrmMensajes.ShowDialog();
                        return;
                      }
                

                }
                else
                {
                    if ((TB_TASA_Dolar.Tasa is null) | (TB_TASA_Euro.Tasa is null))
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe registrar la tasa del día");
                        _FrmMensajes.ShowDialog();
                        btnIngresar.Enabled = false;
                        return;
                    }


                    double IgtfAbonado = Convert.ToDouble(TxtIgtfOrd.Text.Replace(".", "")) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos).Replace(".", ""));

                    string saldo_bolivares = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")) )), 2));
                    string saldo_ref = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", ""))) / TB_TASA_Dolar.Tasa), 2));
                    saldo_ref = string.Format("{0:#,0.00}", Convert.ToDecimal(saldo_ref));
                    saldo_bolivares = string.Format("{0:#,0.00}", Convert.ToDecimal(saldo_bolivares));
                    // Crear un nuevo componente ToolTip
                    toolTip1.ShowAlways = true;
                    toolTip1.Active = true;
                    //toolTip1.SetToolTip(this.label12, "Saldo BS sin IGTF: " + saldo_bolivares);
                    //toolTip1.SetToolTip(this.label16, "Saldo $ sin IGTF: " + saldo_ref);
                    toolTip1.SetToolTip(this.label12, "Saldo BS con IGTF: " + saldo_bolivares);
                    toolTip1.SetToolTip(this.label16, "Saldo $ con IGTF: " + saldo_ref);
                }

                // toolTip2 para Ordenes Facturadas con clientes distinto 
                if (TxtStatus.Text == "Facturada")
                {
                    _D_DetalleOrden.ObtenerFactura(TB_CAORDSER.NumOrdserv);

                    if (txtCedula.Text != TB_FACTURAS.CTE_NacioPAG + "-" + TB_FACTURAS.CTE_CedIdenPAG)
                    {
                        toolTip2.ShowAlways = true;
                        toolTip2.Active = true;
                        toolTip2.SetToolTip(this.label14, "Cédula del Cliente Pagador: : " + TB_FACTURAS.CTE_NacioPAG + " " + TB_FACTURAS.CTE_CedIdenPAG);
                        DataTable dtCliente2 = _D_DetalleOrden.BucarTB_CTEPPAL(TB_FACTURAS.CTE_CedIdenPAG, TB_FACTURAS.CTE_NacioPAG);

                        if (dtCliente.Rows.Count > 0)
                        {
                            foreach (DataRow drItem in dtCliente2.Rows)
                            {
                                string PrimerNombre = drItem["CTE_PNombre"].ToString();
                                string PrimerApellido = drItem["CTE_PApellido"].ToString();
                                toolTip2.SetToolTip(this.label7, "Nombre del Cliente Pagador: : " + PrimerNombre + " " + PrimerApellido);
                                break;
                            }

                        }
                    }

                    else
                    {
                        toolTip2.ShowAlways = false;
                        toolTip2.Active = false;
                        
                    }

                }
                else
                {
                    toolTip2.ShowAlways = false;
                    toolTip2.Active = false;
                }

            }

            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }


            // nuevo 18-08-2023 Poner las unidades de mil 
            TxtMontoBs2.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(TxtMontoBs2.Text));
            TxtSaldoOrd.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(TxtSaldoOrd.Text));
            TxtAbono.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(TxtAbono.Text));
            TxtMontoRef.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(TxtMontoRef.Text));
            TxtSaldoRef.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(TxtSaldoRef.Text));
            TxtAbonoRef.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(TxtAbonoRef.Text));
            TxtIgtfOrd.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(TxtIgtfOrd.Text));

            if (TxtStatus.Text == "Facturada" || TxtStatus.Text == "Anulada" || TxtStatus.Text == "Reversada")
            {
                double IgtfAbonado_2 = Convert.ToDouble(TxtIgtfOrd.Text.Replace(".", "")) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos).Replace(".", ""));
                string saldo_bolivares_2 = Convert.ToString(Math.Round((double)(Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", ""))), 2));
                saldo_bolivares_2 = string.Format("{0:#,0.00}", Convert.ToDecimal(saldo_bolivares_2));
                string saldo_ref_2 = Convert.ToString(Math.Round((double)(Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")) / TB_TASA_Dolar.Tasa), 2));
                saldo_ref_2 = string.Format("{0:#,0.00}", Convert.ToDecimal(saldo_ref_2));
                TxtSaldoRef_2.Text = saldo_ref_2;
                TxtSaldoOrd_2.Text = saldo_bolivares_2;
            }
            else
            { 

            // 02/12/2024 Mostrar el saldo de la orden sin el Igtf en un nuevo Texbox y colocar el Texbox orig
            // inal que si tiene el salgo con Igtf Oculto 
            double IgtfAbonado_2 = Convert.ToDouble(TxtIgtfOrd.Text.Replace(".", "")) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos).Replace(".", ""));
            string saldo_bolivares_2 = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")) - IgtfAbonado_2)), 2));
            saldo_bolivares_2 = string.Format("{0:#,0.00}", Convert.ToDecimal(saldo_bolivares_2));
            
                string saldo_ref_2 = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")) - IgtfAbonado_2) / TB_TASA_Dolar.Tasa), 2));
            saldo_ref_2 = string.Format("{0:#,0.00}", Convert.ToDecimal(saldo_ref_2));
                if (TB_CAORDSER.OrSer_Status == "004")
                {
                    TxtSaldoRef_2.Text = TxtMontoRef.Text;
                }
                else
                {
                    TxtSaldoRef_2.Text = saldo_ref_2;
                }
                TxtSaldoOrd_2.Text = saldo_bolivares_2;
            }


        // nuevo 21-08-2023 llenar los texbox de vuelto en bs y dolares
        DataTable dt = _D_DetalleOrden.Buscar_Cambios_Realizados(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv);
            foreach (DataRow row in 
                dt.Rows)
            {
                textBox8.Text = string.Format("{0:#,0.00}", row["TotalPagomovilBolivares"].ToString() == "" ? (Decimal?)0.00 : Convert.ToDecimal(row["TotalPagomovilBolivares"].ToString()));
                TxtCambioRef.Text = string.Format("{0:#,0.00}", row["TotalPagomovilDolares"].ToString() == "" ? (Decimal?)0.00 : Convert.ToDecimal(row["TotalPagomovilDolares"].ToString()));
                return;
            }

        }

        /// <summary>
        /// Devuelve el conjunto de promociones aplicadas en las lineas del detalle de la
        /// orden actual (se leen de SP_CPOS_CONSULTA_ORDEN, tabla 1, columna COD_Prom).
        /// Se usa para decidir si el pagador de alianza aplica a esta orden.
        /// Si no se puede leer el detalle se devuelve un conjunto vacio: en ese caso no
        /// se asigna pagador de alianza (comportamiento silencioso).
        /// </summary>
        private HashSet<string> ObtenerPromosDeLaOrden()
        {
            var promos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                DataSet ds = _D_DetalleOrden.OptenerDetalleOrdenCompleto(
                    TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, null);

                if (ds != null && ds.Tables.Count > 1)
                {
                    foreach (DataRow row in ds.Tables[1].Rows)
                    {
                        string cod = row["COD_Prom"]?.ToString()?.Trim() ?? "";
                        if (!string.IsNullOrEmpty(cod))
                            promos.Add(cod);
                    }
                }
            }
            catch
            {
                // Si no se puede leer el detalle, se devuelve vacío: no se asigna pagador de alianza.
            }
            return promos;
        }

        /// <summary>
        /// Coloca en txtCedula y txtNombreCliente el cliente pagador del convenio de
        /// alianza (008 Alianza Condominio, 009 Alianza Topochal, 010 Alianza Parkplay)
        /// del cliente de la orden.
        ///
        /// Solo se asigna si la promocion asociada al convenio (TB_CONVENIOS.Cod_Prom)
        /// esta aplicada en alguna linea del detalle de la orden. Si el cliente no tiene
        /// convenio de alianza, el convenio no tiene cliente pagador configurado o la
        /// promo del convenio no esta en la orden, no se modifica txtCedula ni
        /// txtNombreCliente. Ademas, si la orden tiene la promo 259 (Seguros Mercantil)
        /// el pagador de Mercantil manda y no se sobreescribe.
        ///
        /// Los valores se dejan en CedulaCtePagadorAlianza y NombreCtePagadorAlianza para
        /// que el patron "guardar / cargar / restaurar" de btnIngresar_Click pueda
        /// distinguir el pagador del convenio de un pagador elegido a mano por el usuario.
        /// </summary>
        private void AplicarClientePagadorAlianza(string cedula, string nacio)
        {
            CedulaCtePagadorAlianza = null;
            NombreCtePagadorAlianza = null;

            try
            {
                if (string.IsNullOrWhiteSpace(cedula) || string.IsNullOrWhiteSpace(nacio))
                {
                    return;
                }

                HashSet<string> promosOrden = ObtenerPromosDeLaOrden();

                // Si la orden tiene promo 259, el pagador de Mercantil manda y no se toca.
                if (promosOrden.Contains("259"))
                    return;

                // Convenios del cliente (TB_CTEPPAL.CodConvenios): "001" o "001,008".
                string codConvenios = _L_Cliente.ObtenerCodConveniosCliente(cedula, nacio);

                if (string.IsNullOrWhiteSpace(codConvenios))
                {
                    return;
                }

                TB_CONVENIO pagador = _L_Cliente.ObtenerClientePagadorAlianza(codConvenios, promosOrden);

                if (pagador == null)
                {
                    return;
                }

                // Se escribe siempre con el formato Nacio-Cedula porque el resto del
                // formulario separa la nacionalidad de la cedula con Substring(0,1) y
                // Substring(2, ...).
                CedulaCtePagadorAlianza = pagador.CTE_NACIOPAGADOR + "-" + pagador.CTE_CEDULAPAGADOR;
                txtCedula.Text = CedulaCtePagadorAlianza;

                // Nombre del cliente pagador del convenio: se lee de TB_CTEPPAL con la
                // nacionalidad y la cedula del pagador (no el nombre del cliente de la
                // orden). Si el pagador no tiene fila o el nombre viene vacio, txtNombreCliente
                // se deja como esta: no se vacia ni se inventa un valor.
                string nombrePagador = _L_Cliente.ObtenerNombreCliente(pagador.CTE_CEDULAPAGADOR, pagador.CTE_NACIOPAGADOR);

                if (!string.IsNullOrWhiteSpace(nombrePagador))
                {
                    NombreCtePagadorAlianza = nombrePagador;
                    txtNombreCliente.Text = nombrePagador;
                }
                else
                {
                    Console.WriteLine("No se encontro el nombre del cliente pagador del convenio de alianza: " + CedulaCtePagadorAlianza);
                }

                // El pagador queda determinado por el convenio, por lo que se desactiva el
                // boton de cliente pagador para que el cajero no lo cambie.
                BtnClientePagador.Enabled = false;
            }
            catch (Exception ex)
            {
                // La carga de la orden no puede fallar por no poder leer el pagador del
                // convenio: se deja txtCedula como estaba.
                CedulaCtePagadorAlianza = null;
                NombreCtePagadorAlianza = null;
                Console.WriteLine("Error al aplicar el cliente pagador del convenio de alianza: " + ex.Message);
            }
        }

        private void txtMontoBs_Validating(object sender, CancelEventArgs e)
        {

            if (txtMontoBs.Text == "")
            {
                txtMontoBs.Text = "0,00";
            }
            else
            {
                BolivaresConveridos(Convert.ToDouble(txtMontoBs.Text), txtMontoBs);
                //-----------ConvertirBolivares---------------------------
                //txtMontoBs.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", txtMontoBs.Text).Replace(".", ",");
            }

        }

        private void btnCancelar1_Click(object sender, EventArgs e)
        {
            // Suponiendo que el nombre del banco se guarda en la columna "Banco"
            
            bool existeCashea = Dt_Abonos.AsEnumerable()
                                         .Any(row => row.Field<string>("CodPago") == "024");

            if (existeCashea && TB_CAORDSER.OrSer_Status != "002")
            {
                CancelarOrdenCashea();
            }
            
           
            LimpiaVariablesIdAbonoPagoMovil();
            VisualizarPanel("MostrarFormulario");
            LimpiarNotasCredito();
            TxtNumFact.Text = _D_DetalleOrden.ParametroSerieManual();
            TxtNroCorrelativo.Text = "";
            HabilitacionControl("Habilitar");
            Dt_PagoMovil.Clear();


        }

        private void txtRef_Validating(object sender, CancelEventArgs e)
        {
            if (txtRef.Text == "")
            {
                txtRef.Text = "0,00";
            }
            else
            {
                txtRef.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", txtRef.Text).Replace(".", ",");
            }

            //if (TxtRecibidoREF.Text == "")
            //{
            //    TxtRecibidoREF.Text = "0,00";
            //}
            //else
            //{
            //    TxtRecibidoREF.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TxtRecibidoREF.Text).Replace(".", ",");
            //}

           

            BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
            //-----------ConvertirBolivares---------------------------
            //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

            string Resultado_Parametro = _D_DetalleOrden.TB_PARAMETRO("ActivaIGTF");
            bool Cobro_IGTF = Convert.ToBoolean(Convert.ToInt32(Resultado_Parametro));
            double MontoFaltanteIgtfbs = 0.00;
            if (Cobro_IGTF == true)
            {
                 MontoFaltanteIgtfbs = Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) * 0.03;
            }
            else
            {
                MontoFaltanteIgtfbs = 0.00;
            }

            double IgtfAbonado = Convert.ToDouble(TxtIgtfOrd.Text.Replace(".", ""))+ Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos).Replace(".", ""));

            if (CbxMoneda.SelectedIndex.ToString() == "0")
            {

                if (Math.Round((double)((Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - IgtfAbonado) / TB_TASA_Dolar.Tasa), 2) >= (txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)))
                {
                    _L_Facturacion.ConvertirDolaresBolivares(txtRef, txtMonto2Bs, CbxMoneda.Text);
                    txtIGTF.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", _L_Facturacion.CalculoIgtf(txtNumeroOrden, txtMonto2Bs.Text.Replace(".", ""), DgvAbonos)).Replace(".", ",");
                    txtTranferencia.Focus();

                    if (Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text)) >= Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)))
                    {
                        TxtVuelto.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)), 2));
                        //TxtMontoPagoMovil.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round(Convert.ToDouble(TB_TASA_Dolar.Tasa) * ((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text))), 2));
                        Double OtrosAbonos = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));
                        string saldo_bolivares = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")))), 2));
                        //fact solo con divisa o haciendo un pago sin cambiar el monto
                        //if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text))
                        //{
                        //    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - (Convert.ToDouble(TxtSaldoOrd.Text) + Convert.ToDouble(txtIGTF.Text)), 2));
                        //}
                        //else
                        //{
                        //if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text) || OtrosAbonos > 0)
                        //{
                        //    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(saldo_bolivares) - OtrosAbonos) + Convert.ToDouble(txtIGTF.Text)), 2));
                        //}
                        //else
                        //{
                        //    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(txtRef.Text)) * Convert.ToDouble(txtTasaFact.Text)), 2));
                        //}
                    }

                }
                else
                {

                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("El monto a pagar deber ser menor o igual a su saldo sin IGTF");
                    _FrmMensajes.ShowDialog();
                    e.Cancel = true;
                    txtRef.Text = "";
                    txtRef.Focus();

                }
            }

            if (CbxMoneda.SelectedIndex.ToString() == "1")
            {
                if (TB_TASA_Euro.Tasa != 0 && TB_TASA_Euro.Tasa != null)
                {
                    if (Math.Round((double)((Convert.ToDouble(txtMontoBs.Text.Replace(".","")) - IgtfAbonado) / TB_TASA_Euro.Tasa), 2) >= (txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)))
                    {
                        _L_Facturacion.ConvertirDolaresBolivares(txtRef, txtMonto2Bs, CbxMoneda.Text);
                        txtIGTF.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", _L_Facturacion.CalculoIgtf(txtNumeroOrden, txtMonto2Bs.Text.Replace(".", ""), DgvAbonos)).Replace(".", ",");
                        txtTranferencia.Focus();


                        if (Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text)) >= Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)))
                        {
                            TxtVuelto.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)), 2));
                            //TxtMontoPagoMovil.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round(Convert.ToDouble(TB_TASA_Euro.Tasa) * ((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text))), 2));
                            Double OtrosAbonos = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));
                            string saldo_bolivares = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")))), 2));
                            //fact solo con divisa o haciendo un pago sin cambiar el monto
                            //if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text))
                            //{
                            //    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - (Convert.ToDouble(TxtSaldoOrd.Text) + Convert.ToDouble(txtIGTF.Text)), 2));
                            //}
                            //else
                            //{
                            if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text) || OtrosAbonos > 0)
                            {
                                TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(saldo_bolivares) - OtrosAbonos) + Convert.ToDouble(txtIGTF.Text)), 2));
                            }
                            else
                            {
                                TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(txtRef.Text)) * Convert.ToDouble(txtTasaFact.Text)), 2));
                            }
                        }

                    }

                    else
                    {

                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("El monto a pagar deber ser menor o igual a su saldo sin IGTF");
                        _FrmMensajes.ShowDialog();
                        txtRef.Text = "";
                        txtRef.Focus();

                    }

                }

                else
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("Debe Actualizar la Tasa de las Monedas y Activación de Secuencia Diaria, verifique");
                    _FrmMensajes.ShowDialog();
                }

            }



        }

        private void txtRef_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                LimpiarTxbox();
            }
        }

        private void txtMontoBs_KeyDown(object sender, KeyEventArgs e)
        {
            Double Bolivares = 0.00;
            Double TotalAbono = 0.00;
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    //lo agrego para validar que los numeros ingresados en el textbox de monto tengan los separadores adecuados cuando se presiona enter A.H 
                    if (string.IsNullOrEmpty(txtMontoBs.Text) && txtMontoBs.Text == "") txtMontoBs.Text = "0,00";
                    else
                    {
                        txtMontoBs.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(txtMontoBs.Text));
                    }




                    Bolivares = (txtMontoBs.Text == "" ? (Double)0.00 : Convert.ToDouble(txtMontoBs.Text.Replace(".", "")));
                    TotalAbono = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));

                    if (CbxMetodosPago.Text == "Efectivo")
                    {
                        if (txtMontoBs.Text != "" && txtMontoBs.Text != "0.00" && txtMontoBs.Text != "0" && Bolivares <= (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                        {
                            if (Bolivares > 0)
                            {
                                _L_Facturacion.GuardarAbonoGrid(2,Dt_Abonos, CbxMetodosPago.Text, "Bolivares", "", txtMontoBs.Text, "", DtpFecha.Value.ToString(), CbxMetodosPago.SelectedValue.ToString());
                                
                                BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                                //-----------ConvertirBolivares---------------------------
                                //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                                LimpiarTxbox();
                            }
                        }
                        else
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                            _FrmMensajes.ShowDialog();

                        }
                    }

                    
                    if (CbxMetodosPago.Text == "Iva Retenido")
                    {
                        if (txtMontoBs.Text != "" && txtMontoBs.Text != "0.00" && txtMontoBs.Text != "0" && Bolivares <= (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                        {
                            if (Bolivares > 0)
                            {
                                _L_Facturacion.GuardarAbonoGrid(2,Dt_Abonos, CbxMetodosPago.Text, "Bolivares", "", txtMontoBs.Text, "", DtpFecha.Value.ToString(), CbxMetodosPago.SelectedValue.ToString(), "000");
                                BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                                //-----------ConvertirBolivares---------------------------
                                //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                                LimpiarTxbox();
                            }
                        }

                        else
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                            _FrmMensajes.ShowDialog();
                        }

                    }

                    if (CbxMetodosPago.Text == "ISLR Retenido")
                    {
                        if (txtMontoBs.Text != "" && txtMontoBs.Text != "0.00" && txtMontoBs.Text != "0" && Bolivares <= (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                        {
                            if (Bolivares > 0)
                            {
                                _L_Facturacion.GuardarAbonoGrid(2,Dt_Abonos, CbxMetodosPago.Text, "Bolivares", "", txtMontoBs.Text, "", DtpFecha.Value.ToString(), CbxMetodosPago.SelectedValue.ToString(), "000");
                                BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                                //-----------ConvertirBolivares---------------------------
                                //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                                LimpiarTxbox();
                            }
                        }
                        else
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                            _FrmMensajes.ShowDialog();
                        }

                    }

                    if (CbxMetodosPago.Text == "Impuesto Municipal")
                    {
                        if (txtMontoBs.Text != "" && txtMontoBs.Text != "0.00" && txtMontoBs.Text != "0" && Bolivares <= (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                        {
                            if (Bolivares > 0)
                            {
                                _L_Facturacion.GuardarAbonoGrid(2, Dt_Abonos, CbxMetodosPago.Text, "Bolivares", "", txtMontoBs.Text, "", DtpFecha.Value.ToString(), CbxMetodosPago.SelectedValue.ToString(), "000");
                                BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                                //-----------ConvertirBolivares---------------------------
                                //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                                LimpiarTxbox();
                            }
                        }
                        else
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                            _FrmMensajes.ShowDialog();
                        }

                    }

                    
                }

            }

            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }

            finally
            {
                if (Bolivares < 0)
                {
                    MessageBox.Show("El Monto No puede ser Negativo", "Verifique", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMontoBs.Text = "";
                    txtMontoBs.Focus();
                }

            }

        }


        private void CbxMetodosPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            _procesandoPagoCashea = false;
            BtnConsultarGiftCard.Visible = false;
            txtTranferencia.Text = "";
            txtTranferencia.ForeColor = System.Drawing.Color.Black;
            lblMensajeCashea.Visible = false;

            if (!CbxMetodosPago.Focused) return;

            if (CbxMetodosPago.SelectedIndex != -1)
            {
                //Tasa
                label74.Visible = false;
                txtTasaFact.Visible = false;
                //TOTAL REF
                label73.Visible  = false;
                txtTotalRef.Visible = false;

                if (CbxMetodosPago.Text == "Transferencia Divisa")
                {
                    _L_Facturacion.LLenarComboboxBancos(CbxBanco, true, "TRDIV");
                    //CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    //CbxBanco.SelectedIndex = 1;
                    txtMonto2Bs.Enabled = false;
                    txtRef.Enabled = true; ;
                    txtMontoBs.Enabled = false;

                    //agregado nuevo 17-05-2023
                    DataTable dt = _D_DetalleOrden.BucarTotalAbonosRealizados(TB_CAORDSER.NumOrdserv);
                    Double Igtf_TotalAboTranferenciaDolar = Math.Round(Convert.ToDouble(dt.Rows[0]["TotalPagoIgtf"].ToString()), 2);
                    Igtf_TotalAboTranferenciaDolar = Igtf_TotalAboTranferenciaDolar + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos));
                    Double montoDonacion = Convert.ToDouble(dt.Rows[0]["PrecioDonacion"].ToString());
                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                    //-----------ConvertirBolivares---------------------------
                    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                    string Resultado_Parametro = _D_DetalleOrden.TB_PARAMETRO("ActivaIGTF");
                    bool Cobro_IGTF = Convert.ToBoolean(Convert.ToInt32(Resultado_Parametro));

                    if(Cobro_IGTF == true && TB_CAORDSER.Cod_DetVta != "10")
                    {
                        double MontoFaltanteIgtfbs = (Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - Igtf_TotalAboTranferenciaDolar) * 0.03;

                        txtRef.Text = Convert.ToString(Math.Round(((Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) + MontoFaltanteIgtfbs) / Convert.ToDouble(TB_TASA_Dolar.Tasa)), 2));
                        txtIGTF.Text = Convert.ToString(_L_Facturacion.CalculoIgtf(txtNumeroOrden, Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - montoDonacion - Igtf_TotalAboTranferenciaDolar), DgvAbonos));

                    }
                    else
                    {
                        txtRef.Text = Convert.ToString(Math.Round((Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) / Convert.ToDouble(TB_TASA_Dolar.Tasa)), 2));
                    }



                    //modificado 17-05-2023
                    //txtIGTF.Text = Convert.ToString(_L_Facturacion.CalculoIgtf(txtNumeroOrden, Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - Igtf_TotalAboTranferenciaDolar), DgvAbonos));
                    BolivaresConveridos(Convert.ToDouble(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) + Convert.ToDouble(txtIGTF.Text)), txtMonto2Bs);
                    //txtMonto2Bs.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) + Convert.ToDouble(txtIGTF.Text));
                    VisualizarPanel("MostrarPanelSecundario");

                    label26.Visible = false;
                    txtCVC.Enabled = false;
                    txtCVC.Visible = false;
                    CbxTarjeta.Visible = false;
                    CbxTarjeta.Enabled = false;
                    txtVence.Enabled = false;
                    txtVence.Visible = false;
                    label24.Visible = false;
                    txtCheque.Enabled = false;
                    txtCheque.Visible = false;
                    label15.Visible = true;
                    label27.Visible = false;
                    label22.Visible = true;
                    label28.Visible = false;
                    CbxMoneda.Enabled = true;
                    _L_Facturacion.ComboboxTipoMonedaTranferenciaDivisa(CbxMoneda,txtTasaFact);
                    CbxMoneda.SelectedIndex = 0;
                    label5.Visible = true;
                    CbxMoneda.Visible = true;
                    label42.Visible = true;
                    txtIGTF.Visible = true;
                    LbePagoMovil.Visible = false;
                    label4.Visible = true;
                    txtRef.Visible = true;
                    label21.Visible = true;
                    DtpFecha.Visible = true;
                    TxtVuelto.Visible = true;
                    CbxMetodosPago2.Visible = true;
                    label41.Visible = true;
                    LblMontoBillete.Visible = false;
                    CbxBillete.Visible = false;
                    LblCodBillete.Visible = false;
                    TxtCodBillete.Visible = false;
                    DgvBilletes.Visible = false;
                    LblBancoRecep.Visible = false;
                    CbxBancoRecp.Visible = false;
                    label45.Text = "Banco";
                    label28.Text = "N° Cuenta/Tarjeta";
                    Bs.Text = "Monto en Bs.";
                    Bs.Visible = true;
                    CbxPunto_Venta.Visible = false;
                    TxtVuelto.Visible = false;
                    TxtVuelto.Enabled = false;
                    label6.Visible = false;
                    FalBod = false;
                    Validar_FalBod(CbxBanco, txtTranferencia);

                    //Tasa
                    label74.Location = new System.Drawing.Point(418, 53);
                    txtTasaFact.Location = new System.Drawing.Point(418, 75);
                    label74.Visible = true;
                    txtTasaFact.Visible = true;

                    //REF
                    label4.Location = new System.Drawing.Point(33, 118);
                    txtRef.Location = new System.Drawing.Point(33, 140);

                    //FECHA
                    label21.Location = new System.Drawing.Point(417, 183);
                    DtpFecha.Location = new System.Drawing.Point(417, 205);

                    //NRO TRN
                    label22.Location = new System.Drawing.Point(225, 183);
                    txtTranferencia.Location = new System.Drawing.Point(225, 205);

                    //BNCO
                    label45.Location = new System.Drawing.Point(33, 183);
                    CbxBanco.Location = new System.Drawing.Point(33, 205);

                    //Reubicacion de los objetos 
                    label41.Location = new System.Drawing.Point(33, 53);
                    CbxMetodosPago2.Location = new System.Drawing.Point(33, 75);
                    label5.Location = new System.Drawing.Point(226, 53);
                    CbxMoneda.Location = new System.Drawing.Point(226, 75);
                    //label4.Location = new System.Drawing.Point(418, 53);
                    //txtRef.Location = new System.Drawing.Point(418, 75);
                    //label45.Location = new System.Drawing.Point(33, 118);
                    //CbxBanco.Location = new System.Drawing.Point(33, 140);
                    label42.Location = new System.Drawing.Point(225, 118);
                    txtIGTF.Location = new System.Drawing.Point(225, 140);
                    Bs.Location = new System.Drawing.Point(417, 118);
                    txtMonto2Bs.Location = new System.Drawing.Point(417, 140);
                    //label22.Location = new System.Drawing.Point(33, 183);
                    //txtTranferencia.Location = new System.Drawing.Point(33, 205);
                    //label21.Location = new System.Drawing.Point(225, 183);
                    //DtpFecha.Location = new System.Drawing.Point(225, 205);
                    btnCancelar2.Location = new Point(370, 255);
                    btnProcesar2.Location = new Point(491, 255);


                    // Tamaño de la fuente 
                    Bs.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label22.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label41.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label5.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label4.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label45.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label42.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label21.Font = new Font("Century Gothic", 12, FontStyle.Bold);


                    // Tamaño de los Objetos 
                    PnlSecundario.Size = new System.Drawing.Size(618, 300);
                    label2.Size = new System.Drawing.Size(617, 35);
                    label41.Size = new System.Drawing.Size(140, 19);
                    CbxMetodosPago2.Size = new System.Drawing.Size(168, 21);

                    label5.Size = new System.Drawing.Size(121, 19);
                    CbxMoneda.Size = new System.Drawing.Size(168, 21);
                    label4.Size = new System.Drawing.Size(42, 19);
                    txtRef.Size = new System.Drawing.Size(168, 21);
                    label45.Size = new System.Drawing.Size(168, 21);
                    CbxBanco.Size = new System.Drawing.Size(168, 21);
                    label42.Size = new System.Drawing.Size(168, 21);
                    txtIGTF.Size = new System.Drawing.Size(168, 21);
                    Bs.Size = new System.Drawing.Size(168, 21);
                    txtMonto2Bs.Size = new System.Drawing.Size(168, 21);
                    label22.Size = new System.Drawing.Size(168, 21);
                    txtTranferencia.Size = new System.Drawing.Size(168, 21);
                    label21.Size = new System.Drawing.Size(168, 21);
                    DtpFecha.Size = new System.Drawing.Size(168, 21);

                    txtTranferencia.Visible = true;
                    CbxBanco.Visible = true;
                    CbxBanco.Enabled = true;
                    label45.Visible = true;

                }

                if (CbxMetodosPago.Text == "Efectivo Divisa")
                {
                    _L_Facturacion.LLenarComboboxBancos2(CbxBanco, true);
                    //CbxMetodosPago2.SelectedIndex = 3;
                    CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    CbxBanco.SelectedIndex = 1;
                    txtMonto2Bs.Enabled = false;
                    txtRef.Enabled = true; ;
                    txtMontoBs.Enabled = false;
                    DataTable dt = _D_DetalleOrden.BucarTotalAbonosRealizados(TB_CAORDSER.NumOrdserv);
                    Double Igtf_TotalAboTranferenciaDolar = Math.Round(Convert.ToDouble(dt.Rows[0]["TotalPagoIgtf"].ToString()), 2);
                    Igtf_TotalAboTranferenciaDolar = Igtf_TotalAboTranferenciaDolar + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos));
                    Double montoDonacion = Convert.ToDouble(dt.Rows[0]["PrecioDonacion"].ToString());
                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                    //-----------ConvertirBolivares---------------------------
                    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                    string Resultado_Parametro = _D_DetalleOrden.TB_PARAMETRO("ActivaIGTF");
                    bool Cobro_IGTF = Convert.ToBoolean(Convert.ToInt32(Resultado_Parametro));

                    if (Cobro_IGTF == true && TB_CAORDSER.Cod_DetVta != "10")
                    {
                        double MontoFaltanteIgtfbs = (Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - Igtf_TotalAboTranferenciaDolar) * 0.03;

                        txtRef.Text = Convert.ToString(Math.Round(((Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) + MontoFaltanteIgtfbs) / Convert.ToDouble(TB_TASA_Dolar.Tasa)), 2));
                        txtIGTF.Text = Convert.ToString(_L_Facturacion.CalculoIgtf(txtNumeroOrden, Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - montoDonacion - Igtf_TotalAboTranferenciaDolar), DgvAbonos));

                    }
                    else
                    {
                        txtRef.Text = Convert.ToString(Math.Round((Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) / Convert.ToDouble(TB_TASA_Dolar.Tasa)), 2));
                    }

                    //txtIGTF.Text = Convert.ToString(_L_Facturacion.CalculoIgtf(txtNumeroOrden, Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - Igtf_TotalAboTranferenciaDolar), DgvAbonos));

                    BolivaresConveridos(Convert.ToDouble(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) + Convert.ToDouble(txtIGTF.Text)), txtMonto2Bs);
                    //txtMonto2Bs.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) + Convert.ToDouble(txtIGTF.Text));
                    VisualizarPanel("MostrarPanelSecundario");
                    _L_Facturacion.ComboboxTipoMonedaTranferenciaDivisa(CbxMoneda, txtTasaFact );

                    label26.Visible = false;
                    txtCVC.Enabled = false;
                    txtCVC.Visible = false;
                    CbxTarjeta.Visible = false;
                    CbxTarjeta.Enabled = false;
                    txtVence.Enabled = false;
                    txtVence.Visible = false;
                    label24.Visible = false;
                    txtCheque.Enabled = false;
                    txtCheque.Visible = false;
                    label15.Visible = true;
                    label27.Visible = false;
                    label5.Visible = true;
                    label28.Visible = false;
                    CbxMoneda.Enabled = true;
                    CbxMoneda.SelectedIndex = 0;
                    CbxMoneda.Visible = true;
                    label42.Visible = true;
                    txtIGTF.Visible = true;
                    label4.Visible = true;
                    txtRef.Visible = true;
                    label21.Visible = true;
                    label6.Visible = true;
                    TxtVuelto.Visible = true;
                    CbxMetodosPago2.Visible = true;
                    label41.Visible = true;
                    LblBancoRecep.Visible = false;
                    CbxBancoRecp.Visible = false;
                    CbxBanco.Enabled = false;
                    CbxBanco.Visible = false;
                    label45.Visible = false;
                    TxtRecibidoREF.Visible = true;
                    label71.Visible = true;
                    lbCedulaPago.Visible = true;
                    CbxNacionalidadPagoMovil.Visible = true;
                    TxtCedulaPagoMovil.Visible = true;
                    lbCedularPago.Visible = true;
                    CbxCelularPagoMovil.Visible = true;
                    TxtCedularPagoMovil.Visible = true;
                    lbMontoPago.Visible = true;
                    TxtMontoPagoMovil.Visible = true;
                    lbBancoPago.Visible = true;
                    CbxBancoPagoMovil.Visible = true;
                    label22.Visible = false;
                    txtTranferencia.Visible = false;
                    label21.Visible = false;
                    DtpFecha.Visible = false;
                    LbePagoMovil.Visible = true;
                    LblMontoBillete.Visible = true;
                    CbxBillete.Visible = true;
                    LblCodBillete.Visible = true;
                    TxtCodBillete.Visible = true;
                    DgvBilletes.Visible = true;
                    FalBod = true;
                    label45.Text = "Banco";
                    label28.Text = "N° Cuenta/Tarjeta";
                    Bs.Text = "Monto en Bs.";
                    label71.Text = "Recibido REF.";

                    Validar_FalBod(CbxBanco, txtTranferencia);
                    CbxBanco.SelectedIndex = 0;
                    LLenar_Datos_PagoMovil();
                    LimpiarDgvBilletes();
                    LimpiarCamposBill();
                    Dt_Billetes.Rows.Clear();

                    //txtTotalRef.Visible = true;
                    //label73.Visible = true;

                    txtTasaFact.Visible = true;
                    label74.Visible = true;
                    Bs.Visible = true;
                    Bs.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label71.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    LblMontoBillete.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    LblCodBillete.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label5.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label42.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label41.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label4.Font = new Font("Century Gothic", 12, FontStyle.Bold);

                    //Tasa
                    label74.Location = new System.Drawing.Point(418, 53);
                    txtTasaFact.Location = new System.Drawing.Point(418, 75);
                    label74.Visible = true;
                    txtTasaFact.Visible = true;

                    //REF
                    label4.Location = new System.Drawing.Point(33, 118);
                    txtRef.Location = new System.Drawing.Point(33, 140);

                    //IGTF
                    label42.Location = new System.Drawing.Point(226, 118);
                    txtIGTF.Location = new System.Drawing.Point(226, 140);

                    //TOTAL REF
                    label73.Location = new System.Drawing.Point(418, 118);
                    txtTotalRef.Location = new System.Drawing.Point(418, 140);

                    //MONTO BS
                    Bs.Location = new System.Drawing.Point(418, 180);
                    txtMonto2Bs.Location = new System.Drawing.Point(418, 202);

                    //SERIAL BILLETE
                    LblCodBillete.Location = new System.Drawing.Point(33, 240);
                    TxtCodBillete.Location = new System.Drawing.Point(33, 262);

                    //DENOM BILLETE
                    LblMontoBillete.Location = new System.Drawing.Point(226, 240);
                    CbxBillete.Location = new System.Drawing.Point(226, 262);

                    lbCedulaPago.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    lbMontoPago.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    lbBancoPago.Font = new Font("Century Gothic", 12, FontStyle.Bold);


                    //RECIBIDO REF
                    label71.Location = new System.Drawing.Point(33, 180);
                    TxtRecibidoREF.Location = new System.Drawing.Point(33, 202);

                    //VUELTO
                    label6.Location = new System.Drawing.Point(226, 180);
                    TxtVuelto.Location = new System.Drawing.Point(226, 202);

                    //Reubicacion de los objetos 




                    DgvBilletes.Location = new System.Drawing.Point(33, 300);
                    label5.Location = new System.Drawing.Point(226, 53);
                   
                    label41.Location = new System.Drawing.Point(33, 53);
                    
       
                    CbxMoneda.Location = new System.Drawing.Point(226, 75);
                   
                    CbxMetodosPago2.Location = new System.Drawing.Point(33, 75);
                  
                    LbePagoMovil.Location = new System.Drawing.Point(0, 378);
                    btnProcesar2.Location = new System.Drawing.Point(512, 568);
                    btnCancelar2.Location = new System.Drawing.Point(391, 568);
                    lbCedulaPago.Location = new System.Drawing.Point(33, 432);
                    CbxNacionalidadPagoMovil.Location = new System.Drawing.Point(33, 453);
                    TxtCedulaPagoMovil.Location = new System.Drawing.Point(81, 453);
                    lbCedularPago.Location = new System.Drawing.Point(223, 432);
                    CbxCelularPagoMovil.Location = new System.Drawing.Point(223, 453);
                    TxtCedularPagoMovil.Location = new System.Drawing.Point(280, 453);
                    lbMontoPago.Location = new System.Drawing.Point(33, 503);
                    lbBancoPago.Location = new System.Drawing.Point(419, 432);
                    CbxBancoPagoMovil.Location = new System.Drawing.Point(419, 453);
                    TxtMontoPagoMovil.Location = new System.Drawing.Point(33, 525);


                    // Tamaño de los Objetos 
                    PnlSecundario.Size = new System.Drawing.Size(653, 617);
                    TxtMontoPagoMovil.Size = new System.Drawing.Size(168, 21);
                    CbxBancoPagoMovil.Size = new System.Drawing.Size(168, 21);
                    lbBancoPago.Size = new System.Drawing.Size(59, 19);
                    lbMontoPago.Size = new System.Drawing.Size(57, 19);
                    TxtCedularPagoMovil.Size = new System.Drawing.Size(122, 21);
                    CbxCelularPagoMovil.Size = new System.Drawing.Size(54, 21);
                    lbCedularPago.Size = new System.Drawing.Size(157, 19);
                    TxtCedulaPagoMovil.Size = new System.Drawing.Size(122, 21);
                    CbxNacionalidadPagoMovil.Size = new System.Drawing.Size(46, 21);
                    lbCedulaPago.Size = new System.Drawing.Size(176, 19);
                    TxtRecibidoREF.Size = new System.Drawing.Size(168, 21);
                    label71.Size = new System.Drawing.Size(107, 19);
                    TxtCodBillete.Size = new System.Drawing.Size(168, 21);
                    LblMontoBillete.Size = new System.Drawing.Size(207, 19);
                    CbxBillete.Size = new System.Drawing.Size(168, 24);
                    LblCodBillete.Size = new System.Drawing.Size(133, 19);
                    DgvBilletes.Size = new System.Drawing.Size(553, 75);
                    label5.Size = new System.Drawing.Size(121, 19);
                    label42.Size = new System.Drawing.Size(41, 19);
                    label41.Size = new System.Drawing.Size(140, 19);
                    label6.Size = new System.Drawing.Size(58, 19);
                    Bs.Size = new System.Drawing.Size(100, 19);
                    txtMonto2Bs.Size = new System.Drawing.Size(168, 21);
                    TxtVuelto.Size = new System.Drawing.Size(168, 21);
                    CbxMoneda.Size = new System.Drawing.Size(168, 21);
                    btnCancelar2.Size = new System.Drawing.Size(105, 30);
                    btnProcesar2.Size = new System.Drawing.Size(104, 30);
                    txtIGTF.Size = new System.Drawing.Size(168, 21);
                    CbxMetodosPago2.Size = new System.Drawing.Size(168, 21);
                    label4.Size = new System.Drawing.Size(42, 19);
                    txtRef.Size = new System.Drawing.Size(168, 21);
                    label2.Size = new System.Drawing.Size(653, 35);
                    LbePagoMovil.Size = new System.Drawing.Size(653, 35);

                    double reftotal = Convert.ToDouble(txtRef.Text.Replace(".", ""));
                    double igtftotal = Convert.ToDouble(txtIGTF.Text.Replace(".", ""));
                    double tasa = Convert.ToDouble(txtTasaFact.Text.Replace(".", ""));

                    //txtTotalRef.Text = Convert.ToString(reftotal + (igtftotal / tasa));
                    txtTotalRef.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(reftotal + (igtftotal)));



                }

                if (CbxMetodosPago.Text == "Transferencia")
                {
                    _L_Facturacion.LLenarComboboxBancos(CbxBanco, false,"TR");
                    _L_Facturacion.LLenarCbxBancoRecp(CbxBancoRecp, false,"TRR");
                    //CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    CbxMoneda.SelectedIndex = 2;
                    txtMonto2Bs.Enabled = true;

                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                    //-----------ConvertirBolivares---------------------------
                    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                    BolivaresConveridos(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")), txtMonto2Bs);
                    //txtMonto2Bs.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")));

                    txtRef.Enabled = false;
                    txtRef.Visible = false;
                    txtMontoBs.Enabled = false;
                    VisualizarPanel("MostrarPanelSecundario");
                    label28.Visible = false;
                    label22.Visible = true;
                    label26.Visible = false;
                    txtCVC.Enabled = false;
                    txtCVC.Visible = false;
                    CbxTarjeta.Visible = false;
                    CbxTarjeta.Enabled = false;
                    txtVence.Enabled = false;
                    txtVence.Visible = false;
                    label24.Visible = false;
                    txtCheque.Enabled = false;
                    txtCheque.Visible = false;
                    label15.Visible = true;
                    label27.Visible = false;
                    label21.Visible = true;
                    DtpFecha.Visible = true;
                    CbxMoneda.Enabled = false;
                    CbxMoneda.Visible = false;
                    label5.Visible = false;
                    label42.Visible = false;
                    txtIGTF.Visible = false;
                    LbePagoMovil.Visible = false;
                    label4.Visible = false;
                    CbxMetodosPago2.Visible = true;
                    label41.Visible = true;
                    LblMontoBillete.Visible = false;
                    CbxBillete.Visible = false;
                    LblCodBillete.Visible = false;
                    TxtCodBillete.Visible = false;
                    DgvBilletes.Visible = false;
                    label6.Visible = false;
                    TxtVuelto.Visible = false;
                    LblBancoRecep.Visible = true;
                    CbxBancoRecp.Visible = true;
                    CbxBancoRecp.Enabled = true;

                    // Corrección IA: Promo 259 -> preseleccionar bancos emisor y receptor con CODBAN 112 (SEGUROS MERCANTIL),
                    // sin depender del nombre
                    if (_D_DetalleOrden.OrdenTieneProm259(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv) && Math.Round(TB_CAORDSER.OrSer_Saldo_Mon ?? 0, 2) <= 300)
                    {
                        CbxBanco.SelectedValue = "112";
                        CbxBancoRecp.SelectedValue = "112";
                        CbxBanco.Enabled = false;
                        CbxBancoRecp.Enabled = false;
                    }

                    Bs.Visible = true;
                    

                    label45.Text = "Banco Emisor";
                    label28.Text = "N° Cuenta/Tarjeta";
                    Bs.Text = "Monto";


                    // Tamaño de la fuente 
                    Bs.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label22.Font = new Font("Century Gothic", 12, FontStyle.Bold);

                    //Reubicacion de los objetos 
                    btnCancelar2.Location = new System.Drawing.Point(165, 249);
                    btnProcesar2.Location = new System.Drawing.Point(285, 249);
                    label41.Location = new System.Drawing.Point(32, 54);
                    Bs.Location = new System.Drawing.Point(32, 184);
                    txtMonto2Bs.Location = new System.Drawing.Point(33, 206);
                    CbxMetodosPago2.Location = new System.Drawing.Point(33, 76);
                    txtTranferencia.Location = new System.Drawing.Point(33, 144);
                    label22.Location = new System.Drawing.Point(32, 121);
                    CbxBanco.Location = new System.Drawing.Point(218, 76);
                    label45.Location = new System.Drawing.Point(218, 54);
                    label21.Location = new System.Drawing.Point(218, 184);
                    DtpFecha.Location = new System.Drawing.Point(218, 206);
                    LblBancoRecep.Location = new System.Drawing.Point(218, 121);
                    CbxBancoRecp.Location = new System.Drawing.Point(218, 144);

                    // Tamaño de los Objetos 
                    PnlSecundario.Size = new System.Drawing.Size(424, 299);
                    label2.Size = new System.Drawing.Size(423, 35);
                    btnCancelar2.Size = new System.Drawing.Size(105, 30);
                    btnProcesar2.Size = new System.Drawing.Size(104, 30);
                    label41.Size = new System.Drawing.Size(140, 19);
                    Bs.Size = new System.Drawing.Size(57, 19);
                    txtMonto2Bs.Size = new System.Drawing.Size(168, 25);
                    CbxMetodosPago2.Location = new System.Drawing.Point(33, 76);
                    txtTranferencia.Size = new System.Drawing.Size(168, 25);
                    label22.Size = new System.Drawing.Size(134, 19);
                    CbxBanco.Size = new System.Drawing.Size(168, 25);
                    label45.Size = new System.Drawing.Size(59, 19);
                    label21.Size = new System.Drawing.Size(58, 19);
                    DtpFecha.Size = new System.Drawing.Size(168, 25);
                    LblBancoRecep.Size = new System.Drawing.Size(132, 19);
                    CbxBancoRecp.Size = new System.Drawing.Size(168, 25);

                    txtTranferencia.Visible = true;
                    CbxBanco.Visible = true;
                    //Corrección IA: No habilitar si promo 259 y saldo ref <= 300
                    if (_D_DetalleOrden.OrdenTieneProm259(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv) && Math.Round(TB_CAORDSER.OrSer_Saldo_Mon ?? 0, 2) <= 300)
                        CbxBanco.Enabled = false;
                    else
                        CbxBanco.Enabled = true;
                    //Fin Corrección IA
                    label45.Visible = true;

                }

                if (CbxMetodosPago.Text == "Pago Móvil")
                {
                    _L_Facturacion.LLenarComboboxBancos(CbxBanco, false, "PM");
                    _L_Facturacion.LLenarCbxBancoRecp(CbxBancoRecp, false, "PMR");
                    //CbxMetodosPago2.SelectedIndex = 8;
                    CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    CbxMoneda.SelectedIndex = 2;
                    txtMonto2Bs.Enabled = true;

                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                    //-----------ConvertirBolivares---------------------------
                    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);
                    BolivaresConveridos(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")), txtMonto2Bs);
                    //txtMonto2Bs.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".","")));


                    txtRef.Enabled = false;
                    txtRef.Visible = false;
                    txtMontoBs.Enabled = false;
                    VisualizarPanel("MostrarPanelSecundario");
                    label28.Visible = false;
                    label22.Visible = true;
                    label26.Visible = false;
                    txtCVC.Enabled = false;
                    txtCVC.Visible = false;
                    CbxTarjeta.Visible = false;
                    CbxTarjeta.Enabled = false;
                    txtVence.Enabled = false;
                    txtVence.Visible = false;
                    label24.Visible = false;
                    txtCheque.Enabled = false;
                    txtCheque.Visible = false;
                    label15.Visible = true;
                    label27.Visible = false;
                    CbxMoneda.Enabled = false;
                    CbxMoneda.Visible = false;
                    label5.Visible = false;
                    label42.Visible = false;
                    txtIGTF.Visible = false;
                    label4.Visible = false;

                    label21.Visible = true;
                    DtpFecha.Visible = true;
                    CbxMetodosPago2.Visible = true;
                    label41.Visible = true;
                    LblMontoBillete.Visible = false;
                    CbxBillete.Visible = false;
                    LblCodBillete.Visible = false;
                    TxtCodBillete.Visible = false;
                    DgvBilletes.Visible = false;
                    label6.Visible = false;
                    TxtVuelto.Visible = false;
                    LblBancoRecep.Visible = true;
                    CbxBancoRecp.Visible = true;
                    CbxBancoRecp.Enabled = true;
                    label49.Visible = false;
                    CbxPunto_Venta.Visible = false;
                    //CbxPunto_Venta.Enabled = false;
                    LbePagoMovil.Visible = false;
                   
                    label45.Text = "Banco Emisor";
                    label28.Text = "Referencia";
                    Bs.Text = "Monto";

                    Bs.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label22.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label41.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label22.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label45.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label21.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    LblBancoRecep.Font = new Font("Century Gothic", 12, FontStyle.Bold);

                    //Reubicacion de los objetos 
                    btnCancelar2.Location = new System.Drawing.Point(165, 249);
                    btnProcesar2.Location = new System.Drawing.Point(285, 249);
                    label41.Location = new System.Drawing.Point(32, 54);
                    Bs.Location = new System.Drawing.Point(32, 184);
                    txtMonto2Bs.Location = new System.Drawing.Point(33, 206);
                    CbxMetodosPago2.Location = new System.Drawing.Point(33, 76);
                    txtTranferencia.Location = new System.Drawing.Point(33, 144);
                    label22.Location = new System.Drawing.Point(32, 121);
                    CbxBanco.Location = new System.Drawing.Point(218, 76);
                    label45.Location = new System.Drawing.Point(218, 54);
                    label21.Location = new System.Drawing.Point(218, 184);
                    DtpFecha.Location = new System.Drawing.Point(218, 206);
                    LblBancoRecep.Location = new System.Drawing.Point(218, 121);
                    CbxBancoRecp.Location = new System.Drawing.Point(218, 144);


                    // Tamaño de los Objetos 
                    PnlSecundario.Size = new System.Drawing.Size(424, 299);
                    label2.Size = new System.Drawing.Size(423, 35);
                    btnCancelar2.Size = new System.Drawing.Size(105, 30);
                    btnProcesar2.Size = new System.Drawing.Size(104, 30);
                    label41.Size = new System.Drawing.Size(140, 19);
                    Bs.Size = new System.Drawing.Size(57, 19);
                    txtMonto2Bs.Size = new System.Drawing.Size(168, 25);
                    CbxMetodosPago2.Location = new System.Drawing.Point(33, 76);
                    txtTranferencia.Size = new System.Drawing.Size(168, 25);
                    label22.Size = new System.Drawing.Size(134, 19);
                    CbxBanco.Size = new System.Drawing.Size(168, 25);
                    label45.Size = new System.Drawing.Size(59, 19);
                    label21.Size = new System.Drawing.Size(58, 19);
                    DtpFecha.Size = new System.Drawing.Size(168, 25);
                    LblBancoRecep.Size = new System.Drawing.Size(132, 19);
                    CbxBancoRecp.Size = new System.Drawing.Size(168, 25);

                    txtTranferencia.Visible = true;
                    CbxBanco.Visible = true;
                    CbxBanco.Enabled = true;
                    label45.Visible = true;
                    Bs.Visible = true;

                    //// SELECIONAR EL BANCO Plaza
                    for (int i = 0; i < CbxBancoRecp.Items.Count; i++)
                    {
                        if (CbxBancoRecp.Text != "BANCO PLAZA")
                            CbxBancoRecp.SelectedIndex = i;
                        else
                            break;


                    }

                }

                if (CbxMetodosPago.Text == "Cheque")
                {
                    _L_Facturacion.LLenarComboboxBancos(CbxBanco, false,"DEB");
                    CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    //CbxMoneda.SelectedIndex = 2;
                    CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    txtMonto2Bs.Enabled = true;
                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                    //-----------ConvertirBolivares---------------------------
                    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);
                    BolivaresConveridos(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")), txtMonto2Bs);
                    //txtMonto2Bs.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".","")));

                    txtRef.Enabled = false;
                    txtMontoBs.Enabled = false;
                    VisualizarPanel("MostrarPanelSecundario");
                    txtCheque.Enabled = true;
                    txtCheque.Visible = true;
                    label24.Visible = true;
                    txtRef.Visible = false;
                    label4.Visible = false;
                    label28.Visible = true;
                    label22.Visible = false;

                    label26.Visible = false;
                    txtCVC.Visible = false;
                    txtCVC.Enabled = false;
                    CbxTarjeta.Visible = false;
                    CbxTarjeta.Enabled = false;
                    label15.Visible = true;

                    label5.Visible = false;
                    CbxMoneda.Enabled = false;

                    label5.Visible = false;
                    CbxMoneda.Visible = false;

                    label42.Visible = false;
                    txtIGTF.Visible = false;

                    label4.Visible = false;
                    txtRef.Visible = false;
                   


                    // agregadp para el billete de falbod  13/06/2023
                    LblMontoBillete.Visible = false;
                    CbxBillete.Visible = false;
                    LblCodBillete.Visible = false;
                    TxtCodBillete.Visible = false;
                    DgvBilletes.Visible = false;

                    // Agregadp para el banco receptor de transferencia 22/06/2023
                    LblBancoRecep.Visible = false;
                    CbxBancoRecp.Visible = false;
                    label45.Text = "Banco";
                    label28.Text = "N° Cuenta/Tarjeta";

                    label41.Location = new Point(4, 43);
                    CbxMetodosPago2.Location = new Point(8, 66);
                    Bs.Text = "Monto en Bs";
                    txtTranferencia.Size = new Size(175, 21);
                }

                if (CbxMetodosPago.Text == "Debito")
                {
                    _L_Facturacion.LLenarComboboxBancos(CbxBanco, false,"DEB");
                    //CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    CbxMoneda.SelectedIndex = 2;
                    txtMonto2Bs.Enabled = true;
                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                    //-----------ConvertirBolivares---------------------------
                    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);
                    BolivaresConveridos(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")), txtMonto2Bs);
                    //txtMonto2Bs.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".","")));
                    txtRef.Visible = false;
                    txtRef.Enabled = false; ;
                    txtMontoBs.Enabled = false;
                    VisualizarPanel("MostrarPanelSecundario");
                    label28.Visible = true;
                    label22.Visible = false;
                    label4.Visible = false;
                    label27.Visible = false;
                    label26.Visible = false;
                    txtCVC.Enabled = false;
                    txtCVC.Visible = false;
                    CbxTarjeta.Visible = false;
                    CbxTarjeta.Enabled = false;
                    txtVence.Enabled = false;
                    txtVence.Visible = false;
                    label24.Visible = false;
                    txtCheque.Enabled = false;
                    txtCheque.Visible = false;
                    label15.Visible = true;
                    label5.Visible = false;
                    CbxMoneda.Enabled = false;
                    CbxMoneda.Visible = false;
                    label42.Visible = false;
                    txtIGTF.Visible = false;
                    label21.Visible = false;
                    DtpFecha.Visible = false;
                    label6.Visible = false;
                    TxtVuelto.Visible = false;
                    CbxMetodosPago2.Visible = true;
                    label41.Visible = true;
                    _L_Facturacion.LLenarComboboxTipoPunto(CbxPunto_Venta, "TD");
                    label49.Visible = true;
                    CbxPunto_Venta.Visible = true;
                    LblMontoBillete.Visible = false;
                    CbxBillete.Visible = false;
                    LblCodBillete.Visible = false;
                    TxtCodBillete.Visible = false;
                    DgvBilletes.Visible = false;
                    LblBancoRecep.Visible = false;
                    CbxBancoRecp.Visible = false;
                    LbePagoMovil.Visible = false;
                    Bs.Visible = true;

                    label45.Text = "Banco";
                    label28.Text = "N° Tarjeta";
                    Bs.Text = "Monto";

                    Bs.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label22.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label41.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label45.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label28.Font = new Font("Century Gothic", 12, FontStyle.Bold);

                    //Reubicacion de los objetos 
                    btnCancelar2.Location = new Point(165, 249);
                    btnProcesar2.Location = new Point(285, 249);
                    label41.Location = new Point(32, 52);
                    CbxMetodosPago2.Location = new Point(32, 76);
                    label45.Location = new Point(219, 52);
                    CbxBanco.Location = new Point(218, 76);
                    label28.Location = new Point(32, 121);
                    txtTranferencia.Location = new Point(32, 144);
                    Bs.Location = new Point(219, 121);
                    txtMonto2Bs.Location = new Point(219, 144);
                    label49.Location = new Point(32, 184);
                    CbxPunto_Venta.Location = new Point(32, 206);

                    // Tamaño de los Objetos 
                    PnlSecundario.Size = new Size(424, 299);
                    label2.Size = new Size(423, 35);
                    CbxMetodosPago2.Size = new Size(168, 25);
                    CbxBanco.Size = new Size(168, 25);
                    txtTranferencia.Size = new Size(168, 25);
                    CbxPunto_Venta.Size = new Size(168, 25);
                    txtMonto2Bs.Size = new Size(168, 25);


                    txtTranferencia.Visible = true;
                    CbxBanco.Visible = true;
                    CbxBanco.Enabled = true;
                    label45.Visible = true;

                }
                //Cashea mas cuotas
                if (CbxMetodosPago.SelectedValue.ToString()  == "025")
                {
                    if (TB_CAORDSER.Cod_DetVta == "10" && _D_DetalleOrden.TB_PARAMETRO("GiftCardCashea") == "0")
                    {
                        mostrarError("No puede usar este tipo de pago");
                        return;
                    }
                    bool Cashea = _L_Facturacion.Verificar_Pago_CACHEA(DgvAbonos,TB_CAORDSER.OrSer_Status);
                    if (Cashea == false)
                    {
                      
                        _L_Facturacion.LLenarComboboxBancos2(CbxBanco, false);
                        //CbxMetodosPago2.SelectedIndex = 0;
                        CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                        CbxMoneda.SelectedIndex = 2;
                        BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                        //-----------ConvertirBolivares---------------------------
                        //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);
                        BolivaresConveridos(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")), txtMonto2Bs);
                        //txtMonto2Bs.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".","")));

                        txtRef.Enabled = false;
                        txtRef.Visible = false;
                        txtMontoBs.Enabled = false;
                        VisualizarPanel("MostrarPanelSecundario");
                        label28.Visible = true;
                        label22.Visible = false;
                        label4.Visible = false;
                        label27.Visible = false;
                        label26.Visible = false;
                        txtCVC.Enabled = false;
                        txtCVC.Visible = false;
                        CbxTarjeta.Visible = false;
                        CbxTarjeta.Enabled = false;
                        txtVence.Enabled = false;
                        txtVence.Visible = false;
                        label24.Visible = false;
                        txtCheque.Enabled = false;
                        txtCheque.Visible = false;
                        label15.Visible = true;
                        CbxMoneda.Enabled = false;
                        label5.Visible = false;
                        CbxMoneda.Visible = false;
                        label42.Visible = false;
                        txtIGTF.Visible = false;
                        label21.Visible = false;
                        DtpFecha.Visible = false;
                        DtpFecha.Text = DateTime.Now.ToShortDateString();
                        label6.Visible = false;
                        TxtVuelto.Visible = false;
                        CbxMetodosPago2.Visible = true;
                        label41.Visible = true;
                        _L_Facturacion.LLenarComboboxTipoPunto(CbxPunto_Venta, "TD");
                        label49.Visible = false;
                        CbxPunto_Venta.Visible = false;
                        LblMontoBillete.Visible = false;
                        CbxBillete.Visible = false;
                        LblCodBillete.Visible = false;
                        TxtCodBillete.Visible = false;
                        DgvBilletes.Visible = false;
                        LblBancoRecep.Visible = false;
                        CbxBancoRecp.Visible = false;
                        CbxBanco.Visible = false;
                        txtMonto2Bs.Enabled = true;
                        label45.Visible = false;
                        CbxBanco.Enabled = false;
                        LbePagoMovil.Visible = false;
                        Bs.Visible = true;

                        label28.Text = "N° Tarjeta";
                        CbxBanco.SelectedIndex = 30;
                        Bs.Text = "Monto";
                        label28.Text = "Referencia";

                        Bs.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                        label28.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                        label41.Font = new Font("Century Gothic", 12, FontStyle.Bold);

                        //Reubicacion de los objetos 
                        btnCancelar2.Location = new Point(341, 138);
                        btnProcesar2.Location = new Point(461, 138);
                        label41.Location = new Point(33, 60);
                        CbxMetodosPago2.Location = new Point(33, 82);
                        Bs.Location = new Point(216, 60);
                        txtMonto2Bs.Location = new Point(216, 84);
                        label28.Location = new Point(400, 60);
                        txtTranferencia.Location = new Point(400, 83);


                        // Tamaño de los Objetos 
                        PnlSecundario.Size = new Size(602, 189);
                        label2.Size = new Size(601, 35);
                        txtMonto2Bs.Size = new Size(168, 25);
                        txtTranferencia.Size = new Size(168, 25);

                        lblMensajeCashea.Visible = false;
                        txtTranferencia.Visible = true;

                    }

                    else
                    {
                        if (_L_Facturacion.stringBuilder.ToString().Length > 2)
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje(_L_Facturacion.stringBuilder.ToString());
                            _FrmMensajes.ShowDialog();
                        }

                        VisualizarPanel("MostrarPanelPrincipal");
                        LimpiarTxbox();
                    }

                }

                if (CbxMetodosPago.Text == "Tarjeta de Credito")
                {
                    _L_Facturacion.LLenarComboboxBancos(CbxBanco, false, "TDC");
                    //CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    CbxMoneda.SelectedIndex = 2;
                    txtMonto2Bs.Enabled = true;
                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                    //-----------ConvertirBolivares---------------------------
                    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);
                    BolivaresConveridos(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")), txtMonto2Bs);
                    //txtMonto2Bs.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")));
                    txtRef.Visible = false;
                    txtRef.Enabled = false; ;
                    txtMontoBs.Enabled = false;
                    VisualizarPanel("MostrarPanelSecundario");
                    label28.Visible = true;
                    label22.Visible = false;
                    label4.Visible = false;
                    label27.Visible = true;
                    label26.Visible = true;
                    txtCVC.Enabled = true;
                    txtCVC.Visible = true;
                    CbxTarjeta.Visible = true;
                    CbxTarjeta.Enabled = true;
                    txtVence.Enabled = true;
                    txtVence.Visible = true;
                    label24.Visible = false;
                    txtCheque.Enabled = false;
                    txtCheque.Visible = false;
                    label15.Visible = true;
                    label5.Visible = false;
                    CbxMoneda.Enabled = false;
                    CbxMoneda.Visible = false;
                    label42.Visible = false;
                    txtIGTF.Visible = false;
                    label21.Visible = false;
                    DtpFecha.Visible = false;
                    label6.Visible = false;
                    TxtVuelto.Visible = false;
                    CbxMetodosPago2.Visible = true;
                    label41.Visible = true;
                    _L_Facturacion.LLenarComboboxTipoPunto(CbxPunto_Venta, "TC");
                    label49.Visible = true;
                    CbxPunto_Venta.Visible = true;
                    LblMontoBillete.Visible = false;
                    CbxBillete.Visible = false;
                    LblCodBillete.Visible = false;
                    TxtCodBillete.Visible = false;
                    DgvBilletes.Visible = false;
                    LblBancoRecep.Visible = false;
                    CbxBancoRecp.Visible = false;
                    LbePagoMovil.Visible = false;

                    label45.Text = "Banco";
                    label28.Text = "N° Tarjeta";
                    Bs.Text = "Monto";


                    // Tamaño de la fuente 
                    Bs.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label41.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label45.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label21.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label28.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label26.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label27.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label49.Font = new Font("Century Gothic", 12, FontStyle.Bold);

                    //Reubicacion de los objetos

                    //label41.Location = new System.Drawing.Point(33, 53);
                    //CbxMetodosPago2.Location = new System.Drawing.Point(33, 75);
                    //label45.Location = new System.Drawing.Point(33, 118);
                    //CbxBanco.Location = new System.Drawing.Point(33, 140);
                    //label28.Location = new System.Drawing.Point(33, 183);
                    //txtTranferencia.Location = new System.Drawing.Point(33, 205);
                    //label26.Location = new System.Drawing.Point(226, 53);
                    //txtCVC.Location = new System.Drawing.Point(226, 75);
                    //label27.Location = new System.Drawing.Point(225, 118);
                    //txtVence.Location = new System.Drawing.Point(225, 140);
                    //label49.Location = new System.Drawing.Point(225, 183);
                    //CbxPunto_Venta.Location = new System.Drawing.Point(225, 205);
                    //CbxTarjeta.Location = new System.Drawing.Point(417, 75);
                    //Bs.Location = new System.Drawing.Point(417, 118);
                    //txtMonto2Bs.Location = new System.Drawing.Point(417, 140);
                    //btnCancelar2.Location = new Point(370, 255);
                    //btnProcesar2.Location = new Point(491, 255);

                    label41.Location = new System.Drawing.Point(33, 53);
                    CbxMetodosPago2.Location = new System.Drawing.Point(33, 75);
                    
                    label45.Location = new System.Drawing.Point(33, 183 );
                    CbxBanco.Location = new System.Drawing.Point(33, 205);

                    label28.Location = new System.Drawing.Point(226, 53);
                    txtTranferencia.Location = new System.Drawing.Point(226, 75);

                    label26.Location = new System.Drawing.Point(225, 118);
                    txtCVC.Location = new System.Drawing.Point(225, 140);

                    label27.Location = new System.Drawing.Point(33, 118);
                    txtVence.Location = new System.Drawing.Point(33, 140);

                    label49.Location = new System.Drawing.Point(225, 183);
                    CbxPunto_Venta.Location = new System.Drawing.Point(225, 205);
                    CbxTarjeta.Location = new System.Drawing.Point(417, 75);
                    Bs.Location = new System.Drawing.Point(417, 118);
                    txtMonto2Bs.Location = new System.Drawing.Point(417, 140);
                    btnCancelar2.Location = new Point(370, 255);
                    btnProcesar2.Location = new Point(491, 255);

                    // Tamaño de los Objetos 
                    PnlSecundario.Size = new System.Drawing.Size(618, 300);
                    label2.Size = new System.Drawing.Size(617, 35);
                    label41.Size = new System.Drawing.Size(168, 21);
                    CbxMetodosPago2.Size = new System.Drawing.Size(168, 21);
                    label45.Size = new System.Drawing.Size(168, 21);
                    CbxBanco.Size = new System.Drawing.Size(168, 21);
                    label28.Size = new System.Drawing.Size(168, 21);
                    txtTranferencia.Size = new System.Drawing.Size(168, 21);
                    label26.Size = new System.Drawing.Size(168, 21);
                    txtCVC.Size = new System.Drawing.Size(168, 21);
                    label27.Size = new System.Drawing.Size(168, 21);
                    txtVence.Size = new System.Drawing.Size(168, 21);
                    label49.Size = new System.Drawing.Size(168, 21);
                    CbxPunto_Venta.Size = new System.Drawing.Size(168, 21);
                    CbxTarjeta.Size = new System.Drawing.Size(168, 21);
                    Bs.Size = new System.Drawing.Size(168, 21);
                    txtMonto2Bs.Size = new System.Drawing.Size(168, 21);

                }

                if (CbxMetodosPago.Text == "Nota Credito")
                {
                    label5.Visible = false;
                    if (txtCedula.Text.Length > 2)
                    {

                        DataTable dt = _D_DetalleOrden.ExistenNotas(txtCedula.Text.Substring(2, txtCedula.Text.Length - 2));

                        if (dt.Rows.Count > 0)
                        {

                            bool rep = _L_Facturacion.BuscarNotasGrid(DgvAbonos);
                            if (rep == true)
                            {
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(_L_Facturacion.stringBuilder.ToString());
                                _FrmMensajes.ShowDialog();
                                //CbxMetodosPago.SelectedIndex = 2;
                            }
                            else
                            {
                                _L_Facturacion.CargarGridNotasTotales(DgvNotas, dt);
                                CrearObjetosNotasCredito();
                                VisualizarPanel("MostrarNotasCredito");
                                txtNroNota.Enabled = true;
                                //txtNroNota.Visible = true;
                                btnProcesar3.Enabled = false;
                                //txtBsNotaCredito.Enabled = false;
                                txtBsNotaCredito.Visible = true;
                                //txtNroNotaDevolucion.Visible = true;
                                txtBsNotaCredito.Enabled = false;
                            }

                        }
                    }
                    label5.Visible = false;
                    CbxMoneda.Visible = false;

                    label42.Visible = false;
                    txtIGTF.Visible = false;

                    label4.Visible = false;
                    txtRef.Visible = false;

                    // agregadp para el billete de falbod  13/06/2023
                    LblMontoBillete.Visible = false;
                    CbxBillete.Visible = false;
                    LblCodBillete.Visible = false;
                    TxtCodBillete.Visible = false;
                    DgvBilletes.Visible = false;


                    // Agregadp para el banco receptor de transferencia 22/06/2023
                    LblBancoRecep.Visible = false;
                    CbxBancoRecp.Visible = false;
                    label45.Text = "Banco";

                }

                if (CbxMetodosPago.Text == "Efectivo")
                {
                    txtMontoBs.Enabled = true;
                    label5.Visible = false;
                    CbxMoneda.Visible = false;

                    label42.Visible = false;
                    txtIGTF.Visible = false;

                    label4.Visible = false;
                    txtRef.Visible = false;

                    // agregadp para el billete de falbod  13/06/2023
                    LblMontoBillete.Visible = false;
                    CbxBillete.Visible = false;
                    LblCodBillete.Visible = false;
                    TxtCodBillete.Visible = false;
                    DgvBilletes.Visible = false;


                    // Agregadp para el banco receptor de transferencia 22/06/2023
                    LblBancoRecep.Visible = false;
                    CbxBancoRecp.Visible = false;
                }

                if (CbxMetodosPago.Text == "Iva Retenido")
                {
                    txtMontoBs.Enabled = false;
                    label5.Visible = false;
                    CbxMoneda.Visible = false;
                    label42.Visible = false;
                    txtIGTF.Visible = false;

                    label4.Visible = false;
                    txtRef.Visible = false;

                    // agregadp para el billete de falbod  13/06/2023
                    LblMontoBillete.Visible = false;
                    CbxBillete.Visible = false;
                    LblCodBillete.Visible = false;
                    TxtCodBillete.Visible = false;
                    DgvBilletes.Visible = false;

                    // Agregadp para el banco receptor de transferencia 22/06/2023
                    LblBancoRecep.Visible = false;
                    CbxBancoRecp.Visible = false;
                    label45.Text = "Banco";
                    bool Retencion_Iva = _L_Facturacion.Verificar_AgenteRetencion(DgvAbonos, txtCedula.Text.Substring(0, (txtCedula.Text.Length)-(txtCedula.Text.Length - 1)), txtCedula.Text.Substring(2,  txtCedula.Text.Length - 2), true, false);
                    if (Retencion_Iva == true)
                    {
                        Double Bolivares = 0.00;
                        Double TotalAbono = 0.00;

                        double porcRetencion;
                        string nacio = txtCedula.Text.Substring(0, (txtCedula.Text.Length) - (txtCedula.Text.Length - 1));
                        string cedula = txtCedula.Text.Substring(2, txtCedula.Text.Length - 2);
                        DataTable dtClienteIva = _L_Cliente.ObtenerClientePorCedula(cedula, nacio);

                        if (dtClienteIva != null && dtClienteIva.Rows.Count > 0 && dtClienteIva.Rows[0]["CTE_PORCIVA"] != DBNull.Value)
                        {
                            porcRetencion = Convert.ToDouble(dtClienteIva.Rows[0]["CTE_PORCIVA"]) / 100.0;
                        }
                        else
                        {
                            porcRetencion = Convert.ToDouble(_D_DetalleOrden.TB_PARAMETRO("porcRetencion")) / 100.0;
                        }

                        Bolivares = Math.Round(TB_CAORDSER.VtaImpuesto * porcRetencion, 2);
                        TotalAbono = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));

                        if (Bolivares <= (Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))) - TotalAbono, 2)))
                        {
                            if (Bolivares > 0)
                            {
                                _L_Facturacion.GuardarAbonoGrid(2,Dt_Abonos, CbxMetodosPago.Text, "Bolivares", "", Convert.ToDouble(Bolivares).ToString("N2"), "", DtpFecha.Value.ToString(), CbxMetodosPago.SelectedValue.ToString(), "000");
                                BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                                //-----------ConvertirBolivares---------------------------
                                //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                                VisualizarPanel("MostrarPanelPrincipal");
                                LimpiarTxbox();
                            }
                            else
                            {
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje("Esta orden no posee IVA");
                                _FrmMensajes.ShowDialog();
                            }
                        }
                        else
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje("Este abono es mayor al saldo de la orden");
                            _FrmMensajes.ShowDialog();
                        }
                    }

                    else
                    {
                        if (_L_Facturacion.stringBuilder.ToString().Length > 2)
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje(_L_Facturacion.stringBuilder.ToString());
                            _FrmMensajes.ShowDialog();
                        }

                        VisualizarPanel("MostrarPanelPrincipal");
                        LimpiarTxbox();
                    }
                }

                if (CbxMetodosPago.Text == "ISLR Retenido")
                {
                    bool Retencion_ISLR = _L_Facturacion.Verificar_AgenteRetencion(DgvAbonos, txtCedula.Text.Substring(0, (txtCedula.Text.Length) - (txtCedula.Text.Length - 1)), txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), false, true);
                    if (Retencion_ISLR == true)
                    {
                        txtMontoBs.Enabled = true;
                        label5.Visible = false;
                        CbxMoneda.Visible = false;

                        label42.Visible = false;
                        txtIGTF.Visible = false;

                        label4.Visible = false;
                        txtRef.Visible = false;

                        // agregadp para el billete de falbod  13/06/2023
                        LblMontoBillete.Visible = false;
                        CbxBillete.Visible = false;
                        LblCodBillete.Visible = false;
                        TxtCodBillete.Visible = false;
                        DgvBilletes.Visible = false;

                        // Agregadp para el banco receptor de transferencia 22/06/2023
                        LblBancoRecep.Visible = false;
                        CbxBancoRecp.Visible = false;
                        label45.Text = "Banco";
                    }
                }

                if (CbxMetodosPago.SelectedValue.ToString() == "028")
                {
                    bool Retencion_ISLR = _L_Facturacion.Verificar_AgenteRetencion(DgvAbonos, txtCedula.Text.Substring(0, (txtCedula.Text.Length) - (txtCedula.Text.Length - 1)), txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), false, false, true);
                    if (Retencion_ISLR == true)
                    {
                        txtMontoBs.Enabled = true;
                        label5.Visible = false;
                        CbxMoneda.Visible = false;

                        label42.Visible = false;
                        txtIGTF.Visible = false;

                        label4.Visible = false;
                        txtRef.Visible = false;

                        // agregadp para el billete de falbod  13/06/2023
                        LblMontoBillete.Visible = false;
                        CbxBillete.Visible = false;
                        LblCodBillete.Visible = false;
                        TxtCodBillete.Visible = false;
                        DgvBilletes.Visible = false;

                        // Agregadp para el banco receptor de transferencia 22/06/2023
                        LblBancoRecep.Visible = false;
                        CbxBancoRecp.Visible = false;
                        label45.Text = "Banco";
                    }
                }

                //Comentar
                if (CbxMetodosPago.Text == "Nota Devolucion")
                {
                    label5.Visible = false;
                    DataTable dt = _D_DetalleOrden.ExistenNotasDevolucion(txtCedula.Text.Substring(2, txtCedula.Text.Length - 2));

                    if (dt.Rows.Count > 0)
                    {

                        bool rep = _L_Facturacion.BuscarNotasDevolucionGrid(DgvAbonos, TB_CAORDSER.Cod_Sucursal, txtNumeroOrden.Text, TB_CAORDSER.Revision);
                        if (rep == true)
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje(_L_Facturacion.stringBuilder.ToString());
                            _FrmMensajes.ShowDialog();
                            //CbxMetodosPago.SelectedIndex = 2;
                        }
                        else
                        {
                            _L_Facturacion.CargarGridNotasTotales(DgvNotasDevolicion, dt);
                            CrearObjetosNotasDevolucion();
                            VisualizarPanel("MostrarNotasDevolucion");
                            //txtNroNotaDevolucion.Enabled = true;
                            //txtNroNotaDevolucion.Visible = true;
                            btnProcesar4.Enabled = false;
                            txtBsNotaDevolucion.Enabled = false;
                        }

                    }
                    label5.Visible = false;
                    CbxMoneda.Visible = false;

                    label42.Visible = false;
                    txtIGTF.Visible = false;

                    label4.Visible = false;
                    txtRef.Visible = false;


                    // agregadp para el billete de falbod  13/06/2023
                    LblMontoBillete.Visible = false;
                    CbxBillete.Visible = false;
                    LblCodBillete.Visible = false;
                    TxtCodBillete.Visible = false;
                    DgvBilletes.Visible = false;

                    // Agregadp para el banco receptor de transferencia 22/06/2023
                    LblBancoRecep.Visible = false;
                    CbxBancoRecp.Visible = false;
                    label45.Text = "Banco";
                }
                //Cashea integración API
                if (CbxMetodosPago.SelectedValue.ToString() == "024")
                {
                    _procesandoPagoCashea = false;
                    if (TB_CAORDSER.Cod_DetVta == "10" && _D_DetalleOrden.TB_PARAMETRO("GiftCardCashea") == "0")
                    {
                        mostrarError("No puede usar este tipo de pago");
                        return;
                    }

                    if (TB_CAORDSER.Orser_Total_Mon < 25)
                    {
                        mostrarError("El monto mínimo para usar cashea es de 25$");
                        return;
                    }

                    int existenabonos = Dt_Abonos.Rows.Count;
                    if (existenabonos == 0)
                    {
                        bool Cashea = _L_Facturacion.Verificar_Pago_CACHEA(DgvAbonos,TB_CAORDSER.OrSer_Status);
                        if (Cashea == false)
                        {

                            VerificarConexionCashea();
                            _L_Facturacion.LLenarComboboxBancos2(CbxBanco, false);
                            //CbxMetodosPago2.SelectedIndex = 0;
                            //CbxMetodosPago2.Text = CbxMetodosPago.Text;
                            CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                            CbxMoneda.SelectedIndex = 2;
                            BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                            //-----------ConvertirBolivares---------------------------
                            //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);
                            BolivaresConveridos(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")), txtMonto2Bs);
                            //txtMonto2Bs.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".","")));

                            txtRef.Enabled = false;
                            txtRef.Visible = false;
                            txtMontoBs.Enabled = false;
                            VisualizarPanel("MostrarPanelSecundario");
                            //label28.Visible = true;
                            label22.Visible = false;
                            label4.Visible = false;
                            label27.Visible = false;
                            label26.Visible = false;
                            txtCVC.Enabled = false;
                            txtCVC.Visible = false;
                            CbxTarjeta.Visible = false;
                            CbxTarjeta.Enabled = false;
                            txtVence.Enabled = false;
                            txtVence.Visible = false;
                            label24.Visible = false;
                            txtCheque.Enabled = false;
                            txtCheque.Visible = false;
                            label15.Visible = true;
                            CbxMoneda.Enabled = false;
                            label5.Visible = false;
                            CbxMoneda.Visible = false;
                            label42.Visible = false;
                            txtIGTF.Visible = false;
                            label21.Visible = false;
                            DtpFecha.Visible = false;
                            DtpFecha.Text = DateTime.Now.ToShortDateString();
                            label6.Visible = false;
                            TxtVuelto.Visible = false;
                            CbxMetodosPago2.Visible = true;
                            label41.Visible = true;
                            _L_Facturacion.LLenarComboboxTipoPunto(CbxPunto_Venta, "TD");
                            label49.Visible = false;
                            CbxPunto_Venta.Visible = false;
                            LblMontoBillete.Visible = false;
                            CbxBillete.Visible = false;
                            LblCodBillete.Visible = false;
                            TxtCodBillete.Visible = false;
                            DgvBilletes.Visible = false;
                            LblBancoRecep.Visible = false;
                            CbxBancoRecp.Visible = false;
                            CbxBanco.Visible = false;
                            txtMonto2Bs.Enabled = false;
                            label45.Visible = false;
                            CbxBanco.Enabled = false;
                            LbePagoMovil.Visible = false;
                            Bs.Visible = true;

                            label28.Text = "N° Tarjeta";
                            //CbxBanco.SelectedIndex = 30;
                            Bs.Text = "Monto";
                            label28.Text = "Referencia";

                            Bs.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                            label28.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                            label41.Font = new Font("Century Gothic", 12, FontStyle.Bold);

                            //Reubicacion de los objetos 
                            btnCancelar2.Location = new Point(241, 138);
                            btnProcesar2.Location = new Point(361, 138);
                            label41.Location = new Point(33, 60);
                            CbxMetodosPago2.Location = new Point(33, 82);
                            Bs.Location = new Point(216, 60);
                            txtMonto2Bs.Location = new Point(216, 84);
                            label28.Location = new Point(400, 60);
                            txtTranferencia.Location = new Point(400, 83);


                            // Tamaño de los Objetos 
                            PnlSecundario.Size = new Size(502, 189);
                            PnlSecundario.Location = new Point(300, 150);
                            label2.Size = new Size(501, 35);
                            txtMonto2Bs.Size = new Size(168, 25);
                            txtTranferencia.Size = new Size(168, 25);

                            lblMensajeCashea.Location = new Point(33, 150);

                            txtTranferencia.Visible = false;
                            label28.Visible = false;


                        }

                        else
                        {
                            if (_L_Facturacion.stringBuilder.ToString().Length > 2)
                            {
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(_L_Facturacion.stringBuilder.ToString());
                                _FrmMensajes.ShowDialog();
                            }

                            VisualizarPanel("MostrarPanelPrincipal");
                            LimpiarTxbox();
                        }
                    }
                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("No puede seleccionar cashea si ya tiene pagos previos");
                        _FrmMensajes.ShowDialog();
                    }


                }
                //GiftCard
                if (CbxMetodosPago.SelectedValue.ToString() == "027")
                {

                    if (TB_CAORDSER.Cod_DetVta  == "10")
                    {
                        mostrarError("No puede usar este tipo de pago");
                        return;
                    }

                    _saldoGiftCardActual = null;
                    _codigoGiftCardValidado = string.Empty;
                    _idgiftCardWebValidado = 0;
                    _montoAplicadoGiftCardValidado = 0;

                    _L_Facturacion.LLenarComboboxBancos2(CbxBanco, false);
                    //CbxMetodosPago2.SelectedIndex = 0;
                    CbxMetodosPago2.SelectedIndex = CbxMetodosPago.SelectedIndex;
                    CbxMoneda.SelectedIndex = 2;
                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                    //-----------ConvertirBolivares---------------------------
                    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);
                    BolivaresConveridos(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")), txtMonto2Bs);
                    //txtMonto2Bs.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".","")));

                    txtRef.Enabled = false;
                    txtRef.Visible = false;
                    txtMontoBs.Enabled = false;
                    VisualizarPanel("MostrarPanelSecundario");
                    label28.Visible = true;
                    label22.Visible = false;
                    label4.Visible = false;
                    label27.Visible = false;
                    label26.Visible = false;
                    txtCVC.Enabled = false;
                    txtCVC.Visible = false;
                    CbxTarjeta.Visible = false;
                    CbxTarjeta.Enabled = false;
                    txtVence.Enabled = false;
                    txtVence.Visible = false;
                    label24.Visible = false;
                    txtCheque.Enabled = false;
                    txtCheque.Visible = false;
                    label15.Visible = true;
                    CbxMoneda.Enabled = false;
                    label5.Visible = false;
                    CbxMoneda.Visible = false;
                    label42.Visible = false;
                    txtIGTF.Visible = false;
                    label21.Visible = false;
                    DtpFecha.Visible = false;
                    DtpFecha.Text = DateTime.Now.ToShortDateString();
                    label6.Visible = false;
                    TxtVuelto.Visible = false;
                    CbxMetodosPago2.Visible = true;
                    label41.Visible = true;
                    _L_Facturacion.LLenarComboboxTipoPunto(CbxPunto_Venta, "TD");
                    label49.Visible = false;
                    CbxPunto_Venta.Visible = false;
                    LblMontoBillete.Visible = false;
                    CbxBillete.Visible = false;
                    LblCodBillete.Visible = false;
                    TxtCodBillete.Visible = false;
                    DgvBilletes.Visible = false;
                    LblBancoRecep.Visible = false;
                    CbxBancoRecp.Visible = false;
                    CbxBanco.Visible = false;
                    txtMonto2Bs.Enabled = true;
                    label45.Visible = false;
                    CbxBanco.Enabled = false;
                    LbePagoMovil.Visible = false;
                    Bs.Visible = true;

                    label28.Text = "N° Tarjeta";
                    CbxBanco.SelectedIndex = 30;
                    Bs.Text = "Monto a aplicar";
                    label28.Text = "Código Gift Card";

                    Bs.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label28.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                    label41.Font = new Font("Century Gothic", 12, FontStyle.Bold);

                    //Reubicacion de los objetos 
                    btnCancelar2.Location = new Point(341, 138);
                    btnProcesar2.Location = new Point(461, 138);
                    label41.Location = new Point(33, 60);
                    CbxMetodosPago2.Location = new Point(33, 82);
                    Bs.Location = new Point(216, 60);
                    txtMonto2Bs.Location = new Point(216, 82);
                    label28.Location = new Point(365, 60);
                    txtTranferencia.Location = new Point(365, 82);

                    BtnConsultarGiftCard.Visible = true;
                    BtnConsultarGiftCard.Location = new Point(515, 80);
                    //btncon

                    // Tamaño de los Objetos 
                    PnlSecundario.Size = new Size(602, 189);
                    label2.Size = new Size(601, 35);
                    txtMonto2Bs.Size = new Size(135, 25);
                    txtTranferencia.Size = new Size(150, 25);

                    lblMensajeCashea.Visible = false;
                    txtTranferencia.Visible = true;
                    txtMonto2Bs.Text = "0,00";
                    btnProcesar2.Enabled = false;
                    txtMonto2Bs.Enabled = false;
                    txtTranferencia.Text = "XXXX-XXXX-XXXX-XXXX";
                    txtTranferencia.ForeColor = System.Drawing.Color.Gray;
                }
            }

            // Al final de todos los casos: si el metodo de pago dejo oculto el combo de
            // banco, se le borra la seleccion. Varias ramas asignan
            // "CbxBanco.SelectedIndex = 30" sobre un combo que ya estaba en Visible = false
            // (L4018 y L4689), y ese valor sobrevive al cambio de metodo de pago. Con el
            // valor pegado, metodos que no usan banco (Cashea / mas cuotas) se veian como si
            // se estuviera pagando con Seguros Mercantil. Para esos metodos el valor nunca
            // llega a la BD: la rama de Cashea guarda "110" fijo.
            //LimpiarBancosNoVisibles();
        }

        /// <summary>
        /// Borra la seleccion de los combos de banco que el metodo de pago actual dejo
        /// ocultos, para que ningun valor antiguo quede dando vueltas. Se invoca al final de
        /// CbxMetodosPago_SelectedIndexChanged, que es donde se decide la visibilidad.
        /// Poner SelectedIndex = -1 dispara CbxBanco_SelectedIndexChanged, pero ese handler
        /// sale de inmediato cuando el indice es -1, asi que no tiene efecto colateral.
        /// </summary>
        private void LimpiarBancosNoVisibles()
        {
            if (!CbxBanco.Visible)
            {
                CbxBanco.SelectedIndex = -1;
                CbxBanco.Text = "";
            }

            if (!CbxBancoRecp.Visible)
            {
                CbxBancoRecp.SelectedIndex = -1;
                CbxBancoRecp.Text = "";
            }
        }

        private void FormatoDataGrid()
        {

            try
            {

                //Centrar todas las colucnas 
                DgvAbonos.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                //asignar Nombres a cada colucna 
                DgvAbonos.Columns["TipoPago"].HeaderText = "Tipo pago";
                DgvAbonos.Columns["Moneda"].HeaderText = "Moneda";
                DgvAbonos.Columns["Ref"].HeaderText = "Ref";
                DgvAbonos.Columns["Banco"].HeaderText = "Banco";
                DgvAbonos.Columns["Igtf"].HeaderText = "Igtf";
                DgvAbonos.Columns["Bs"].HeaderText = "Bolivares";
                DgvAbonos.Columns["N°Tranferencia"].HeaderText = "N°Tranferencia";
                DgvAbonos.Columns["Fecha"].HeaderText = "Fecha";
                DgvAbonos.Columns["CodPago"].HeaderText = "CPAGO";
                DgvAbonos.Columns["CodBanco"].HeaderText = "CBANCO";
                DgvAbonos.Columns["Vuelto"].HeaderText = "Vuelto";

                DgvAbonos.Columns["CVC"].HeaderText = "CVC";
                DgvAbonos.Columns["Vence"].HeaderText = "Vence";
                DgvAbonos.Columns["TipoTrajeta"].HeaderText = "TipoTrajeta";
                DgvAbonos.Columns["Abo_CVCNROCHEQUE"].HeaderText = "N° nota";
                DgvAbonos.Columns["Tipo_Punto"].HeaderText = "Tipo_Punto";

                //Ancho de columna
                DgvAbonos.Columns["TipoPago"].Width = 145;
                DgvAbonos.Columns["Moneda"].Width = 85;
                DgvAbonos.Columns["Ref"].Width = 50;
                DgvAbonos.Columns["Banco"].Width = 50;
                DgvAbonos.Columns["Igtf"].Width = 50;
                DgvAbonos.Columns["Bs"].Width = 125;
                DgvAbonos.Columns["N°Tranferencia"].Width = 50;
                DgvAbonos.Columns["Fecha"].Width = 50;
                DgvAbonos.Columns["Vuelto"].Width = 50;
                DgvAbonos.Columns["Tipo_Punto"].Width = 50;
                //Bloquear Columna 

                
                DgvAbonos.Columns["TipoPago"].ReadOnly = true;
                DgvAbonos.Columns["Moneda"].ReadOnly = true;
                DgvAbonos.Columns["Ref"].ReadOnly = true;
                DgvAbonos.Columns["Banco"].ReadOnly = true;
                DgvAbonos.Columns["Igtf"].ReadOnly = true;
                DgvAbonos.Columns["Bs"].ReadOnly = true;
                DgvAbonos.Columns["N°Tranferencia"].ReadOnly = true;
                DgvAbonos.Columns["Fecha"].ReadOnly = true;
                DgvAbonos.Columns["CodPago"].ReadOnly = true;
                DgvAbonos.Columns["CodBanco"].ReadOnly = true;
                DgvAbonos.Columns["Vuelto"].ReadOnly = true;
                DgvAbonos.Columns["CVC"].ReadOnly = true;
                DgvAbonos.Columns["Vence"].ReadOnly = true;
                DgvAbonos.Columns["TipoTrajeta"].ReadOnly = true;
                DgvAbonos.Columns["Abo_CVCNROCHEQUE"].ReadOnly = true;
                DgvAbonos.Columns["Tipo_Punto"].ReadOnly = true;

                DgvAbonos.Columns["IdAbono"].Visible = false;
                DgvAbonos.Columns["TipoPago"].Visible = true;
                DgvAbonos.Columns["Moneda"].Visible = true;
                DgvAbonos.Columns["Ref"].Visible = false;
                DgvAbonos.Columns["Banco"].Visible = false;
                DgvAbonos.Columns["Igtf"].Visible = false;
                DgvAbonos.Columns["Bs"].Visible = true;
                DgvAbonos.Columns["N°Tranferencia"].Visible = false;
                DgvAbonos.Columns["Fecha"].Visible = false;
                DgvAbonos.Columns["CodPago"].Visible = false;
                DgvAbonos.Columns["CodBanco"].Visible = false;
                DgvAbonos.Columns["Vuelto"].Visible = false;
                DgvAbonos.Columns["CVC"].Visible = false;
                DgvAbonos.Columns["Vence"].Visible = false;
                DgvAbonos.Columns["TipoTrajeta"].Visible = false;
                DgvAbonos.Columns["Abo_CVCNROCHEQUE"].Visible = false;
                DgvAbonos.Columns["Tipo_Punto"].Visible = false;

            }


            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }
        }



        private void FormatoDataGridPagosRealizados()
        {

            try
            {

                //Centrar todas las colucnas 
                //DgvListadoOrdenes.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                //asignar Nombres a cada colucna 
                DgvListadoOrdenes.Columns["Fecha"].HeaderText = "   Fecha";
                DgvListadoOrdenes.Columns["Abo_Tipo"].HeaderText = "      Método de pago";
                DgvListadoOrdenes.Columns["Abo_Monto"].HeaderText = "     Monto";
                DgvListadoOrdenes.Columns["Tipo_Pago"].HeaderText = "Tipo_Pago";
                DgvListadoOrdenes.Columns["Fec_Crea"].HeaderText = "Fec_Crea";
                DgvListadoOrdenes.Columns["ID_Abono"].HeaderText = "ID_Abono";

                //Ancho de columna
                DgvListadoOrdenes.Columns["Fecha"].Width = 315;
                DgvListadoOrdenes.Columns["Abo_Tipo"].Width = 350;
                DgvListadoOrdenes.Columns["Abo_Monto"].Width = 315;
                DgvListadoOrdenes.Columns["Eliminar"].Width = 125;


                //Bloquear Columna 
                DgvListadoOrdenes.Columns["Fecha"].ReadOnly = true;
                DgvListadoOrdenes.Columns["Abo_Tipo"].ReadOnly = true;
                DgvListadoOrdenes.Columns["Abo_Monto"].ReadOnly = true;

                //Posicion  
                DgvListadoOrdenes.Columns["Fecha"].DisplayIndex = 0;
                DgvListadoOrdenes.Columns["Abo_Tipo"].DisplayIndex = 1;
                DgvListadoOrdenes.Columns["Abo_Monto"].DisplayIndex = 2;
                DgvListadoOrdenes.Columns["Eliminar"].DisplayIndex = 3;
                DgvListadoOrdenes.Columns["Tipo_Pago"].DisplayIndex = 4;
                DgvListadoOrdenes.Columns["Fec_Crea"].DisplayIndex = 5;
                DgvListadoOrdenes.Columns["ID_Abono"].DisplayIndex = 6;

                //Alineación

                DgvListadoOrdenes.Columns["Fecha"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                DgvListadoOrdenes.Columns["Abo_Tipo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                DgvListadoOrdenes.Columns["Abo_Monto"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                DgvListadoOrdenes.Columns["Tipo_Pago"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                DgvListadoOrdenes.Columns["Fec_Crea"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


                DgvListadoOrdenes.Columns["Tipo_Pago"].Visible = false;
                DgvListadoOrdenes.Columns["Fec_Crea"].Visible = false;
                DgvListadoOrdenes.Columns["ID_Abono"].Visible = false;
                DgvListadoOrdenes.Columns["Cod_Banco"].Visible = false;
                DgvListadoOrdenes.Columns["Abo_CVCNROCHEQUE"].Visible = false;
                DgvListadoOrdenes.Columns["Eliminar"].Visible = true;

                if (TB_CAORDSER.OrSer_Status != "005")
                {
                    DgvListadoOrdenes.Columns["Eliminar"].Visible = false;
                    DgvListadoOrdenes.Columns["Fecha"].Width = 360;
                    DgvListadoOrdenes.Columns["Abo_Tipo"].Width = 350;
                    DgvListadoOrdenes.Columns["Abo_Monto"].Width = 360;
                }


                // nuevo 21-08-2023 
                DgvListadoOrdenes.Columns["Abo_Monto"].DefaultCellStyle.Format = "##,##0.00";

            }


            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }
        }

        public void LimpiarGrid()
        {
            try
            {
                //limpiar el grid 

                DgvListadoOrdenes.DataSource = "";
                DgvListadoOrdenes.DataMember = "";

                var dataGridViewColumn2 = DgvListadoOrdenes.Columns["Eliminar"];

                if (dataGridViewColumn2 != null)

                {

                    DgvListadoOrdenes.Columns.RemoveAt(DgvListadoOrdenes.Columns.Count - 1);
                }

            }

            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }

        }

        public void CrearObjetos()
        {
            try
            {

                DataGridViewButtonColumn BtnEliminar = new DataGridViewButtonColumn();
                BtnEliminar.Name = "Eliminar";
                BtnEliminar.Width = 120;
                BtnEliminar.HeaderText = "Eliminar";
                DgvListadoOrdenes.Columns.Add(BtnEliminar);


                FormatoDataGridPagosRealizados();
            }

            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }
        }


        private void FormatoDataGridNotasCredito()
        {

            try
            {

                //Centrar todas las colucnas 
                DgvNotas.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                //asignar Nombres a cada colucna 
                DgvNotas.Columns["NRONOTA"].HeaderText = "Número Nota";
                DgvNotas.Columns["Fact_Num"].HeaderText = "Número Factura ";
                DgvNotas.Columns["Motivo"].HeaderText = "Motivo";
                DgvNotas.Columns["SaldoNota"].HeaderText = "Saldo";

                //Ancho de columna

                DgvNotas.Columns["NRONOTA"].Width = 125;
                DgvNotas.Columns["Fact_Num"].Width = 150;
                DgvNotas.Columns["Motivo"].Width = 120;
                DgvNotas.Columns["SaldoNota"].Width = 90;
                DgvNotas.Columns["RdButom"].Width = 55;
                

                //Bloquear Columna 
                DgvNotas.Columns["NRONOTA"].ReadOnly = true;
                DgvNotas.Columns["Fact_Num"].ReadOnly = true;
                DgvNotas.Columns["Motivo"].ReadOnly = true;
                DgvNotas.Columns["SaldoNota"].ReadOnly = true;

                //Posicion  
                DgvNotas.Columns["NRONOTA"].DisplayIndex = 0;
                DgvNotas.Columns["Fact_Num"].DisplayIndex = 1;
                DgvNotas.Columns["Motivo"].DisplayIndex = 2;
                DgvNotas.Columns["RdButom"].DisplayIndex = 4;
                DgvNotas.Columns["SaldoNota"].DisplayIndex = 3;

                DgvNotas.Columns["NRONOTA"].Visible = true;
                DgvNotas.Columns["Fact_Num"].Visible = true;
                DgvNotas.Columns["Motivo"].Visible = false;
                DgvNotas.Columns["SaldoNota"].Visible = true;

                // 
                DgvNotas.Columns["SaldoNota"].DefaultCellStyle.Format = "##,##0.00";

            }


            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }
        }

        public void CrearObjetosNotasCredito()
        {
            try
            {

                DataGridViewCheckBoxColumn RdButom = new DataGridViewCheckBoxColumn();
                RdButom.Name = "RdButom";
                RdButom.Width = 50;
                RdButom.HeaderText = "";
                DgvNotas.Columns.Add(RdButom);

                FormatoDataGridNotasCredito();


            }

            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }
        }

        private void btnProcesar1_Validating(object sender, CancelEventArgs e)
        {
            //if (Convert.ToDouble(_L_Facturacion.) >= )
            //{

            //}
        }

        public void LimpiarNotasCredito()
        {

            DgvNotas.DataSource = "";
            DgvNotas.DataMember = "";

            var dataGridViewColumn = DgvNotas.Columns["RdButom"];

            if (dataGridViewColumn != null && dataGridViewColumn.Visible)

            {

                DgvNotas.Columns.RemoveAt(DgvNotas.Columns.Count - 1);
            }

            txtNroNota.Text = "";
            PosicionInical = "";
            txtNroNota.Enabled = true;
            rd_Nota.Enabled = true;
            rd_Nota.Checked = false;
            rd_Fact.Enabled = true;
            rd_Fact.Checked = false;
            txtBsNotaCredito.Enabled = false;
            btnProcesar3.Enabled = false;

        }


        private void btnCancelar3_Click(object sender, EventArgs e)
        {
            LimpiaVariablesIdAbonoPagoMovil();
            LimpiarNotasCredito();
            VisualizarPanel("MostrarPanelPrincipal");
            LimpiarTxbox();

        }

        private void txtNroNota_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (rd_Nota.Checked || rd_Fact.Checked)
                {
                    if (txtNroNota.Text != "")
                    {
                        _L_Facturacion.BuscarNotas(txtNroNota.Text, rd_Nota.Checked, txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), DgvNotas);
                        mensaje = _L_Facturacion.stringBuilder.ToString();
                        if (DgvNotas.Rows.Count > 0)
                        {
                            CrearObjetosNotasCredito();

                        }

                        else
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje(mensaje);
                            _FrmMensajes.ShowDialog();
                        }

                    }

                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe ingresar un numero de 7 digitos");
                        _FrmMensajes.ShowDialog();
                    }
                }

                //else
                //{
                //    _FrmMensajes.co = 2;
                //    _FrmMensajes.avisomensaje("Selecione el tipo de documento");
                //    _FrmMensajes.ShowDialog();
                //}
            }
        }

        private void txtNroNota_KeyPress(object sender, KeyPressEventArgs e)
        {
            //para que solo acepte numeros
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            if (e.KeyChar == ',' && (sender as TextBox).Text.IndexOf(',') > -1)
            {
                e.Handled = true;
            }
        }

        private void ProcesarAccionesPendientes()
        {
            if (Impresora_Fiscal.TieneAccionesPendientes())
            {
                var acciones = Impresora_Fiscal.ObtenerAccionesPendientes();

                foreach (var accion in acciones)
                {
                    _D_Anulacion.CaragarAuditor(
                        _D_Inicio.Sucursal(),
                        accion.Key,  // Código
                        TB_USUARIO.COD_EMPLEADO,
                        $"Proceso de Facturacion, OS: {txtNumeroOrden.Text}, Error: {accion.Value}"
                    );
                }

                Impresora_Fiscal.LimpiarAccionesPendientes();
            }
        }


        public string ImprimirFacturaFiscal(string NumeroOrden, string CedulaCliente, string NacionalidadRif, bool ReversoTransaccion, SqlCommand command)
        {
            // ⭐⭐ LIMPIAR AL INICIO - CRÍTICO ⭐⭐
            Impresora_Fiscal.LimpiarAccionesPendientes();

            // Bandera por si el SP rechaza la factura por orden ya facturada.
            _facturaDuplicadaAbortada = false;

            string SerialImpresora = "";
            try
            {

                DataSet DtIGTF;
                NumeroComprobanteFiscal = "";
                DataSet dsArti = _D_DetalleOrden.DETALLEFACTURAFISCAL(txtNumeroOrden.Text, command);
                DataTable dt = dsArti.Tables[0];
                int totaldetalle = dsArti.Tables[0].Rows.Count;
                double TotalItems = 0;
                bool DctoFactura = false;
                string TipoTasaIVA = "1";
                string DctoExento = "";
                string DctoGravable = "";
                string FechaImpresora = "";
                string Transaccion = "";
                Double Fact_MontoExento = 0;
                Double Fact_MontoGravable = 0;
                Double iGTF = 0.00;
                double MontoDonacion = 0;

                uint resp = 0;

                foreach (DataRow drItem in dt.Rows)
                {
                    if (Convert.ToInt16(drItem["OrdServ_PorcImp"]) > 0)
                    {
                        if (Convert.ToString(drItem["OrdServ_PorcImp"]) == "PorcIvaTipoA")
                        {
                            //IVA "A";
                            TipoTasaIVA = "3";
                            break;
                        }
                        else if (Convert.ToString(drItem["OrdServ_PorcImp"]) == "PorcIvaTipoR")
                        {
                            //IVA "R";
                            TipoTasaIVA = "2";
                            break;
                        }
                        else
                        {
                            //IVA  "G";
                            TipoTasaIVA = "1";
                            break;
                        }
                    }
                    else
                        //IVA  "G";
                        TipoTasaIVA = "1";
                }

                // ----CONSULTO PAGOS EN DIVISA
                DtIGTF = _D_DetalleOrden.PagosConIGTF(TB_CAORDSER.Cod_Sucursal, txtNumeroOrden.Text, TB_CAORDSER.Revision, command);

                //Numero de transferencia Seguros Mercantil (promo 259 + Transferencia)
                string nroTransferenciaSeguros = _D_DetalleOrden.ObtenerNroTransferenciaSeguros(
                    TB_CAORDSER.Cod_Sucursal, txtNumeroOrden.Text, TB_CAORDSER.Revision, command);

                string Fecha2 = DateTime.Today.ToString("yyyyMMdd");

                // Se valida si es factura manual 

                if (_L_Facturacion.ValidaFactManual(command) == false)
                {
                    FacturaManual = false;
                    ImprimirFacturaFiscall = true;


                    if(1==2)
                    {
                        mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                        ImprimirFacturaFiscall = false;
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje(mensaje);
                        _FrmMensajes.ShowDialog();
                        btnCancelar1.PerformClick();
                        _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "No hay conexión con la impresora fiscal");
                        return "Error";
                    }

                    else
                    {

                        objVmax.AbrirPuerto(Convert.ToString(glbPuertoCOM));
                        resp = objVmax.ObtenerReporteInformativo();
                        //objVmax.AbrirDNF();
                        SerialImpresora = objVmax.RetornoMI.sSerial;
                        FechaImpresora = objVmax.RetornoMI.sFecha;
                        bool respuesta = false;
                        // ''''' ********* DATOS DEL CLIENTE ************
                        //resp = objVmax.AbrirCF(txtNombreCliente.Text, (txtCedula.Text.Replace("-","")) , "1", "294", "12345", "", "", 40);
                        resp = objVmax.AbrirCF(txtNombreCliente.Text, txtCedula.Text, "1", "294", "12345", "", "", 40);

                        do
                        {
                            if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar()) break;
                            ImprimirFacturaFiscall = false;
                            mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(mensaje);
                                _FrmMensajes.ShowDialog();
                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, mensaje);
                        } while (true);

                        objVmax.ObtenerContadores();
                        UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');
                        NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString().PadLeft(7, '0');

                        if (UltimoNumeroFacturaCancelado2 == NumeroComprobanteFiscal)
                        {
                            return "Error";
                        }

                        /// **********'IMPRIMO LOS ITEMS *********************

                        string desart;
                        

                        foreach (DataRow drItem in dt.Rows)
                        {
                            if (drItem["CodArticulo"].ToString().StartsWith("H"))
                            {
                                MontoDonacion = Convert.ToDouble(drItem["Ordserv_Bruto"]) - 0.01;
                            }
                            // EL DESCUENTO DE LOS ARTICULOS SE ENVIARA AL FINAL, ANTES DE CERRAR EL CF

                            if (Convert.ToInt64(drItem["Ordserv_Dto"]) > 0)
                            {
                                DctoFactura = true;
                            }

                            desart = drItem["CodArticulo"] + " " + drItem["DESART"];

                            ////Valido que el texto no sea mayor a 40 caracteres para que no salga duplicado el articulo en la factura 25-05-2023
                            //desart = Validar_Cadena(desart);

                            if (Convert.ToString(drItem["ART_EXENTO"]) == "1")
                            {
                                TipoTasaIVA = "0";
                                Fact_MontoExento = Fact_MontoExento + (Convert.ToDouble(drItem["Ordserv_Bruto"]) - (Convert.ToDouble(drItem["Ordserv_Dto"]) / 100));

                            }
                            else
                            {
                                TipoTasaIVA = "1";
                                Fact_MontoGravable = Fact_MontoGravable + (Convert.ToDouble(drItem["Ordserv_Bruto"]) - (Convert.ToDouble(drItem["Ordserv_Dto"]) / 100));
                            }


                            resp = objVmax.Item(desart, Convert.ToString(Convert.ToDouble(drItem["Ordserv_Cant"]) * 1000), drItem["OrdServ_Precio"].ToString(), TipoTasaIVA, "1", 40);
                            
                            do
                            {
                                if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar()) break;
                                ImprimirFacturaFiscall = false;
                                mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(mensaje);
                                _FrmMensajes.ShowDialog();
                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "No hay conexión con la impresora fiscal");
                            } while (true);

                            objVmax.ObtenerContadores();
                            UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');
                            NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString().PadLeft(7, '0');

                            if (UltimoNumeroFacturaCancelado2 == NumeroComprobanteFiscal)
                            {
                                return "Error";
                            }

                            TotalItems = TotalItems + ((Convert.ToDouble(drItem["OrdServ_Precio"]) * Convert.ToInt32(drItem["Ordserv_Cant"]))) + Convert.ToDouble(drItem["OrdServ_Impuesto"]);
                            
                        }


                        Double totalpagos = 0;
                        bool sumo01 = false;


                        // ************SUB TOTAL DEL CF ********************
                        // Si la impresora devuelve true imprimo  subtotal
                        //if (resp == 16 || resp == 0)
                        //{

                            // OBTENGO LA SUMATORIA DE LOS ABONOS PARA SABER SI COINCIDEN CON EL TOTAL DE LOS ARTICULOS  PARA CANCELAR EL CF ANTES DE ENVIAR EL SUBTOTAL. 
                            DataTable dtPago = _D_DetalleOrden.TEMP_ABONO(TB_CAORDSER.Cod_Sucursal, txtNumeroOrden.Text, TB_CAORDSER.Revision, command);

                            foreach (DataRow drPago in dtPago.Rows)
                            {
                                totalpagos = totalpagos + (Convert.ToDouble(drPago["Abo_Monto"].ToString().Replace(",", "")));
                            }

                            // ----CONSULTO PAGOS EN DIVISA
                            foreach (DataRow drIgtf in DtIGTF.Tables[0].Rows)
                            {
                                //if (DtIGTF.Tables[0].Rows[0]["Abo_Monto"].ToString() != "0" & Convert.ToBoolean(DtIGTF.Tables[0].Rows[0]["ActivaIGTF"]) == true)
                                if (DtIGTF.Tables[0].Rows[0]["Abo_Monto"].ToString() != "0")

                                {
                                    TotalItems = TotalItems + Convert.ToDouble(drIgtf["Abo_IGTF"]);
                                }

                            }

                            // ----CONSULTO LOS DESCUENTOS DE LA FACTURA 

                            DataSet dsDcto = _D_DetalleOrden.DESCUENTOSFACTURAFISCAL(txtNumeroOrden.Text, command);
                            DataTable dtcto = dsDcto.Tables[0];
                            Double DescuentoExento = Math.Round(Convert.ToDouble(dtcto.Rows[0]["DescuentoExento"].ToString()), 2);
                            Double DescuentoGravable = Math.Round(Convert.ToDouble(dtcto.Rows[0]["DescuentoGravable"].ToString()), 2);
                            Double DescuentoGravableA = Math.Round(Convert.ToDouble(dtcto.Rows[0]["DescuentoGravableA"].ToString()), 2);
                            Double DescuentoGravableR = Math.Round(Convert.ToDouble(dtcto.Rows[0]["DescuentoGravableR"].ToString()), 2);

                            if (totalpagos != (TotalItems - DescuentoExento - DescuentoGravable - DescuentoGravableA - DescuentoGravableR))
                            {
                            if (_D_DetalleOrden.TB_PARAMETRO("ValidaDifMontos") == "1")
                            {
                                if (((TotalItems - DescuentoExento - DescuentoGravable - DescuentoGravableA - DescuentoGravableR) - totalpagos == 001 |
                                   totalpagos - (TotalItems - DescuentoExento - DescuentoGravable - DescuentoGravableA - DescuentoGravableR) == 001) |
                                   ((TotalItems - DescuentoExento - DescuentoGravable - DescuentoGravableA - DescuentoGravableR) - totalpagos == 002 |
                                   totalpagos - (TotalItems - DescuentoExento - DescuentoGravable - DescuentoGravableA - DescuentoGravableR) == 002) |
                                   ((TotalItems - DescuentoExento - DescuentoGravable - DescuentoGravableA - DescuentoGravableR) - totalpagos == 003 |
                                   totalpagos - (TotalItems - DescuentoExento - DescuentoGravable - DescuentoGravableA - DescuentoGravableR) == 003) |
                                   ((TotalItems - DescuentoExento - DescuentoGravable - DescuentoGravableA - DescuentoGravableR) - totalpagos == 004 |
                                   totalpagos - (TotalItems - DescuentoExento - DescuentoGravable - DescuentoGravableA - DescuentoGravableR) == 004) |
                                   ((TotalItems - DescuentoExento - DescuentoGravable - DescuentoGravableA - DescuentoGravableR) - totalpagos == 005 |
                                   totalpagos - (TotalItems - DescuentoExento - DescuentoGravable - DescuentoGravableA - DescuentoGravableR) == 005))

                                {
                                    sumo01 = true;
                                }

                                else

                                {

                                    if (TB_CAORDSER.Cod_Sucursal == "251" && _D_DetalleOrden.TB_PARAMETRO("ValidaDifMontos") == "0")
                                    {
                                        sumo01 = true;
                                    }
                                    else
                                    {
                                        // SI NO COINCIDEN, ANULO EL TICKET
                                        objVmax.Cancelar();
                                        objVmax.Cerrar();
                                        objVmax.CerrarPuerto();

                                        objVmax.AbrirPuerto(glbPuertoCOM.ToString());
                                        objVmax.ObtenerContadores();
                                        objVmax.CerrarPuerto();
                                        UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');

                                        ImprimirFacturaFiscall = false;
                                        respuesta = false;
                                        Impresora_Fiscal.AgregarAccionPendiente("099");
                                        return "Error";

                                    }

                            }
                            }
                            else
                            {
                                sumo01 = true;
                            }
                        }

                            else
                            {

                                // ****ENVIO LOS DESCUENTOS DE ESTA FACTURA******
                                if (DctoFactura == true)
                                {
                                    foreach (DataRow drItem in dt.Rows)
                                    {
                                        if (Convert.ToInt16(drItem["OrdServ_PorcImp"]) > 0)
                                        {
                                            if (Convert.ToString(drItem["OrdServ_PorcImp"]) == "PorcIvaTipoA")
                                            {
                                                //IVA "A";
                                                TipoTasaIVA = "3";
                                                break;
                                            }
                                            else if (Convert.ToString(drItem["OrdServ_PorcImp"]) == "PorcIvaTipoR")
                                            {
                                                //IVA "R";
                                                TipoTasaIVA = "2";
                                                break;
                                            }
                                            else
                                            {
                                                //IVA  "G";
                                                TipoTasaIVA = "1";
                                                break;
                                            }
                                        }
                                        else
                                            //IVA  "G";
                                            TipoTasaIVA = "1";
                                    }

                                    foreach (DataRow drItemdcto in dtcto.Rows)
                                    {
                                        if (TipoTasaIVA == "1")

                                            resp = objVmax.DescuentoCF("Descuento", drItemdcto["DescuentoExento"].ToString(), drItemdcto["DescuentoGravable"].ToString(), "", "", "");

                                        if (TipoTasaIVA == "3")

                                            resp = objVmax.DescuentoCF("Descuento", drItemdcto["DescuentoExento"].ToString(), "", "", drItemdcto["DescuentoGravableA"].ToString(), "");


                                        if (TipoTasaIVA == "2")

                                            resp = objVmax.DescuentoCF("Descuento", drItemdcto["DescuentoExento"].ToString(), "", drItemdcto["DescuentoGravableR"].ToString(), "", "");

                                        DctoExento = drItemdcto["DescuentoExento"].ToString();
                                        DctoGravable = drItemdcto["DescuentoGravable"].ToString() + drItemdcto["DescuentoGravableA"].ToString() + drItemdcto["DescuentoGravableR"].ToString();
                                    
                                    do
                                    {
                                        if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar()) break;
                                        ImprimirFacturaFiscall = false;
                                        mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                                        _FrmMensajes.co = 2;
                                        _FrmMensajes.avisomensaje(mensaje);
                                        _FrmMensajes.ShowDialog();
                                        _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, mensaje);
                                    } while (true);

                                    objVmax.ObtenerContadores();
                                    UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');
                                    NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString().PadLeft(7, '0');

                                    if (UltimoNumeroFacturaCancelado2 == NumeroComprobanteFiscal)
                                    {
                                        return "Error";
                                    }
                                }
                                }

                                Double subtotal = 0.00;
                                Double subtotalIgtf = 0.00;

                                // ******ENVIO EL SUBTOTAL DE LA FACTURA**************
                                //if (resp == 16 || resp == 0)
                                //{

                                    foreach (DataRow drIgtf in DtIGTF.Tables[0].Rows)
                                    {

                                        subtotal = subtotal + Convert.ToDouble(drIgtf["Abo_Monto"].ToString()) / 100;
                                        subtotalIgtf = subtotalIgtf + Convert.ToDouble(drIgtf["IGTFCALC1"].ToString());
                                    }

                                    do
                                    {
                                        if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar()) break;
                                ImprimirFacturaFiscall = false;
                                mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                                        _FrmMensajes.co = 2;
                                        _FrmMensajes.avisomensaje(mensaje);
                                        _FrmMensajes.ShowDialog();
                                        _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "No hay conexión con la impresora fiscal");
                                    } while (true);

                                    objVmax.ObtenerContadores();
                                    UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');
                                    NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString().PadLeft(7, '0');

                                    if (UltimoNumeroFacturaCancelado2 == NumeroComprobanteFiscal)
                                    {
                                        return "Error";
                                    }

                                    // Verifico si la orden tiene Igtf 1
                                    if (Convert.ToBoolean(DtIGTF.Tables[0].Rows[0]["ActivaIGTF"].ToString()) == true & DtIGTF.Tables[0].Rows[0]["Abo_Monto"].ToString() != "0")
                                    {

                                        if (DtIGTF.Tables[0].Rows[0]["IGTFCAORDSER"].ToString().Replace(",", "") == (subtotalIgtf * 100).ToString().Replace(",", ""))
                                        {
                                            resp = objVmax.SubtotalT_sinRetorno(Convert.ToString(subtotal * 100).Replace(".", ","));
                                        }
                                        else
                                            respuesta = false;
                                        Impresora_Fiscal.AgregarAccionPendiente("099");
                                    }

                                    else
                                    {
                                        resp = objVmax.Subtotal();
                                        
                                        //Modificarrrr
                                        TotalFacturaFiscal = objVmax.RetornoSubtotal.llSubtotal.ToString();
                                        NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString();

                                do
                                {
                                    if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar()) break;
                                    ImprimirFacturaFiscall = false;
                                    mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                                    _FrmMensajes.co = 2;
                                    _FrmMensajes.avisomensaje(mensaje);
                                    _FrmMensajes.ShowDialog();
                                    _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, mensaje);
                                } while (true);

                                objVmax.ObtenerContadores();
                                UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');
                                NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString().PadLeft(7, '0');

                                if (UltimoNumeroFacturaCancelado2 == NumeroComprobanteFiscal)
                                {
                                    return "Error";
                                }

                            }

                                //}
                                //else
                                //{
                                //    objVmax.Cancelar();
                                //    objVmax.Cerrar();
                                //    objVmax.CerrarPuerto();

                                //    objVmax.AbrirPuerto(glbPuertoCOM.ToString());
                                //    objVmax.ObtenerContadores();
                                //    objVmax.CerrarPuerto();
                                //    UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');

                                //    ImprimirFacturaFiscall = false;
                                //    respuesta = false;
                                //    return "Error";

                                //}
                            }

                            if (sumo01 == true)
                            {

                                // ****ENVIO LOS DESCUENTOS DE ESTA FACTURA******
                                if (DctoFactura == true)
                                {
                                    foreach (DataRow drItem in dt.Rows)
                                    {
                                        if (Convert.ToInt16(drItem["OrdServ_PorcImp"]) > 0)
                                        {
                                            if (Convert.ToString(drItem["OrdServ_PorcImp"]) == "PorcIvaTipoA")
                                            {
                                                //IVA "A";
                                                TipoTasaIVA = "3";
                                                break;
                                            }
                                            else if (Convert.ToString(drItem["OrdServ_PorcImp"]) == "PorcIvaTipoR")
                                            {
                                                //IVA "R";
                                                TipoTasaIVA = "2";
                                                break;
                                            }
                                            else
                                            {
                                                //IVA  "G";
                                                TipoTasaIVA = "1";
                                                break;
                                            }
                                        }
                                        else
                                            //IVA  "G";
                                            TipoTasaIVA = "1";
                                    }

                                    foreach (DataRow drItemdcto in dtcto.Rows)
                                    {
                                        if (TipoTasaIVA == "1")

                                            resp = objVmax.DescuentoCF("Descuento", drItemdcto["DescuentoExento"].ToString(), drItemdcto["DescuentoGravable"].ToString(), "", "", "");

                                        if (TipoTasaIVA == "3")

                                            resp = objVmax.DescuentoCF("Descuento", drItemdcto["DescuentoExento"].ToString(), "", "", drItemdcto["DescuentoGravableA"].ToString(), "");


                                        if (TipoTasaIVA == "2")

                                            resp = objVmax.DescuentoCF("Descuento", drItemdcto["DescuentoExento"].ToString(), "", drItemdcto["DescuentoGravableR"].ToString(), "", "");

                                        DctoExento = drItemdcto["DescuentoExento"].ToString();
                                        DctoGravable = drItemdcto["DescuentoGravable"].ToString() + drItemdcto["DescuentoGravableA"].ToString() + drItemdcto["DescuentoGravableR"].ToString();


                                    do
                                    {
                                        if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar()) break;
                                        ImprimirFacturaFiscall = false;
                                        mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                                        _FrmMensajes.co = 2;
                                        _FrmMensajes.avisomensaje(mensaje);
                                        _FrmMensajes.ShowDialog();
                                        _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, mensaje);
                                    } while (true);

                                    objVmax.ObtenerContadores();
                                    UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');
                                    NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString().PadLeft(7, '0');

                                    if (UltimoNumeroFacturaCancelado2 == NumeroComprobanteFiscal)
                                    {
                                        return "Error";
                                    }
                                
                                }
                                }




                                // ******ENVIO EL SUBTOTAL DE LA FACTURA**************
                                //if (resp == 16 || resp == 0)
                                //{

                                    Double subtotal = 0.00;
                                    Double subtotalIgtf = 0.00;

                                    foreach (DataRow drIgtf in DtIGTF.Tables[0].Rows)
                                    {

                                        subtotal = subtotal + Convert.ToDouble(drIgtf["Abo_Monto"].ToString()) / 100;
                                        subtotalIgtf = subtotalIgtf + Convert.ToDouble(drIgtf["IGTFCALC1"].ToString());
                                    }

                                    do
                                    {
                                        if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar()) break;
                                ImprimirFacturaFiscall = false;
                                mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                                        _FrmMensajes.co = 2;
                                        _FrmMensajes.avisomensaje(mensaje);
                                        _FrmMensajes.ShowDialog();
                                        _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "No hay conexión con la impresora fiscal");
                                    } while (true);

                                    objVmax.ObtenerContadores();
                                    UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');
                                    NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString().PadLeft(7, '0');

                                    if (UltimoNumeroFacturaCancelado2 == NumeroComprobanteFiscal)
                                    {
                                        return "Error";
                                    }

                                    // Verifico si la orden tiene Igtf 2
                                    if (Convert.ToBoolean(DtIGTF.Tables[0].Rows[0]["ActivaIGTF"].ToString()) == true & DtIGTF.Tables[0].Rows[0]["Abo_Monto"].ToString() != "0")
                                    {

                                        if (DtIGTF.Tables[0].Rows[0]["IGTFCAORDSER"].ToString().Replace(",", "") == (subtotalIgtf * 100).ToString().Replace(",", ""))
                                        {
                                            resp = objVmax.SubtotalT_sinRetorno(Convert.ToString(subtotal  * 100).Replace(".", ","));
                                        }
                                        else
                                        {
                                            Impresora_Fiscal.AgregarAccionPendiente("099");
                                            respuesta = false;
                                        }
                                    }

                                    else
                                    {
                                        resp = objVmax.Subtotal();
                                        //Modificarrrr
                                        TotalFacturaFiscal = objVmax.RetornoSubtotal.llSubtotal.ToString();
                                        NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString();

                                    }

                                //}
                                //else
                                //{
                                //    objVmax.Cancelar();
                                //    objVmax.Cerrar();
                                //    objVmax.CerrarPuerto();

                                //    objVmax.AbrirPuerto(glbPuertoCOM.ToString());
                                //    objVmax.ObtenerContadores();
                                //    objVmax.CerrarPuerto();
                                //    UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');

                                //    ImprimirFacturaFiscall = false;
                                //    respuesta = false;
                                //    return "Error";

                                //}

                            }
                        //}

                        //else
                        //{
                        //    objVmax.Cancelar();
                        //    objVmax.Cerrar();
                        //    objVmax.CerrarPuerto();

                        //    objVmax.AbrirPuerto(glbPuertoCOM.ToString());
                        //    objVmax.ObtenerContadores();
                        //    objVmax.CerrarPuerto();
                        //    UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');

                        //    ImprimirFacturaFiscall = false;
                        //    //rollbackRealizado = true;
                        //    respuesta = false;
                        //    return "Error";



                        //}

                        // *************ENVIO LOS PAGOS***********************
                       
                            dtPago = _D_DetalleOrden.Pasgos(TB_CAORDSER.Cod_Sucursal, txtNumeroOrden.Text, TB_CAORDSER.Revision, command);
                            TotalFacturaFiscal = objVmax.RetornoSubtotal.llSubtotal.ToString();
                            decimal PagosEnviados = 0;
                            foreach (DataRow drPago in dtPago.Rows)
                            {
                                if (Convert.ToDecimal(drPago["Abo_Monto"].ToString()) > 0)
                                {
                                    do
                                    {
                                        if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar()) break;
                                    ImprimirFacturaFiscall = false;
                                    mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                                        _FrmMensajes.co = 2;
                                        _FrmMensajes.avisomensaje(mensaje);
                                        _FrmMensajes.ShowDialog();
                                        _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "No hay conexión con la impresora fiscal");
                                    } while (true);

                                    objVmax.ObtenerContadores();
                                    UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');
                                    NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString().PadLeft(7, '0');

                                    if (UltimoNumeroFacturaCancelado2 == NumeroComprobanteFiscal)
                                    {
                                        return "Error";
                                    }

                                    int NumeroMaximoCaracteres = Convert.ToInt32(drPago["Abo_Tipo"].ToString().Length);
                                    if (Convert.ToDecimal(drPago["Abo_Monto_RecibidoREF"].ToString()) == 0)
                                    {
                                        resp = objVmax.PagoCF(drPago["Abo_Monto"].ToString(), drPago["Abo_Tipo"].ToString(), 1);
                                    }
                                    else
                                    {
                                        resp = objVmax.PagoCF(drPago["Abo_Monto_RecibidoREF"].ToString(), drPago["Abo_Tipo"].ToString(), 1);
                                    }
                                    PagosEnviados = PagosEnviados + Convert.ToDecimal(drPago["Abo_Monto"].ToString());
                                }
                            }

                            TotalFacturaFiscal = objVmax.RetornoSubtotal.llSubtotal.ToString();
                            decimal Calculo = Convert.ToDecimal(TotalFacturaFiscal) - PagosEnviados;

                           

                                if (Convert.ToString(Convert.ToDecimal(TotalFacturaFiscal) - PagosEnviados) == "1")
                                {

                                    resp = objVmax.PagoCF("1", "EFECTIVO", 1);
                                    _D_DetalleOrden.SP_SUMOFACTURA(TB_CAORDSER.Cod_Sucursal, NumeroComprobanteFiscal, SerialImpresora, txtNumeroOrden.Text, TotalFacturaFiscal, DctoExento, DctoGravable, command);
                                }
                                else if (Convert.ToString(Convert.ToDecimal(TotalFacturaFiscal) - PagosEnviados) == "2")
                                {

                                    resp = objVmax.PagoCF("2", "EFECTIVO", 1);
                                    _D_DetalleOrden.SP_SUMOFACTURA(TB_CAORDSER.Cod_Sucursal, NumeroComprobanteFiscal, SerialImpresora, txtNumeroOrden.Text, TotalFacturaFiscal, DctoExento, DctoGravable, command);
                                }
                                else if (Convert.ToString(Convert.ToDecimal(TotalFacturaFiscal) - PagosEnviados) == "3")
                                {

                                    resp = objVmax.PagoCF("3", "EFECTIVO", 1);
                                    _D_DetalleOrden.SP_SUMOFACTURA(TB_CAORDSER.Cod_Sucursal, NumeroComprobanteFiscal, SerialImpresora, txtNumeroOrden.Text, TotalFacturaFiscal, DctoExento, DctoGravable, command);
                                }
                                else if (Convert.ToString(Convert.ToDecimal(TotalFacturaFiscal) - PagosEnviados) == "4")
                                {

                                    resp = objVmax.PagoCF("4", "EFECTIVO", 1);
                                    _D_DetalleOrden.SP_SUMOFACTURA(TB_CAORDSER.Cod_Sucursal, NumeroComprobanteFiscal, SerialImpresora, txtNumeroOrden.Text, TotalFacturaFiscal, DctoExento, DctoGravable, command);
                                }
                                else if (Convert.ToString(Convert.ToDecimal(TotalFacturaFiscal) - PagosEnviados) == "5")
                                {

                                    resp = objVmax.PagoCF("5", "EFECTIVO", 1);
                                    _D_DetalleOrden.SP_SUMOFACTURA(TB_CAORDSER.Cod_Sucursal, NumeroComprobanteFiscal, SerialImpresora, txtNumeroOrden.Text, TotalFacturaFiscal, DctoExento, DctoGravable, command);

                                }
                            //}

                       


                        //if (resp == 16 || resp == 0)
                        //{
                            //if ("1" == "1")
                            //{

                            if ((_D_DetalleOrden.TB_PARAMETROSPGE("FactFiscalconRxPGE")) == "1" && TB_CAORDSER.Asegurada == true)
                            {
                                double ESFD = 0.00;
                                double ESFI = 0.00;
                                double CILD = 0.00;
                                double CILI = 0.00;
                                int EJED = 0;
                                int EJEI = 0;
                                double ADDD = 0.00;
                                double ADDI = 0.00;
                                // 2da Refraccion
                                double ESFD2 = 0.00;
                                double ESFI2 = 0.00;
                                double CILD2 = 0.00;
                                double CILI2 = 0.00;
                                int EJED2 = 0;
                                int EJEI2 = 0;

                                // Obtengo el Examen asociado a esta orden
                                DataSet DtsExamen = _D_DetalleOrden.OptenerExamen(TB_CAORDSER.CTE_Nacio, TB_CAORDSER.CTE_CedIden, Convert.ToInt32(TB_CAORDSER.NumExamen), TB_CAORDSER.Cod_Sucursal, command);

                                if (DtsExamen.Tables[0].Rows.Count > 0)
                                {

                                    foreach (DataRow row in DtsExamen.Tables[0].Rows)
                                    {
                                        ESFD = row["ESFD"] == DBNull.Value ? (Double)0.00 : Convert.ToDouble(row["ESFD"].ToString());
                                        ESFI = row["ESFI"] == DBNull.Value ? (Double)0.00 : Convert.ToDouble(row["ESFI"].ToString());
                                        CILD = row["CILD"] == DBNull.Value ? (Double)0.00 : Convert.ToDouble(row["CILD"].ToString());
                                        CILI = row["CILI"] == DBNull.Value ? (Double)0.00 : Convert.ToDouble(row["CILI"].ToString());
                                        EJED = row["EJED"] == DBNull.Value ? (int)0 : Convert.ToInt32(row["EJED"].ToString());
                                        EJEI = row["EJEI"] == DBNull.Value ? (int)0 : Convert.ToInt32(row["EJEI"].ToString());
                                        ADDD = row["ADDD"] == DBNull.Value ? (Double)0.00 : Convert.ToDouble(row["ADDD"].ToString());
                                        ADDI = row["ADDI"] == DBNull.Value ? (Double)0.00 : Convert.ToDouble(row["ADDI"].ToString());

                                        // 2da Refraccion
                                        ESFD2 = row["ESFD2"] == DBNull.Value ? (Double)0.00 : Convert.ToDouble(row["ESFD2"].ToString());
                                        ESFI2 = row["ESFI2"] == DBNull.Value ? (Double)0.00 : Convert.ToDouble(row["ESFI2"].ToString());
                                        CILD2 = row["CILD2"] == DBNull.Value ? (Double)0.00 : Convert.ToDouble(row["CILD2"].ToString());
                                        CILI2 = row["CILI2"] == DBNull.Value ? (Double)0.00 : Convert.ToDouble(row["CILI2"].ToString());
                                        EJED2 = row["EJED2"] == DBNull.Value ? (int)0 : Convert.ToInt32(row["EJED2"].ToString());
                                        EJEI2 = row["EJEI2"] == DBNull.Value ? (int)0 : Convert.ToInt32(row["EJEI2"].ToString());
                                    }

                                    if (CILD > 0.00)
                                    {
                                        var Formula = _L_Facturacion.Transposicion(ESFD, CILD, EJED);
                                        ESFD = Formula.TransESF;
                                        CILD = Formula.TransCIL;
                                        EJED = Formula.TransEJE;
                                    }
                                    if (CILI > 0)
                                    {
                                        var Formula = _L_Facturacion.Transposicion(ESFI, CILI, EJEI);
                                        ESFI = Formula.TransESF;
                                        CILI = Formula.TransCIL;
                                        EJEI = Formula.TransEJE;
                                    }

                                    // 2da Refraccion
                                    if (CILD2 > 0)
                                    {
                                        var Formula = _L_Facturacion.Transposicion(ESFD2, CILD2, EJED2);
                                        ESFD2 = Formula.TransESF;
                                        CILD2 = Formula.TransCIL;
                                        EJED2 = Formula.TransEJE;
                                    }
                                    if (CILI2 > 0)
                                    {
                                        var Formula = _L_Facturacion.Transposicion(ESFI2, CILI2, EJEI2);
                                        ESFI2 = Formula.TransESF;
                                        CILI2 = Formula.TransCIL;
                                        EJEI2 = Formula.TransEJE;
                                    }

                                    resp = objVmax.TextoNoFiscal("*Contrato de Garantia Extendida para");
                                    resp = objVmax.TextoNoFiscal("      Cristales Formulados:");
                                    resp = objVmax.TextoNoFiscal(" ");

                                    resp = objVmax.TextoNoFiscal("OD: ESF " + String.Format(CultureInfo.InvariantCulture, "{0:0.00}", ESFD).Replace(".", ",") + " EJE " + EJED.ToString().Replace(".", ",") + " CIL " + String.Format(CultureInfo.InvariantCulture, "{0:0.00}", CILD).Replace(".", ",") + " ADD " + String.Format(CultureInfo.InvariantCulture, "{0:0.00}", ADDD).Replace(".", ","));

                                    // 2da Refraccion
                                    if (ESFD2 != 0)
                                    {
                                        resp = objVmax.TextoNoFiscal("2da. Refracción");
                                        resp = objVmax.TextoNoFiscal("OD: ESF " + String.Format(CultureInfo.InvariantCulture, "{0:0.00}", ESFD2).Replace(".", ",") + " EJE " + EJED2.ToString().Replace(".", ",") + " CIL " + String.Format(CultureInfo.InvariantCulture, "{0:0.00}", CILD2).Replace(".", ","));
                                    }

                                    resp = objVmax.TextoNoFiscal("OI: ESF " + String.Format(CultureInfo.InvariantCulture, "{0:0.00}", ESFI).Replace(".", ",") + " EJE " + EJEI.ToString().Replace(".", ",") + " CIL " + String.Format(CultureInfo.InvariantCulture, "{0:0.00}", CILI).Replace(".", ",") + " ADD " + String.Format(CultureInfo.InvariantCulture, "{0:0.00}", ADDI).Replace(".", ","));
                                    // 2da Refraccion
                                    if (ESFI2 != 0)
                                    {
                                        resp = objVmax.TextoNoFiscal("2da. Refracción");
                                        resp = objVmax.TextoNoFiscal("OI: ESF " + String.Format(CultureInfo.InvariantCulture, "{0:0.00}", ESFI2).Replace(".", ",") + " EJE " + EJEI2.ToString().Replace(".", ",") + " CIL " + String.Format(CultureInfo.InvariantCulture, "{0:0.00}", CILI2).Replace(".", ","));
                                    }

                                    resp = objVmax.TextoNoFiscal(" ");
                                    resp = objVmax.TextoNoFiscal("Condiciones legales en el Contrato");
                                    resp = objVmax.TextoNoFiscal("Suscrito.");
                                    resp = objVmax.TextoNoFiscal(" ");
                                }

                            }

                            
                            // string Fecha2 = DateTime.Today.ToString("yyyyMMdd");

                            do
                            {
                                if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar()) break;
                            ImprimirFacturaFiscall = false;
                            mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(mensaje);
                                _FrmMensajes.ShowDialog();
                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "No hay conexión con la impresora fiscal");
                            } while (true);

                            objVmax.ObtenerContadores();
                            UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');
                            NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString().PadLeft(7, '0');

                            if (UltimoNumeroFacturaCancelado2 == NumeroComprobanteFiscal)
                            {
                                return "Error";
                            }

                            resp = objVmax.TextoNoFiscal("");
                            resp = objVmax.TextoNoFiscal("Numero Orden: " + txtNumeroOrden.Text);

                            string nroTransferenciaSegurosImpresion = NormalizarNroTransferenciaSeguros(nroTransferenciaSeguros);
                            if (!string.IsNullOrEmpty(nroTransferenciaSegurosImpresion))
                            {
                                resp = objVmax.TextoNoFiscal("Orden Seguros Mercantil: " + nroTransferenciaSegurosImpresion);
                            }

                            resp = objVmax.TextoNoFiscal("");
                                
                            string ImpTextNoFiscal = _D_DetalleOrden.TB_PARAMETRO("ImpTextNoFiscal");

                                if (ImpTextNoFiscal == "1")
                                {
                                    //// Texto de GRACIAS POR SU COMPRA
                                    DataTable DtTexto = _D_DetalleOrden.TB_INUTILIZADO();

                                    foreach (DataRow row in DtTexto.Rows)
                                    {
                                        resp = objVmax.TextoNoFiscal(row["texto"].ToString());
                                    }
                                }
                        if (MontoDonacion > 0)
                        {
                            resp = objVmax.TextoNoFiscal("Propina/Donacion " + MontoDonacion.ToString("N2"));
                            resp = objVmax.TextoNoFiscal("Monto a pagar " + (PagosEnviados / 100m).ToString("N2"));
                        }

                        do
                            {
                                if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar()) break;
                            ImprimirFacturaFiscall = false;
                            mensaje = _Impresora_Fiscal.stringBuilder.ToString();

                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(mensaje);
                                _FrmMensajes.ShowDialog();
                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "No hay conexión con la impresora fiscal");
                            } while (true);

                            objVmax.ObtenerContadores();
                            UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');
                            NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString().PadLeft(7, '0');

                            if (UltimoNumeroFacturaCancelado2 == NumeroComprobanteFiscal)
                            {
                                return "Error";
                            }

                           

                        do
                        {
                            //uint cantFact = 0;
                            //objVmax.ObtenerReporteMf("");
                            //cantFact = objVmax.RetornoMF.uiTotalFacturasEmitidas;


                            //objVmax.ObtenerReporteMf("");
                            //cantFact = objVmax.RetornoMF.uiTotalFacturasEmitidas;
                            // lo que nos dice Vmas 
                            // 🔹 Para modelos VMAX2: 0x0001 = tapa abierta o sin papel
                            //if (!string.IsNullOrEmpty(Resss) && Resss != "0000") 
                            objVmax.ObtenerContadores();

                            //objVmax.ObtenerReporteMf("");
                            UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');
                            NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString().PadLeft(7, '0');

                            //_D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "obt contadores: anu" + UltimoNumeroFacturaCancelado2 + " fact " + NumeroComprobanteFiscal);


                            if (UltimoNumeroFacturaCancelado2 == NumeroComprobanteFiscal)
                            {
                                return "Error";
                            }


                            uint Resss = 0;
                            Resss = objVmax.Cerrar();

                            if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar() & (Resss == 0 || Resss == 16)) break;
                            ImprimirFacturaFiscall = false;
                            mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                            if (string.IsNullOrWhiteSpace(mensaje))
                            {
                                mensaje = "Verifique la conexión de la impresora fiscal";
                            }
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje(mensaje);
                            _FrmMensajes.ShowDialog();
                            //_D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "aqui Resss =" + Resss);

                            _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "No hay conexión con la impresora fiscal");
                        } while (true);

                       
                        //resp = 1;
                        //do
                        //{
                        //    if (resp == 16 || resp == 0) break;
                        //    resp = objVmax.Cerrar();
                        //    //if (_Impresora_Fiscal.VerficarConexionImpresoraFiscalSinCerrar()) break;
                        //    //mensaje = _Impresora_Fiscal.stringBuilder.ToString();
                        //    _FrmMensajes.co = 2;
                        //    _FrmMensajes.avisomensaje("No hay conexión con la impresora fiscal");
                        //    _FrmMensajes.ShowDialog();
                        //    _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "No hay conexión con la impresora fiscal");
                        //} while (true) ;



                        resp = objVmax.CerrarPuerto();
                             
                            ImprimirFacturaFiscall = true;
                            NumeroComprobanteFiscal = objVmax.RetornoAbrirFactura.uiNumeroFactura.ToString();
                            string Ultimo_Tiket_Anulado = objVmax.RetornoAbrirFactura.uiUltNumeroCancelado.ToString();


                            switch (NumeroComprobanteFiscal.Length)
                            {
                                case 7:
                                    {
                                        NumeroComprobanteFiscal = NumeroComprobanteFiscal;
                                        Ultimo_Tiket_Anulado = Ultimo_Tiket_Anulado;
                                        break;
                                    }

                                case 6:
                                    {
                                        NumeroComprobanteFiscal = "0" + NumeroComprobanteFiscal;
                                        Ultimo_Tiket_Anulado = "0" + Ultimo_Tiket_Anulado;
                                        break;
                                    }

                                case 5:
                                    {
                                        NumeroComprobanteFiscal = "00" + NumeroComprobanteFiscal;
                                        Ultimo_Tiket_Anulado = "00" + Ultimo_Tiket_Anulado;
                                        break;
                                    }

                                case 4:
                                    {
                                        NumeroComprobanteFiscal = "000" + NumeroComprobanteFiscal;
                                        Ultimo_Tiket_Anulado = "000" + Ultimo_Tiket_Anulado;
                                        break;
                                    }

                                case 3:
                                    {
                                        NumeroComprobanteFiscal = "0000" + NumeroComprobanteFiscal;
                                        Ultimo_Tiket_Anulado = "0000" + Ultimo_Tiket_Anulado;
                                        break;
                                    }

                                case 2:
                                    {
                                        NumeroComprobanteFiscal = "00000" + NumeroComprobanteFiscal;
                                        Ultimo_Tiket_Anulado = "00000" + Ultimo_Tiket_Anulado;
                                        break;
                                    }

                                case 1:
                                    {
                                        NumeroComprobanteFiscal = "000000" + NumeroComprobanteFiscal;
                                        Ultimo_Tiket_Anulado = "000000" + Ultimo_Tiket_Anulado;
                                        break;
                                    }
                            }

                            iGTF = 0.00;
                            foreach (DataRow drIgtf in DtIGTF.Tables[0].Rows)
                            {

                                iGTF = iGTF + Convert.ToDouble(drIgtf["IGTFCALC1"].ToString());
                            }

                            string cedula = txtCedula.Text;
                            string Nacionalidad = cedula[0].ToString();
                            //int tiempoImpTermica = Convert.ToInt32(_D_DetalleOrden.TB_PARAMETRO("TiempoImpTerm"));

                            //// Esperar un tiempo para que la impresora emita el ticket
                            //Thread.Sleep(tiempoImpTermica); // Esperar 5 segundos (ajusta el tiempo según sea necesario)
                            
                                if (resp == 0 && (UltimoNumeroFacturaCancelado2 != NumeroComprobanteFiscal) && (NumeroComprobanteFiscal.Trim() != "0000000"))
                                {


                                    Transaccion = _D_DetalleOrden.GetFactura(TB_CAORDSER.Cod_Sucursal, NumeroComprobanteFiscal, Fecha2, Nacionalidad,
                                 txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), TB_CAORDSER.COD_EMPLEADO, TB_CAORDSER.Cod_Venta, txtNumeroOrden.Text, Convert.ToString(TB_CAORDSER.Fec_ofrecido.ToString("yyyyMMdd")), TB_CAORDSER.Hor_ofrecido, Convert.ToDouble(String.Format(CultureInfo.InvariantCulture, "{0:0.00}", (Convert.ToDouble(DtIGTF.Tables[0].Rows[0]["BaseImponible"].ToString()) / 100) - MontoDonacion).Replace(".", ",")),
                                  Convert.ToDouble(String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Convert.ToDouble(DtIGTF.Tables[0].Rows[0]["Alicuota"].ToString()) / 100).Replace(".", ",")), TB_CAORDSER.VtaDescuento, ((totalpagos / 100)-MontoDonacion), TB_USUARIO.COD_USR, 0, 0, SerialImpresora,
                                 Fact_MontoExento-MontoDonacion, Fact_MontoGravable, 0, iGTF, "A", command);

                                    if (Transaccion == "YA_FACTURADA")
                                    {
                                        // La base ya tiene una factura 'A' vigente para esta orden:
                                        // no se postea, no se audita 071 y el finally no inserta la 'I'.
                                        _facturaDuplicadaAbortada = true;
                                        ImprimirFacturaFiscall = false;
                                        return "YA_FACTURADA";
                                    }

                                    _D_DetalleOrden.PostFactManual(NumeroComprobanteFiscal, txtNumeroOrden.Text, SerialImpresora, "VENEZUELA", command);
                                    Num_Factura = NumeroComprobanteFiscal;

                                    _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "071", TB_USUARIO.COD_EMPLEADO, "OS: " + txtNumeroOrden.Text + ", Factura: " + NumeroComprobanteFiscal + ", Serial: " + SerialImpresora + " Último número de factura anulada: " + UltimoNumeroFacturaCancelado2.PadLeft(7, '0'));


                                }
                                else
                                {
                                    //Impresora_Fiscal.AgregarAccionPendiente("100");
                                    ImprimirFacturaFiscall = false;
                                    return "Error";
                                }
                            //}

                        //}
                        //else
                        //{

                        //    // SI NO COINCIDEN, ANULO EL TICKET

                        //    objVmax.Cancelar();
                        //    objVmax.Cerrar();
                        //    objVmax.CerrarPuerto();

                        //    objVmax.AbrirPuerto(glbPuertoCOM.ToString());
                        //    objVmax.ObtenerContadores();
                        //    objVmax.CerrarPuerto();
                        //    UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');

                        //    ImprimirFacturaFiscall = false;
                        //    respuesta = false;

                        //    objVmax.ObtenerReporteInformativo();
                        //    //SerialImpresora = objVmax.RetornoMI.sSerial;
                        //    if (resp == 16 || resp == 0)
                        //    {
                        //        resp = objVmax.Cerrar();
                        //    }
                        //    else
                        //    {
                        //        mensaje = "No hay conexión con la impresora fiscal";
                        //        _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "No hay conexión con la impresora fiscal");
                        //        _FrmMensajes.co = 2;
                        //        _FrmMensajes.avisomensaje(mensaje);
                        //        _FrmMensajes.ShowDialog();
                        //        btnCancelar1.PerformClick();
                        //    }

                        //    return "Error";



                        //}

                        return Transaccion;
                    }


                }
                else
                {
                    string NroControl = Convert.ToString(TxtNroCorrelativo.Text);
                    NroControl = NroControl.Replace("_", "");

                    // Se valida que el numero de control tenga 11 caracteres y el numero de factura 11
                    if (NroControl.Trim().Length < 11 | TxtNumFact.Text.Trim().Length != 7)
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("El número de factura debe tener 7 dígitos y el número de control 10 dígitos");
                        _FrmMensajes.ShowDialog();
                        return "FALLIDO";

                    }

                    decimal totalpagosManual = 0; //Corrección IA: Montos Factura manual

                    // OBTENGO LA SUMATORIA DE LOS ABONOS PARA enviarlos en la factura manual  
                    DataTable dtPago = _D_DetalleOrden.TEMP_ABONO(TB_CAORDSER.Cod_Sucursal, txtNumeroOrden.Text, TB_CAORDSER.Revision, command);

                    foreach (DataRow drPago in dtPago.Rows)
                    {
                        totalpagosManual = totalpagosManual + Convert.ToDecimal(drPago["Abo_Monto"]); //Corrección IA: Montos Factura manual
                    }


                    // OBTENGO el IGTF enviarlos en la factura manual  
                    iGTF = 0.00;
                    foreach (DataRow drIgtf in DtIGTF.Tables[0].Rows)
                    {

                        iGTF = iGTF + Convert.ToDouble(drIgtf["IGTFCALC1"].ToString());
                    }

                    // OBTENGO el Fact_MontoExento y  Fact_MontoGravable  en la factura manual 
                    Fact_MontoExento = 0;
                    Fact_MontoGravable = 0;
                    foreach (DataRow drItem in dt.Rows)
                    {
                        if (Convert.ToString(drItem["ART_EXENTO"]) == "1")
                        {
                            Fact_MontoExento = Fact_MontoExento + (Convert.ToDouble(drItem["Ordserv_Bruto"]) - (Convert.ToDouble(drItem["Ordserv_Dto"]) / 100));

                        }
                        else
                        {
                            Fact_MontoGravable = Fact_MontoGravable + (Convert.ToDouble(drItem["Ordserv_Bruto"]) - (Convert.ToDouble(drItem["Ordserv_Dto"]) / 100));
                        }

                    }


                    // FACTURA MANUAL 
                    // Si es factura manual se llena tbfactura de la siguiente manera 
                    string cedula = txtCedula.Text.Substring(2, txtCedula.Text.Length - 2);
                    string Nacionalidad = txtCedula.Text.Substring(0, 1);

                    Transaccion = _D_DetalleOrden.GetFactura(TB_CAORDSER.Cod_Sucursal, TxtNumFact.Text, Fecha2, Nacionalidad,
                                     txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), TB_CAORDSER.COD_EMPLEADO, TB_CAORDSER.Cod_Venta, txtNumeroOrden.Text, Convert.ToString(TB_CAORDSER.Fec_ofrecido.ToString("yyyyMMdd")), TB_CAORDSER.Hor_ofrecido, Convert.ToDouble(Convert.ToDecimal(DtIGTF.Tables[0].Rows[0]["BaseImponible"]) / 100 - Convert.ToDecimal(MontoDonacion) / 100), //Corrección IA: Montos Factura manual
                                      Convert.ToDouble(Convert.ToDecimal(DtIGTF.Tables[0].Rows[0]["Alicuota"]) / 100), TB_CAORDSER.VtaDescuento, Convert.ToDouble(totalpagosManual - Convert.ToDecimal(MontoDonacion) / 100), TB_USUARIO.COD_USR, 0, 0, "FACTMANUAL", //Corrección IA: Montos Factura manual
                                     Fact_MontoExento-MontoDonacion, Fact_MontoExento, 0, iGTF, "A", command, true, _L_ListaOrdenes.Completar_Numero_Control(TxtNroCorrelativo.Text));


                    if (Transaccion == "YA_FACTURADA")
                    {
                        // La base ya tiene una factura 'A' vigente para esta orden:
                        // no se postea, no se audita 071 y el finally no inserta la 'I'.
                        _facturaDuplicadaAbortada = true;
                        ImprimirFacturaFiscall = false;
                        return "YA_FACTURADA";
                    }

                    _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "071", TB_USUARIO.COD_EMPLEADO, "OS: " + txtNumeroOrden.Text + ", Factura: " + TxtNumFact.Text + ", Serial: " + "FACTMANUAL");

                    _D_DetalleOrden.PostFactManual(TxtNumFact.Text, txtNumeroOrden.Text, "FACTMANUAL", "VENEZUELA", command);
                    Num_Factura = TxtNumFact.Text;

                    if (Transaccion == "SATISFACTORIO")
                    {
                        ImprimirFacturaFiscall = true;
                    }

                    else
                    {
                        ImprimirFacturaFiscall = false;
                    }

                }

                return Transaccion;
            }
            catch (SqlException ex)
            {
                _FrmMensajes.co = 2;
                if (ex.Number == 2627) // Código de error común para violación de clave primaria
                {
                    _FrmMensajes.avisomensaje("Este número de factura ya existe");
                    Impresora_Fiscal.AgregarAccionPendiente("101");
                }   
                else
                {
                    _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                }

                _FrmMensajes.ShowDialog();
                objVmax.Cancelar();
                objVmax.Cerrar();
                objVmax.CerrarPuerto();

                objVmax.AbrirPuerto(glbPuertoCOM.ToString());
                objVmax.ObtenerContadores();
                objVmax.CerrarPuerto();
                UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');

                ImprimirFacturaFiscall = false;
                return "";
            }
            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                // Manejar otras excepciones
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
                objVmax.Cancelar();
                objVmax.Cerrar();
                objVmax.CerrarPuerto();

                objVmax.AbrirPuerto(glbPuertoCOM.ToString());
                objVmax.ObtenerContadores();
                objVmax.CerrarPuerto();
                UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');

                ImprimirFacturaFiscall = false;
                return "";
            }


            finally
            {
                try
                {
                    uint resp = 0;
                    string Resp;
                    if (!_facturaDuplicadaAbortada && ImprimirFacturaFiscall == false)
                    {
                        if (_L_Facturacion.ValidaFactManual(command) == false && NumeroComprobanteFiscal != "0" &&  SerialImpresora != "")
                        {
                            // Reversamos la Transacion para guardar la factura en la base de datos 

                            // ✅ FUNCIÓN EXISTENTE Para Registras las nuevas Acciones
                            ProcesarAccionesPendientes();
                            if (ReversoTransaccion)
                            {
                                command.Transaction.Rollback();
                                rollbackRealizado = true;
                              
                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "091", TB_USUARIO.COD_EMPLEADO, "Número de orden " + TB_CAORDSER.NumOrdserv + " En proceso de facturación.");
                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "095", TB_USUARIO.COD_EMPLEADO, "Número de orden " + TB_CAORDSER.NumOrdserv + " Valor del Parametro Reverso Automático." + ReversoTransaccion.ToString(), command);

                                 Resp = _D_DetalleOrden.GetFactura(TB_CAORDSER.Cod_Sucursal, NumeroComprobanteFiscal.PadLeft(7, '0'), DateTime.Today.ToString("yyyyMMdd"), txtCedula.Text[0].ToString(),
                                          txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), TB_CAORDSER.COD_EMPLEADO, TB_CAORDSER.Cod_Venta, txtNumeroOrden.Text, Convert.ToString(TB_CAORDSER.Fec_ofrecido.ToString("yyyyMMdd")), TB_CAORDSER.Hor_ofrecido, Convert.ToDouble("0,00"),
                                           Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), TB_USUARIO.COD_USR, 0, 0, SerialImpresora,
                                            Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), "I", null);

                                 _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "092", TB_USUARIO.COD_EMPLEADO, "Factura fiscal reversada N° " + NumeroComprobanteFiscal.PadLeft(7, '0') + " ,Número de orden: " + txtNumeroOrden.Text + ", Serial: " + SerialImpresora);
                            }
                            else
                            {
                                command.Transaction.Commit();


                                 Resp = _D_DetalleOrden.GetFactura(TB_CAORDSER.Cod_Sucursal, NumeroComprobanteFiscal.PadLeft(7, '0'), DateTime.Today.ToString("yyyyMMdd"), txtCedula.Text[0].ToString(),
                                          txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), TB_CAORDSER.COD_EMPLEADO, TB_CAORDSER.Cod_Venta, txtNumeroOrden.Text, Convert.ToString(TB_CAORDSER.Fec_ofrecido.ToString("yyyyMMdd")), TB_CAORDSER.Hor_ofrecido, Convert.ToDouble("0,00"),
                                           Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), TB_USUARIO.COD_USR, 0, 0, SerialImpresora,
                                            Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), "I", null);
                                
                                // Si hay commit, limpiamos acciones pendientes
                                Impresora_Fiscal.LimpiarAccionesPendientes();
                            }
                            VmaxComVe.VmaxComClass objVmax = new VmaxComVe.VmaxComClass();

                            //objVmax.ObtenerReporteInformativo();
                            objVmax.AbrirPuerto(glbPuertoCOM.ToString());
                            objVmax.ObtenerContadores();
                            objVmax.CerrarPuerto();
                            UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');

                            _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "091", TB_USUARIO.COD_EMPLEADO, "Número de factura en proceso: " + NumeroComprobanteFiscal.PadLeft(7, '0') + " Último número de factura anulada: " + UltimoNumeroFacturaCancelado2.PadLeft(7, '0'));

                            //SerialImpresora = objVmax.RetornoMI.sSerial;
                            //if (resp == 16 || resp == 0)
                            //{
                            //    resp = objVmax.Cerrar();
                            //}
                            //else
                            //{
                            //    mensaje = "No hay conexión con la impresora fiscal";
                            //    _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "No hay conexión con la impresora fiscal");
                            //    _FrmMensajes.co = 2;
                            //    _FrmMensajes.avisomensaje(mensaje);
                            //    _FrmMensajes.ShowDialog();
                            //    btnCancelar1.PerformClick();
                            //}
                        }
                        else
                     
                        if (NumeroComprobanteFiscal == "" && SerialImpresora == "")
                        {
                            // ✅ FUNCIÓN EXISTENTE Para Registras las nuevas Acciones
                            Impresora_Fiscal.AgregarAccionPendiente("098");
                            
                            ProcesarAccionesPendientes();
                            if (ReversoTransaccion)
                            {
                                command.Transaction.Rollback();
                                rollbackRealizado = true;
                               
                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "091", TB_USUARIO.COD_EMPLEADO, "Número de orden " + TB_CAORDSER.NumOrdserv + " En proceso de facturación.");
                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "095", TB_USUARIO.COD_EMPLEADO, "Número de orden " + TB_CAORDSER.NumOrdserv + " Valor del Parametro Reverso Automático." + ReversoTransaccion.ToString(), command);

                                Resp = _D_DetalleOrden.GetFactura(TB_CAORDSER.Cod_Sucursal, NumeroComprobanteFiscal.PadLeft(7, '0'), DateTime.Today.ToString("yyyyMMdd"), txtCedula.Text[0].ToString(),
                                         txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), TB_CAORDSER.COD_EMPLEADO, TB_CAORDSER.Cod_Venta, txtNumeroOrden.Text, Convert.ToString(TB_CAORDSER.Fec_ofrecido.ToString("yyyyMMdd")), TB_CAORDSER.Hor_ofrecido, Convert.ToDouble("0,00"),
                                          Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), TB_USUARIO.COD_USR, 0, 0, SerialImpresora,
                                           Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), "I", null);

                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "092", TB_USUARIO.COD_EMPLEADO, "Factura fiscal reversada N° " + NumeroComprobanteFiscal.PadLeft(7, '0') + " ,Número de orden: " + txtNumeroOrden.Text + ", Serial: " + SerialImpresora);

                            }
                            else
                            {
                                command.Transaction.Commit();

                                Resp = _D_DetalleOrden.GetFactura(TB_CAORDSER.Cod_Sucursal, NumeroComprobanteFiscal.PadLeft(7, '0'), DateTime.Today.ToString("yyyyMMdd"), txtCedula.Text[0].ToString(),
                                          txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), TB_CAORDSER.COD_EMPLEADO, TB_CAORDSER.Cod_Venta, txtNumeroOrden.Text, Convert.ToString(TB_CAORDSER.Fec_ofrecido.ToString("yyyyMMdd")), TB_CAORDSER.Hor_ofrecido, Convert.ToDouble("0,00"),
                                           Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), TB_USUARIO.COD_USR, 0, 0, SerialImpresora,
                                            Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), Convert.ToDouble("0,00"), "I", null);

                                // Si hay commit, limpiamos acciones pendientes
                                Impresora_Fiscal.LimpiarAccionesPendientes();
                            }

                            objVmax.AbrirPuerto(glbPuertoCOM.ToString());
                            objVmax.ObtenerContadores();
                            objVmax.CerrarPuerto();
                            UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');

                            _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "091", TB_USUARIO.COD_EMPLEADO, "Número de factura en proceso: " + NumeroComprobanteFiscal.PadLeft(7, '0') + " Último número de factura anulada: " + UltimoNumeroFacturaCancelado2.PadLeft(7, '0'));

                            //SerialImpresora = objVmax.RetornoMI.sSerial;
                            //if (resp == 16 || resp == 0)
                            //{
                            //    resp = objVmax.Cerrar();
                            //}
                            //else
                            //{
                            //    mensaje = "No hay conexión con la impresora fiscal";
                            //    _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "090", TB_USUARIO.COD_EMPLEADO, "No hay conexión con la impresora fiscal");
                            //    _FrmMensajes.co = 2;
                            //    _FrmMensajes.avisomensaje(mensaje);
                            //    _FrmMensajes.ShowDialog();
                            //    btnCancelar1.PerformClick();
                            //}

                        }
                    }
                    else // ⬅️ SI FUE EXITOSO (ImprimirFacturaFiscall == true)
                    {
                        // Limpiar acciones pendientes 
                        Impresora_Fiscal.LimpiarAccionesPendientes();
                    }
                }
                catch (Exception ex)
                {
                    _FrmMensajes.co = 2;
                    // Manejar otras excepcionesDEBE LLENAR TODOS
                    _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error nivel 2");
                    _FrmMensajes.ShowDialog();
                    throw;
                } 
            }

        }

        private void DgvListadoOrdenes_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            //Para colocar un icono en el boton del grid
            if (e.ColumnIndex >= 0 && this.DgvListadoOrdenes.Columns[e.ColumnIndex].Name == "Eliminar" && e.RowIndex >= 0)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);
                e.CellStyle.BackColor = Color.Red;
                DataGridViewButtonCell celBoton = this.DgvListadoOrdenes.Rows[e.RowIndex].Cells["Eliminar"] as DataGridViewButtonCell;
                Icon IconAtomico;

                //Validar la fecha activa para poner un iciono o otro 
                if (Convert.ToDateTime(DgvListadoOrdenes.Rows[e.RowIndex].Cells["Fecha"].Value).ToString("yyyyMMdd") == _D_Inicio.DiaActivo().ToString("yyyyMMdd"))
                {
                
                    if(ModoClaro == false)
                    {
                        IconAtomico = new Icon(Environment.CurrentDirectory + @"\\cuadraditoOscuro2.ico");
                        HabEliminarPagos = true; //Se manda señal de boton ACTIVADO para realizar validaciones posteriores 
                    }
                    else
                    {
                        IconAtomico = new Icon(Environment.CurrentDirectory + @"\\cuadraditoOscuro.ico");
                        HabEliminarPagos = true; //Se manda señal de boton ACTIVADO para realizar validaciones posteriores 
                    }


                }
                else
                {
                    if (ModoClaro == false)
                    {
                        IconAtomico = new Icon(Environment.CurrentDirectory + @"\\cuadraditoClaro2.ico");
                        HabEliminarPagos = false; //Se manda señal de boton DESACTIVADO para realizar validaciones posteriores 

                    }

                    else 
                    {
                        IconAtomico = new Icon(Environment.CurrentDirectory + @"\\cuadraditoClaro.ico");
                        HabEliminarPagos = false;//Se manda señal de boton DESACTIVADO para realizar validaciones posteriores 

                    }
                }

                e.Graphics.DrawIcon(IconAtomico, e.CellBounds.Left + 1, e.CellBounds.Top + 0);
                this.DgvListadoOrdenes.Rows[e.RowIndex].Height = IconAtomico.Height + 0;
                this.DgvListadoOrdenes.Columns[e.ColumnIndex].Width = IconAtomico.Width + 2;
                e.Handled = true;

            }

            DgvListadoOrdenes.Size = new Size(1050, 150);
        }

        private void DgvNotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //////Esta funcion  sirve para marcar y desmarcar la lista del DataGrid de Notas 
            string PosicionActual = DgvNotas.CurrentRow.Index.ToString();
            if (DgvNotas.Columns[e.ColumnIndex].Name == "RdButom")
            {

                for (int Indice = 0; Indice <= DgvNotas.Rows.GetLastRow(DataGridViewElementStates.Displayed); Indice++)
                {
                    if (PosicionInical == "")
                    {
                        DgvNotas.Rows[Indice].Cells["RdButom"].Value = false;
                    }

                }

                if (PosicionInical == "")
                {
                    txtBsNotaCredito.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(DgvNotas.CurrentRow.Cells["SaldoNota"].Value.ToString()));
                    NotaNumFactura = DgvNotas.CurrentRow.Cells["Fact_Num"].Value.ToString();
                    NotaNumNota = DgvNotas.CurrentRow.Cells["NRONOTA"].Value.ToString();
                    MotivoNota = DgvNotas.CurrentRow.Cells["Motivo"].Value.ToString();
                    NotaMontoAplicado = Convert.ToDecimal(DgvNotas.CurrentRow.Cells["MontoAplicado"].Value);
                    DgvNotas.CurrentRow.Cells["RdButom"].Value = true;
                    txtBsNotaCredito.Enabled = true;
                    btnProcesar3.Enabled = true;
                    txtNroNota.Enabled = false;
                    rd_Nota.Enabled = false;
                    rd_Fact.Enabled = false;

                }

                if (PosicionInical != "" && PosicionActual != PosicionInical)

                {
                    txtBsNotaCredito.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(DgvNotas.CurrentRow.Cells["SaldoNota"].Value.ToString()));
                    NotaNumFactura = DgvNotas.CurrentRow.Cells["Fact_Num"].Value.ToString();
                    NotaNumNota = DgvNotas.CurrentRow.Cells["NRONOTA"].Value.ToString();
                    NotaMontoAplicado = Convert.ToDecimal(DgvNotas.CurrentRow.Cells["MontoAplicado"].Value); 
                    MotivoNota = DgvNotas.CurrentRow.Cells["Motivo"].Value.ToString();
                    DgvNotas.CurrentRow.Cells["RdButom"].Value = true;
                    txtBsNotaCredito.Enabled = true;
                    btnProcesar3.Enabled = true;
                    txtNroNota.Enabled = false;
                    rd_Nota.Enabled = false;
                    rd_Fact.Enabled = false;

                }

                if (PosicionInical != "" && PosicionActual == PosicionInical)
                {
                    txtBsNotaCredito.Text = "";
                    NotaNumFactura = "";
                    NotaNumNota = "";
                    MotivoNota = "";
                    DgvNotas.CurrentRow.Cells["RdButom"].Value = false;
                    txtBsNotaCredito.Enabled = false;
                    btnProcesar3.Enabled = false;
                    txtNroNota.Enabled = true;
                    rd_Nota.Enabled = true;
                    rd_Fact.Enabled = true;
                    PosicionInical = "Repetido";
                    PosicionActual = "-4";
                }

            }


            for (int Indice = 0; Indice <= DgvNotas.Rows.GetLastRow(DataGridViewElementStates.Displayed); Indice++)
            {

                if (Indice != Convert.ToInt64(PosicionActual))
                {
                    DgvNotas.Rows[Indice].Cells["RdButom"].Value = false;
                }

            }

            if (PosicionInical == "Repetido")
            {
                PosicionInical = "";
            }
            else
            {
                PosicionInical = DgvNotas.CurrentRow.Index.ToString();
            }

        }



        private void btnProcesar3_Click(object sender, EventArgs e)
        {
            LimpiaVariablesIdAbonoPagoMovil();
            double TotalNota = 0.00;
            double TotalOrden;
            TotalOrden = Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos));



            for (int Indice = 0; Indice <= DgvNotas.Rows.GetLastRow(DataGridViewElementStates.Displayed); Indice++)
            {
                if (DgvNotas.Rows[Indice].Cells["NRONOTA"].Value.ToString() == NotaNumNota && DgvNotas.Rows[Indice].Cells["Fact_Num"].Value.ToString() == NotaNumFactura)
                {

                    TotalNota = Convert.ToDouble(DgvNotas.Rows[Indice].Cells["SaldoNota"].Value.ToString());

                }


            }

            if (TotalOrden >= (txtBsNotaCredito.Text == "" ? (Double)0.00 : Convert.ToDouble(txtBsNotaCredito.Text.Replace(".",""))))
            {

                if (TotalNota >= (txtBsNotaCredito.Text == "" ? (Double)0.00 : Convert.ToDouble(txtBsNotaCredito.Text.Replace(".", ""))) && (txtBsNotaCredito.Text == "" ? (Double)0.00 : Convert.ToDouble(txtBsNotaCredito.Text.Replace(".", ""))) > 0)
                {

                    // Verifico que los datos del cliente de la orden sean los mismos que el de la nota 
                    // si no pido clave 

                    if ((TB_CAORDSER.CTE_Nacio + "-" + TB_CAORDSER.CTE_CedIden).Replace(" ", "") != (txtCedula.Text).Replace(" ", "") && NotaMontoAplicado > 0)
                    {
                        // Pasas el parámetro directamente en el constructor
                        FrmClaveAutorizada __FrmClaveAutorizada = new FrmClaveAutorizada("010");
                        __FrmClaveAutorizada.ShowDialog();

                        if (__FrmClaveAutorizada.DialogResult == DialogResult.OK)
                        {
                            if (__FrmClaveAutorizada.ClaveCorrecta == true)
                            {
                                string Autorizaa = VariablesGlobales.UsuarioAutorizado_FrmClaveAutorizada;
                                string DescripAuditorAbono = "OS: " + TB_CAORDSER.NumOrdserv + ", ClientePagador: " + (txtCedula.Text).Replace(" ", "") + ", Autorizado por: " + Autorizaa;
                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "306", TB_USUARIO.COD_EMPLEADO, DescripAuditorAbono);
                            }
                            else
                            {
                                return;
                            }
                        }
                        else
                        {
                            return;
                        }
                    }



                    _L_Facturacion.GuardarAbonoGrid(2,Dt_Abonos, CbxMetodosPago.Text, "Bolivares", "", txtBsNotaCredito.Text, "", DtpFecha.Value.ToString(), CbxMetodosPago.SelectedValue.ToString(), "000", "", "", "", "", "", "", "", NotaNumNota);
                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                    //-----------ConvertirBolivares---------------------------
                    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                    LimpiarTxbox();
                    VisualizarPanel("MostrarPanelPrincipal");
                    LimpiarNotasCredito();
                }

                else
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("El monto de la nota debe ser menor o igual al de la orden");
                    _FrmMensajes.ShowDialog();

                }



            }

            else
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("El monto de la nota debe ser menor o igual al de la orden");
                _FrmMensajes.ShowDialog();

            }


        }

        private void txtBsNotaCredito_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.KeyChar == 20)
            //{
            //    e.Handled = false;
            //    return;
            //}



            bool IsDec = false;
            int nroDec = 0;

            //if (txtBsNotaCredito.SelectionLength <= 0)
            //{



            //    for (int i = 0; i < txtBsNotaCredito.Text.Length; i++)
            //    {
            //        if (txtBsNotaCredito.Text[i] == ',')
            //            IsDec = true;

            //        if (IsDec && nroDec++ >= 2)
            //        {
            //            e.Handled = true;
            //            return;
            //        }


            //    }
            //}
            //if (e.KeyChar >= 44 && e.KeyChar <= 57)
            //    e.Handled = false;
            //else if (e.KeyChar == 46)
            //    e.Handled = (IsDec) ? true : false;
            //else
            //    e.Handled = true;


            //para que solo acepte numeros y una sola coma
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if (e.KeyChar == ',' && (sender as TextBox).Text.IndexOf(',') > -1)
            {
                e.Handled = true;
            }


            if (txtBsNotaCredito.Text.Contains("") && e.KeyChar == 44)
            {
                //separamos por punto
                string[] parts = txtBsNotaCredito.Text.Split(',');
                //si el primer elemento está vacío, significa que no se escribió nada antes de, entonces, añadimos el cero al textbox.
                if (parts[0].Length <= 0)
                {
                    txtBsNotaCredito.Text = "0" + txtBsNotaCredito.Text;
                    //UPDATE: colocamos el cursor al final del texto
                    txtBsNotaCredito.SelectionStart = txtBsNotaCredito.Text.Length;
                }
            }

        }

        private void txtBsNotaCredito_Click(object sender, EventArgs e)
        {
            //txtBsNotaCredito.Text = "";
        }


        private void txtCVC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtVence_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtVuelto_Validating(object sender, CancelEventArgs e)
        {
            if (TxtVuelto.Text == "")
            {
                TxtVuelto.Text = "0,00";
            }
            else
            {
                TxtVuelto.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TxtVuelto.Text).Replace(".", ",");
            }
        }

        private void TxtAbono_TextChanged(object sender, EventArgs e)
        {

        }

        private void DgvListadoOrdenes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            //DgvListadoOrdenes.Columns["Fec_Crea"]

            if (DgvListadoOrdenes.Columns[e.ColumnIndex].Name == "Eliminar")
            {
                _D_DetalleOrden.ObtenerFactura(TB_CAORDSER.NumOrdserv);

                if (TB_CAORDSER.OrSer_Status == "005")
                {
                    if ((Convert.ToDateTime(DgvListadoOrdenes.CurrentRow.Cells["Fecha"].Value).ToString("yyyyMMdd") == _D_Inicio.DiaActivo().ToString("yyyyMMdd")) && DgvListadoOrdenes.CurrentRow.Cells["Cod_Banco"].Value.ToString() == "115")
                    {
                        string mensajer = "No es posible anular el pago con Gift Card del mismo día activo";
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje(mensajer);
                        _FrmMensajes.ShowDialog();
                        return;
                    }
                    if (Convert.ToDateTime(DgvListadoOrdenes.CurrentRow.Cells["Fecha"].Value).ToString("yyyyMMdd") == _D_Inicio.DiaActivo().ToString("yyyyMMdd"))
                    {
                        if (TB_CAORDSER.OTCORRESPONDIENTE != "" && TB_CAORDSER.OTCORRESPONDIENTE != null)
                        {
                            DataTable OssHijo = _D_DetalleOrden.ObtenerOrdenHijo(TB_CAORDSER.OTCORRESPONDIENTE);
                            DataTable oFactHijo = _D_DetalleOrden.ObtenerFacturaHijo(TB_CAORDSER.OTCORRESPONDIENTE);

                            if (TB_CAORDSER.Aplica == true && TB_CAORDSER.OTCORRESPONDIENTE != "" && OssHijo.Rows[0]["Cod_Servicio"].ToString() != "003")
                            {
                                if (oFactHijo.Rows[0]["Fact_Status"].ToString() == "A")
                                {
                                    _FrmMensajes.co = 2;
                                    _FrmMensajes.avisomensaje("Esta factura es parte de una PROMOCIÓN y tiene una orden asociada. Debe anular primero la orden hijo(fact: " + oFactHijo.Rows[0]["Fact_Num"].ToString() + ") y luego proceda con esta anulación, Proceso no permitido");
                                    _FrmMensajes.ShowDialog();
                                    return;
                                }
                                else
                                {
                                    _FrmMensajes.co = 2;
                                    _FrmMensajes.avisomensaje("Esta factura es parte de una PROMOCIÓN y tiene una orden asociada la cual se encuentra abonada. Debe anular primero la orden hijo (OS: " + TB_CAORDSER.OTCORRESPONDIENTE.ToString() + ") y luego proceda con esta anulación, Proceso no permitido");
                                    _FrmMensajes.ShowDialog();
                                    return;
                                }
                            }
                        }

                        // Pasas el parámetro directamente en el constructor
                        FrmClaveAutorizada _FrmClaveAutorizada = new FrmClaveAutorizada("002");

                        _FrmClaveAutorizada.ShowDialog();

                        if (_FrmClaveAutorizada.DialogResult == DialogResult.OK)
                        {
                            if (_FrmClaveAutorizada.ClaveCorrecta == true)
                            {
                                string mensaje = "¿ Está seguro de devolver este pago ? ";
                                _FrmMensajes.co = 3;
                                _FrmMensajes.avisomensaje(mensaje);
                                _FrmMensajes.ShowDialog();

                                if (_FrmMensajes.DialogResult == DialogResult.OK)
                                {
                                    using (FrmAnulacion frmAnulacion = new FrmAnulacion())
                                    {
                                        frmAnulacion.AnulacionPagos = true;
                                        frmAnulacion.IdAbono = Convert.ToInt32(DgvListadoOrdenes.CurrentRow.Cells["ID_Abono"].Value.ToString());
                                        frmAnulacion.codBanco = DgvListadoOrdenes.CurrentRow.Cells["Cod_Banco"].Value.ToString();
                                        //Si es una orden GiftCard
                                        if (TB_CAORDSER.Cod_DetVta == "10")
                                        {
                                            DataTable OsGiftCard = _lGiftCard.ObtenerGiftCard(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, "");

                                            frmAnulacion.Abo_CVCNROCHEQUE = OsGiftCard.Rows[0]["CodigoGiftCard"].ToString();
                                        }
                                        //Si el pago a anular es de GiftCard
                                        if (DgvListadoOrdenes.CurrentRow.Cells["Cod_Banco"].Value.ToString() == "015")
                                        {
                                            frmAnulacion.Abo_CVCNROCHEQUE = DgvListadoOrdenes.CurrentRow.Cells["Abo_CVCNROCHEQUE"].Value.ToString();
                                        }
                                        frmAnulacion.MontoAnulacion = Convert.ToDouble(DgvListadoOrdenes.CurrentRow.Cells["Abo_Monto"].Value.ToString());
                                        frmAnulacion.TipoPagoAnular = DgvListadoOrdenes.CurrentRow.Cells["Tipo_Pago"].Value.ToString();
                                        frmAnulacion.GerenteAutoriza = VariablesGlobales.UsuarioAutorizado_FrmClaveAutorizada;
                                        // 2. Abrimos el formulario de forma modal (bloquea la facturación hasta que se cierre)
                                        DialogResult resultado = frmAnulacion.ShowDialog();

                                        // 3. Evaluamos si la anulación en FrmAnulacion fue exitosa
                                        if (resultado == DialogResult.OK)
                                        {
                                            // ¡AQUÍ continúa la lógica de facturación SÓLO si la anulación fue exitosa!
                                            LimpiarGrid();

                                            DataTable Pagos = _L_Facturacion.MostarPagosGrid(TB_CAORDSER.Cod_Sucursal, txtNumeroOrden.Text, TB_CAORDSER.Revision);

                                            if (Pagos.Rows.Count > 0)
                                            {
                                                CantAbonosPrevios = Pagos.Rows.Count;
                                                DgvListadoOrdenes.DataSource = Pagos;
                                                CrearObjetos();
                                            }

                                            CargarDatosOrden(txtNumeroOrden.Text, txtNombreCliente.Text, TB_CAORDSER.Revision);

                                            // ... resto de tu código de facturación ...
                                        }
                                        else
                                        {
                                            // Si el usuario canceló o falló la anulación en WooCommerce, interrumppes el flujo
                                            //MessageBox.Show("La anulación fue cancelada o no se pudo completar. El proceso de facturación se detendrá.");
                                            return;
                                        }
                                    }


                                    
                                    //_FrmAnulacion.ShowDialog();

                                }
                                else
                                {
                                    string mensajer = "La clave ingresada es invalida";
                                    _FrmMensajes.co = 2;
                                    _FrmMensajes.avisomensaje(mensajer);
                                    _FrmMensajes.ShowDialog();
                                }

                                

                            }


                        }


                    }

                    else
                    { //CUANDO NO SE PUEDE ELIMINAR PAGOS PORQUE NOP FUEREO REALIZADOS EL MISMO DIA DEL DIA ACTIVO

                        if (HabEliminarPagos==true) //Si el boton de eliminarpago  llegase a estar activado se muestra el siguiente mensaje 
                        {
                            _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("La fecha del abono debe ser igual al día activo, para eliminar el abono. Proceso no permitido");
                        _FrmMensajes.ShowDialog();
                        return;
                        }

                        else // si el boton de eliminarpago se encuentra desactivado no se muestra nada 
                        {

                            //No se mnuestra nada 
                        }
                }

                }
            }
        }

        public void FormatoFacturacion1(System.Drawing.Color col1, System.Drawing.Color col3)
        {
            ModoClaro = true;

            this.BackColor = col1;

            DgvAbonos.BackgroundColor = col1;
            DgvAbonos.DefaultCellStyle.BackColor = col1;
            DgvAbonos.ColumnHeadersDefaultCellStyle.BackColor = col3;
            DgvAbonos.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30, 30);
            DgvAbonos.DefaultCellStyle.ForeColor = Color.Black;
            DgvFormula.ColumnHeadersDefaultCellStyle.BackColor = col3;

            DgvNotas.BackgroundColor = col1;
            DgvNotas.DefaultCellStyle.BackColor = col1;
            DgvNotas.ColumnHeadersDefaultCellStyle.BackColor = col3;
            DgvNotas.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30, 30);
            DgvNotas.DefaultCellStyle.ForeColor = Color.Black;

            DgvListadoOrdenes.BackgroundColor = col1;
            DgvListadoOrdenes.DefaultCellStyle.BackColor = col1;
            DgvListadoOrdenes.ColumnHeadersDefaultCellStyle.BackColor = col3;
            DgvListadoOrdenes.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30, 30);
            DgvListadoOrdenes.DefaultCellStyle.ForeColor = Color.Black;

            DgvBilletes.BackgroundColor = col1;
            DgvBilletes.DefaultCellStyle.BackColor = col1;
            DgvBilletes.ColumnHeadersDefaultCellStyle.BackColor = col3;
            DgvBilletes.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30, 30);
            DgvBilletes.DefaultCellStyle.ForeColor = Color.Black;

            DgvNotasDevolicion.BackgroundColor = col1;
            DgvNotasDevolicion.DefaultCellStyle.BackColor = col1;
            DgvNotasDevolicion.BackgroundColor = col3;
            DgvNotasDevolicion.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30, 30);
            DgvNotasDevolicion.DefaultCellStyle.ForeColor = Color.Black;

            label41.ForeColor = Color.FromArgb(30, 30, 30);
            label5.ForeColor = Color.FromArgb(30, 30, 30);
            label26.ForeColor = Color.FromArgb(30, 30, 30);
            label24.ForeColor = Color.FromArgb(30, 30, 30);
            label4.ForeColor = Color.FromArgb(30, 30, 30);
            label45.ForeColor = Color.FromArgb(30, 30, 30);
            label42.ForeColor = Color.FromArgb(30, 30, 30);
            Bs.ForeColor = Color.FromArgb(30, 30, 30);
            label27.ForeColor = Color.FromArgb(30, 30, 30);
            label28.ForeColor = Color.FromArgb(30, 30, 30);
            label22.ForeColor = Color.FromArgb(30, 30, 30);
            label21.ForeColor = Color.FromArgb(30, 30, 30);
            label6.ForeColor = Color.FromArgb(30, 30, 30);
            label43.ForeColor = Color.FromArgb(30, 30, 30);
            label44.ForeColor = Color.FromArgb(30, 30, 30);

            tabPage1.BackColor = Color.White;
            label110.BackColor = Color.White;
            label108.BackColor = Color.White;

            label11.ForeColor = Color.Black;
            label12.ForeColor = Color.Black;
            label13.ForeColor = Color.Black;
            label15.ForeColor = Color.Black;
            label16.ForeColor = Color.Black;
            label17.ForeColor = Color.Black;
            label18.ForeColor = Color.Black;
            label19.ForeColor = Color.Black;
            label20.ForeColor = Color.Black;

            label26.ForeColor = Color.Black;
            label24.ForeColor = Color.Black;
            label15.ForeColor = Color.Black;
            label27.ForeColor = Color.Black;
            label5.ForeColor = Color.Black;
            label28.ForeColor = Color.Black;
            label42.ForeColor = Color.Black;
            label4.ForeColor = Color.Black;
            label21.ForeColor = Color.Black;
            label6.ForeColor = Color.Black;
            label41.ForeColor = Color.Black;
            label45.ForeColor = Color.Black;
            label71.ForeColor = Color.Black;
            lbCedularPago.ForeColor = Color.Black;
            lbMontoPago.ForeColor = Color.Black;
            lbBancoPago.ForeColor = Color.Black;
            label22.ForeColor = Color.Black;
            label21.ForeColor = Color.Black;
            LbePagoMovil.ForeColor = Color.Black;
            LblMontoBillete.ForeColor = Color.Black;
            LblCodBillete.ForeColor = Color.Black;
            lbCedulaPago.ForeColor = Color.Black;
            label49.ForeColor = Color.Black;
            label51.ForeColor = Color.Black;
            label33.ForeColor = Color.Black;
            LblBancoRecep.ForeColor = Color.Black;

            LblTituloDatos.BackColor = Color.FromArgb(7, 167, 155);
            LblTituloDatos.ForeColor = Color.FromArgb(30, 30, 30);
            LblTituloGrid.BackColor = Color.FromArgb(7, 167, 155);
            LblTituloGrid.ForeColor = Color.FromArgb(30, 30, 30);


        }

        public void FormatoFacturacion2(System.Drawing.Color col2, System.Drawing.Color col3, System.Drawing.Color col4)
        {
            ModoClaro = false;

            this.BackColor = col2;
            DgvAbonos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DgvAbonos.ColumnHeadersDefaultCellStyle.BackColor = col4;
            DgvAbonos.BackgroundColor = col3;
            DgvAbonos.DefaultCellStyle.BackColor = col3;
            DgvAbonos.DefaultCellStyle.ForeColor = Color.White;

            DgvNotas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DgvNotas.ColumnHeadersDefaultCellStyle.BackColor = col4;
            DgvNotas.BackgroundColor = col3;
            DgvNotas.DefaultCellStyle.BackColor = col3;
            DgvNotas.DefaultCellStyle.ForeColor = Color.White;

            DgvListadoOrdenes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DgvListadoOrdenes.ColumnHeadersDefaultCellStyle.BackColor = col4;
            DgvListadoOrdenes.BackgroundColor = col3;
            DgvListadoOrdenes.DefaultCellStyle.BackColor = col3;
            DgvListadoOrdenes.DefaultCellStyle.ForeColor = Color.White;

            DgvBilletes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DgvBilletes.ColumnHeadersDefaultCellStyle.BackColor = col4;
            DgvBilletes.BackgroundColor = col3;
            DgvBilletes.DefaultCellStyle.BackColor = col3;
            DgvBilletes.DefaultCellStyle.ForeColor = Color.White;

            DgvNotasDevolicion.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DgvNotasDevolicion.ColumnHeadersDefaultCellStyle.BackColor = col4;
            DgvNotasDevolicion.BackgroundColor = col3;
            DgvNotasDevolicion.DefaultCellStyle.BackColor = col3;
            DgvNotasDevolicion.DefaultCellStyle.ForeColor = Color.White;

            tabPage1.BackColor = col3;
            label110.BackColor = col2;
            label108.BackColor = col2;

            label41.ForeColor = Color.White;
            label5.ForeColor = Color.White;
            label26.ForeColor = Color.White;
            label24.ForeColor = Color.White;
            label4.ForeColor = Color.White;
            label45.ForeColor = Color.White;
            label42.ForeColor = Color.White;
            Bs.ForeColor = Color.White;
            label27.ForeColor = Color.White;
            label28.ForeColor = Color.White;
            label22.ForeColor = Color.White;
            label21.ForeColor = Color.White;
            label6.ForeColor = Color.White;
            label43.ForeColor = Color.White;
            label44.ForeColor = Color.White;


            label11.ForeColor = Color.White;
            label12.ForeColor = Color.White;
            label13.ForeColor = Color.White;
            label15.ForeColor = Color.White;
            label16.ForeColor = Color.White;
            label17.ForeColor = Color.White;
            label18.ForeColor = Color.White;
            label19.ForeColor = Color.White;
            label20.ForeColor = Color.White;

            label26.ForeColor = Color.White;
            label24.ForeColor = Color.White;
            label15.ForeColor = Color.White;
            label27.ForeColor = Color.White;
            label5.ForeColor = Color.White;
            label28.ForeColor = Color.White;
            label42.ForeColor = Color.White;
            label4.ForeColor = Color.White;
            label21.ForeColor = Color.White;
            label6.ForeColor = Color.White;
            label41.ForeColor = Color.White;
            label45.ForeColor = Color.White;
            label71.ForeColor = Color.White;
            lbCedularPago.ForeColor = Color.White;
            lbMontoPago.ForeColor = Color.White;
            lbBancoPago.ForeColor = Color.White;
            label22.ForeColor = Color.White;
            label21.ForeColor = Color.White;
            LbePagoMovil.ForeColor = Color.White;
            LblMontoBillete.ForeColor = Color.White;
            LblCodBillete.ForeColor = Color.White;
            lbCedulaPago.ForeColor = Color.White;

            label49.ForeColor = Color.White;
            label51.ForeColor = Color.White;
            label33.ForeColor = Color.White;
            LblBancoRecep.ForeColor = Color.White;


            //GbxVentasDia.BackColor = Color.FromArgb(0, 152, 153);
            LblTituloDatos.BackColor = Color.FromArgb(0, 53, 54);
            LblTituloDatos.ForeColor = Color.White;

            LblTituloGrid.BackColor = Color.FromArgb(0, 53, 54);
            LblTituloGrid.ForeColor = Color.White;

        }

        private void CbxMoneda_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CbxMoneda.SelectedIndex != -1)
            {

                if (CbxMoneda.Text == "Dólares")
                {
                    //agregado nuevo 17-05-2023
                    DataTable dt = _D_DetalleOrden.BucarTotalAbonosRealizados(TB_CAORDSER.NumOrdserv);
                    Double Igtf_TotalAboTranferenciaDolar = Math.Round(Convert.ToDouble(dt.Rows[0]["TotalPagoIgtf"].ToString()), 2);
                    Igtf_TotalAboTranferenciaDolar = Igtf_TotalAboTranferenciaDolar + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos));
                    Double montoDonacion = Convert.ToDouble(dt.Rows[0]["PrecioDonacion"].ToString());
                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);

                    string Resultado_Parametro = _D_DetalleOrden.TB_PARAMETRO("ActivaIGTF");
                    bool Cobro_IGTF = Convert.ToBoolean(Convert.ToInt32(Resultado_Parametro));


                    if (Cobro_IGTF == true && TB_CAORDSER.Cod_DetVta != "10")
                    {
                        double MontoFaltanteIgtfbs = (Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - Igtf_TotalAboTranferenciaDolar) * 0.03;

                        txtRef.Text = Convert.ToString(Math.Round(((Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) + MontoFaltanteIgtfbs) / Convert.ToDouble(TB_TASA_Dolar.Tasa)), 2));
                        txtIGTF.Text = Convert.ToString(_L_Facturacion.CalculoIgtf(txtNumeroOrden, Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - montoDonacion - Igtf_TotalAboTranferenciaDolar), DgvAbonos));

                    }
                    else
                    {
                        txtRef.Text = Convert.ToString(Math.Round((Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) / Convert.ToDouble(TB_TASA_Dolar.Tasa)), 2));
                    }


                    //modificado 17-05-2023
                    //txtIGTF.Text = Convert.ToString(_L_Facturacion.CalculoIgtf(txtNumeroOrden, Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - Igtf_TotalAboTranferenciaDolar), DgvAbonos));
                    BolivaresConveridos(Convert.ToDouble(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) + Convert.ToDouble(txtIGTF.Text)), txtMonto2Bs);
                    //txtMonto2Bs.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) + Convert.ToDouble(txtIGTF.Text));

                    txtTasaFact.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(TB_TASA_Dolar.Tasa.ToString()));

                }

                if (CbxMoneda.Text == "Euros")
                {
                    if (CbxMoneda.Text == "Euros" && TB_TASA_Euro.Tasa != 0 && TB_TASA_Euro.Tasa != null)
                    {

                        //agregado nuevo 17-05-2023
                        DataTable dt = _D_DetalleOrden.BucarTotalAbonosRealizados(TB_CAORDSER.NumOrdserv);
                        Double Igtf_TotalAboTranferenciaDolar = Math.Round(Convert.ToDouble(dt.Rows[0]["TotalPagoIgtf"].ToString()), 2);
                        Igtf_TotalAboTranferenciaDolar = Igtf_TotalAboTranferenciaDolar + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos));
                        Double montoDonacion = Convert.ToDouble(dt.Rows[0]["PrecioDonacion"].ToString());
                        BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                        //-----------ConvertirBolivares---------------------------
                        //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                        string Resultado_Parametro = _D_DetalleOrden.TB_PARAMETRO("ActivaIGTF");
                        bool Cobro_IGTF = Convert.ToBoolean(Convert.ToInt32(Resultado_Parametro));

                        if (Cobro_IGTF == true && TB_CAORDSER.Cod_DetVta != "10")
                        {
                            double MontoFaltanteIgtfbs = (Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - Igtf_TotalAboTranferenciaDolar) * 0.03;

                            txtRef.Text = Convert.ToString(Math.Round(((Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) + MontoFaltanteIgtfbs) / Convert.ToDouble(TB_TASA_Euro.Tasa)), 2));
                            txtIGTF.Text = Convert.ToString(_L_Facturacion.CalculoIgtf(txtNumeroOrden, Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - montoDonacion - Igtf_TotalAboTranferenciaDolar), DgvAbonos));

                        }
                        else
                        {
                            txtRef.Text = Convert.ToString(Math.Round((Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) / Convert.ToDouble(TB_TASA_Euro.Tasa)), 2));
                        }


                        //modificado 17-05-2023
                        //txtIGTF.Text = Convert.ToString(_L_Facturacion.CalculoIgtf(txtNumeroOrden, Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) - Igtf_TotalAboTranferenciaDolar), DgvAbonos));
                        BolivaresConveridos(Convert.ToDouble(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) + Convert.ToDouble(txtIGTF.Text)), txtMonto2Bs);
                        //txtMonto2Bs.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".", "")) + Convert.ToDouble(txtIGTF.Text));

                        txtTasaFact.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(TB_TASA_Euro.Tasa.ToString()));

                    }
                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe Actualizar la Tasa de las Monedas y Activación de Secuencia Diaria, verifique");
                        _FrmMensajes.ShowDialog();
                    }
                    double reftotal = Convert.ToDouble(txtRef.Text.Replace(".", ""));
                    double igtftotal = Convert.ToDouble(txtIGTF.Text.Replace(".", ""));
                    double tasa = Convert.ToDouble(txtTasaFact.Text.Replace(".", ""));

                    txtTotalRef.Text = string.Format("{0:#,0.00}",  Convert.ToDecimal(reftotal + (igtftotal)));
                   



                }

            }
        }

        private void BtnClientePagador_Click(object sender, EventArgs e)
        {
            txtCedula.Enabled = true;
            ClienteAnterior = txtNombreCliente.Text;
            CedulaAnterior = txtCedula.Text;
            TlfAnterior = TxtTelefono.Text;
            CorreoAnterior = TxtCorreo.Text;


            txtCedula.Text = "";
            txtCedula.Focus();

        }

        // Cedula (sin nacionalidad) del cliente pagador MERCANTIL SEGUROS, C.A.
        // Solo se permite cuando la orden tiene la promocion 259 (Seguros Mercantil).
        private const string CedulaPagadorSegurosMercantil = "000901805";

        /// <summary>
        /// Indica si la cedula corresponde al cliente pagador MERCANTIL SEGUROS, C.A.
        /// Acepta el valor con o sin nacionalidad y con o sin ceros a la izquierda.
        /// </summary>
        private bool EsClientePagadorSegurosMercantil(string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula))
                return false;

            string soloDigitos = new string(cedula.Where(char.IsDigit).ToArray());
            if (soloDigitos.Length == 0)
                return false;

            return soloDigitos.PadLeft(CedulaPagadorSegurosMercantil.Length, '0') == CedulaPagadorSegurosMercantil;
        }

        /// <summary>
        /// Restaura los datos del cliente pagador que estaban antes de intentar
        /// seleccionar uno no permitido para la orden.
        /// </summary>
        private void RestaurarClientePagadorAnterior()
        {
            // Si no hay un pagador previo capturado (el usuario escribio la cedula
            // sin pulsar BtnClientePagador), se restaura el cliente de la orden.
            txtCedula.Text = string.IsNullOrWhiteSpace(CedulaAnterior)
                ? TB_CAORDSER.CTE_Nacio + "-" + TB_CAORDSER.CTE_CedIden
                : CedulaAnterior;
            txtCedula.Enabled = false;

            if (!string.IsNullOrWhiteSpace(ClienteAnterior))
                txtNombreCliente.Text = ClienteAnterior;
            txtNombreCliente.Enabled = false;

            if (!string.IsNullOrWhiteSpace(TlfAnterior))
                TxtTelefono.Text = TlfAnterior;
            TxtTelefono.Enabled = false;

            if (!string.IsNullOrWhiteSpace(CorreoAnterior))
                TxtCorreo.Text = CorreoAnterior;
            TxtCorreo.Enabled = false;
        }

        private void DanaServis()
        {
            _D_DetalleOrden.ObtenerFactura(TB_CAORDSER.NumOrdserv);
            DataSet Factura = _D_Dana.FactPagadaNC(TB_FACTURAS.Fact_Num, TB_FACTURAS.Fact_SerialImpresora);

            if (Factura != null)
            {
                if (Factura.Tables[2].Rows[0][0].ToString() == "1")
                {
                    DataSet dsSMS = _D_Dana.ServicioDanaActivo("ServicioDANAActivo%");
                    if (dsSMS.Tables[0].Rows.Count > 0)
                    {
                        if (dsSMS.Tables[0].Rows[0]["Valor"].ToString() == "1")
                        {

                            if (_L_DanaService.DanaService(txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), TB_CAORDSER.CTE_Nacio, "OrdenFacturada") == "OK")
                            {
                                _D_Dana.IngresarMensajeDana(_D_Inicio.Sucursal(), TB_CAORDSER.CTE_Nacio, txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), "OrdenFacturada", DateTime.Now.ToString("yyyy/MM/dd"), DateTime.Now.ToString("HH:mm:00"), TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, true);

                            }
                            else
                            {
                                _D_Dana.IngresarMensajeDana(_D_Inicio.Sucursal(), TB_CAORDSER.CTE_Nacio, txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), "OrdenFacturada", DateTime.Now.ToString("yyyy/MM/dd"), DateTime.Now.ToString("HH:mm:00"), TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, false);
                            }
                        }
                    }

                }
            }
        }

        private void txtCedula_KeyPress(object sender, KeyPressEventArgs e)
        {



            // Validacion para que solo permite caracteres alfanumericos(NO SE BORRA PORQUE PUEDE SER UTIL)
            //if ((!(char.IsNumber(e.KeyChar)) && (!(char.IsLetter(e.KeyChar))) && (e.KeyChar != (char)Keys.Back)))
            //{
            //    e.Handled = true;
            //}

            // Validacion para que solo permita numeros 
            if (!(char.IsNumber(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
            {
                e.Handled = true;
            }

            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                string cedula = txtCedula.Text;

                _L_Facturacion.BuscarCliente(cedula);

                if (_L_Facturacion.MostrarClientePag == true)
                {
                    // REGLA: MERCANTIL SEGUROS, C.A. (J-000901805) solo puede ser el
                    // cliente pagador cuando la orden tiene la promocion 259.
                    if (!_D_DetalleOrden.OrdenTieneProm259(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv)
                        && EsClientePagadorSegurosMercantil(_L_Facturacion.CedCliente))
                    {
                        RestaurarClientePagadorAnterior();
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Para seleccionar al cliente pagador 'MERCANTIL SEGUROS, C.A.', debe aplicar la promoción 'Seguros Mercantil'");
                        _FrmMensajes.ShowDialog();
                        return;
                    }

                    txtNombreCliente.Text = _L_Facturacion.NombreCliente;
                    txtNombreCliente.Enabled = false;
                    txtCedula.Text = _L_Facturacion.CedCliente;
                    txtCedula.Enabled = false;
                    TxtTelefono.Text = _L_Facturacion.TlfCliente;
                    TxtTelefono.Enabled = false;
                    TxtCorreo.Text = _L_Facturacion.CorreoCliente;
                    TxtCorreo.Enabled = false;

                }

                else
                {

                    txtNombreCliente.Text = ClienteAnterior;
                    txtNombreCliente.Enabled = false;
                    txtCedula.Text = CedulaAnterior;
                    txtCedula.Enabled = false;
                    TxtTelefono.Text = TlfAnterior;
                    TxtTelefono.Enabled = false;
                    TxtCorreo.Text = CorreoAnterior;
                    TxtCorreo.Enabled = false;

                    _FrmMensajes.co = 2;
                    string mensaje = "No se encontró el cliente";
                    _FrmMensajes.avisomensaje(mensaje);
                    _FrmMensajes.ShowDialog();


                }


            }
        }
        private string RemoveLetters(string input)
        {
            // Usar LINQ para filtrar solo los caracteres que son dígitos
            return new string(input.Where(char.IsDigit).ToArray());
        }

        private void txtCedula_Leave(object sender, EventArgs e)
        {
            if (txtCedula.Text == "")
            {
                txtNombreCliente.Text = ClienteAnterior;
                txtNombreCliente.Enabled = false;
                txtCedula.Text = CedulaAnterior;
                txtCedula.Enabled = false;


            }
            else
            { 
            string cedula = RemoveLetters(txtCedula.Text);
            _L_Facturacion.BuscarCliente(cedula);
            if (_L_Facturacion.MostrarClientePag == true)
            {
                // REGLA: MERCANTIL SEGUROS, C.A. (J-000901805) solo puede ser el
                // cliente pagador cuando la orden tiene la promocion 259.
                if (!_D_DetalleOrden.OrdenTieneProm259(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv)
                    && EsClientePagadorSegurosMercantil(_L_Facturacion.CedCliente))
                {
                    RestaurarClientePagadorAnterior();
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("Para seleccionar al cliente pagador 'MERCANTIL SEGUROS, C.A.', debe aplicar la promoción 'Seguros Mercantil'"); _FrmMensajes.ShowDialog();
                    return;
                }

                txtNombreCliente.Text = _L_Facturacion.NombreCliente;
                txtNombreCliente.Enabled = false;
                txtCedula.Text = _L_Facturacion.CedCliente;
                txtCedula.Enabled = false;
                TxtTelefono.Text = _L_Facturacion.TlfCliente;
                TxtTelefono.Enabled = false;
                TxtCorreo.Text = _L_Facturacion.CorreoCliente;
                TxtCorreo.Enabled = false;

            }

            else
            {
                txtNombreCliente.Text = ClienteAnterior;
                txtNombreCliente.Enabled = false;
                txtCedula.Text = CedulaAnterior;
                txtCedula.Enabled = false;
                TxtTelefono.Text = TlfAnterior;
                TxtTelefono.Enabled = false;
                TxtCorreo.Text = CorreoAnterior;
                TxtCorreo.Enabled = false;

                _FrmMensajes.co = 2;
                string mensaje = "No se encontró el cliente";
                _FrmMensajes.avisomensaje(mensaje);
                _FrmMensajes.ShowDialog();

            }

        }
    }

        public void FuncionSaldo0()
        {

            //Cursor = System.Windows.Forms.Cursors.WaitCursor;

            //registro Garantia
            _L_Facturacion.AgregarGarantia();

            // actualizar Fecha Ofrecida
            _D_DetalleOrden.ACTUALIZA_FECHAOFREC(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, DateTime.UtcNow);

            //mensaje de Dana
            DanaServis();

            //Cursor = System.Windows.Forms.Cursors.Default;


        }

        public void RegistroAbono_Auditor(string MontoAbonado)
        {
               _L_Facturacion.RegistarAbonoAuditor("013",TB_CAORDSER.NumOrdserv, MontoAbonado);
     
        }

        public async Task<string> ProcesarPagos(double TotalAbono, double TotalSaldoOrdenConIgtf, bool ReversoTransaccion, SqlCommand command)
        {
            string concat = TB_CAORDSER.Cod_Sucursal + TB_CAORDSER.NumOrdserv + TB_CAORDSER.Revision;
            string rept = "";
            
            string Correlativo = "";
            Num_Factura = "";
            rollbackRealizado = false;
            try
            {

                MovInventarioo = false;    
                rept = _L_Facturacion.RegistarAbonos(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, TB_USUARIO.COD_USR, Convert.ToDouble(TB_TASA_Dolar.Tasa), command);
                if (rept == "SATISFACTORIO")   
                rept = _L_Facturacion.RegistarNotaCredito(DgvAbonos, txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), NotaNumFactura, command);
                if (rept == "SATISFACTORIO")
                rept = _L_Facturacion.ActualizarSaldoNotaDevolucion(DgvAbonos, txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), NotaNumOrden, command);

                
                // Ejecuto el movimiento de inventario 
                if (TB_CAORDSER.OrSer_Status == "004" && rept == "SATISFACTORIO") // PorPagar
                {
                    rept = MovInventario(command);
                    MovInventarioo = true;

                    if (rept != "SATISFACTORIO")
                    {
                        command.Transaction.Rollback();
                        return "";
                    }


                    // Cuando la orden es lentes de contacto rebajo la reserva; ejecuto la modificacion en TB_LENTESCONTACTO y RelacionMovimientosLC
                    if (TB_CAORDSER.Cod_DetVta == "02" & _D_DetalleOrden.TB_PARAMETRO("LCManejaExist") == "1")
                    {
                        string DiaActivo = _D_Inicio.DiaActivo().ToShortDateString();
                        DataSet DST_RelacionMovimientosLC = _D_DetalleOrden.RelacionMovimientosLC(TB_CAORDSER.NumOrdserv, "O", TB_CAORDSER.Cod_Sucursal, TB_USUARIO.COD_USR, DiaActivo, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, command);
                        DataSet DST_Stock_LC = _D_DetalleOrden.Stock_LC(TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, "004", command);

                    }
                }


                // Registro los billetes 
                if (FalBod == true && rept == "SATISFACTORIO")
                {
                    foreach (DataRow fila in Dt_Billetes.Rows)
                    {
                        rept = _L_Facturacion.EnviarBilltesBD(TB_CAORDSER.NumOrdserv, fila["Tipo"].ToString(), fila["Monto_Bill"].ToString(), fila["Cod_Billete"].ToString(), (DateTime.Now).ToString("yyyy/MM/dd HH:mm"), TB_USUARIO.COD_EMPLEADO, "Guardar", command);
                    }
                }

                // Registro El Pago Movil
                if (rept == "SATISFACTORIO")
                {
                    Correlativo = _D_DetalleOrden.ID_PagoMovil(TB_CAORDSER.NumOrdserv, TB_CAORDSER.Cod_Sucursal, command);
                    rept = _L_Facturacion.RegistarPagoMovil(Dt_PagoMovil, TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, command);

                }

                string PMAutomatico = _D_DetalleOrden.TB_PARAMETRO("PMAutomatico");

                // Verifico si esta lista Para Facturar 
                
                if (TotalAbono == TotalSaldoOrdenConIgtf)
                {
                    _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "095", TB_USUARIO.COD_EMPLEADO, "Número de orden " + TB_CAORDSER.NumOrdserv + " Valor del Parametro Reverso Automático." + ReversoTransaccion.ToString(), command);
                    _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "091", TB_USUARIO.COD_EMPLEADO, "Número de orden " + TB_CAORDSER.NumOrdserv + " En proceso de facturación.", command);

                    // Nuevo desarrollo Validaciones por tipo de pago segun la promocion selecionada 
                    if (rept == "SATISFACTORIO" && ValidaPagosRequeridos(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, command).Facturar == false)
                    {
                        command.Transaction.Rollback();
                        rept = "Abortada";
                        return "";
                    }


                    // Imprimo La Factura
                    if (rept == "SATISFACTORIO" )


                        //_D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "091", TB_USUARIO.COD_EMPLEADO, "Numero de orden " + TB_CAORDSER.NumOrdserv +" En proceso de facturacion.", command);
                        if (TB_CAORDSER.Cod_DetVta != "10")
                        {
                            rept = ImprimirFacturaFiscal(txtNumeroOrden.Text, txtCedula.Text, txtNombreCliente.Text, ReversoTransaccion, command);
                            
                        }

                        if (rept == "SATISFACTORIO")
                        {
                            bool existeGiftCard = Dt_Abonos.AsEnumerable()
                                            .Any(row => row.Field<string>("CodPago") == "027");

                            if (existeGiftCard)
                            {
                                // 3. Ejecutamos de manera síncrona controlada para el hilo UI de Windows Forms (C# 7.3 compatible)
                                var resultado = Task.Run(async () =>
                                    await _lGiftCard.DebitarSaldoGiftCard(_codigoGiftCardValidado, _montoAplicadoGiftCardValidado, _idgiftCardWebValidado)
                                ).GetAwaiter().GetResult();

                                // Auditoría: trazabilidad de llamada al API GiftCard - Débito (patrón Cashea)
                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "115", TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");

                                // 4. Evaluamos la respuesta estandarizada
                                if (resultado.IsSuccess)
                                {
                                    _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "113", TB_USUARIO.COD_EMPLEADO, "NroFact: " + Num_Factura + "Monto GiftCard: " + _montoAplicadoGiftCardValidado);
                                    _FrmMensajes.co = 2;
                                    _FrmMensajes.avisomensaje(resultado.Message);
                                    _FrmMensajes.ShowDialog();
                                   //MessageBox.Show(resultado.Message, "Proceso Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                // El servidor rechazó la operación (por ejemplo, el mensaje de "tarjeta no editable" o sin fondos)
                                    _FrmMensajes.co = 2;
                                    _FrmMensajes.avisomensaje(resultado.Message);
                                    _FrmMensajes.ShowDialog();
                                    //MessageBox.Show(resultado.Message, "Atención en Punto de Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                        
                        }
                        // Imprimo el Pago Movil 
                        if (rept == "SATISFACTORIO" && PMAutomatico == "0")
                         rept = ImprimirCambio(Correlativo, Dt_PagoMovil, TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, Num_Factura, command);

                }
                else
                {
                    if (rept == "SATISFACTORIO")
                    {
                        bool existeGiftCard = Dt_Abonos.AsEnumerable()
                                        .Any(row => row.Field<string>("CodPago") == "027");

                        if (existeGiftCard)
                        {
                            // 3. Ejecutamos de manera síncrona controlada para el hilo UI de Windows Forms (C# 7.3 compatible)
                            var resultado = Task.Run(async () =>
                                await _lGiftCard.DebitarSaldoGiftCard(_codigoGiftCardValidado, _montoAplicadoGiftCardValidado, _idgiftCardWebValidado)
                            ).GetAwaiter().GetResult();

                            // Auditoría: trazabilidad de llamada al API GiftCard - Débito (patrón Cashea)
                            _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "115", TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");

                            // 4. Evaluamos la respuesta estandarizada
                            if (resultado.IsSuccess)
                            {
                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "113", TB_USUARIO.COD_EMPLEADO, "NroFact: " + Num_Factura + "Monto GiftCard: " + _montoAplicadoGiftCardValidado);
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(resultado.Message);
                                _FrmMensajes.ShowDialog();
                                //MessageBox.Show(resultado.Message, "Proceso Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                // El servidor rechazó la operación (por ejemplo, el mensaje de "tarjeta no editable" o sin fondos)
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(resultado.Message);
                                _FrmMensajes.ShowDialog();
                                //MessageBox.Show(resultado.Message, "Atención en Punto de Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }

                    }

                    // Imprimo el Pago Movil 
                    if (rept == "SATISFACTORIO" && PMAutomatico == "0")
                        rept = ImprimirCambio(Correlativo, Dt_PagoMovil, TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, Num_Factura, command);
                }

                if (rept == "SATISFACTORIO")
                {
                    if (TB_CAORDSER.Cod_DetVta == "10")
                    {
                        DataTable OsGiftCard = _lGiftCard.ObtenerGiftCard(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, "");


                        int MontoDolares = (int)Convert.ToDecimal(OsGiftCard.Rows[0]["MontoDolares"]);
                        string NombreBeneficiario = OsGiftCard.Rows[0]["NombreBeneficiario"].ToString();
                        string CorreoBeneficiario = OsGiftCard.Rows[0]["CorreoBeneficiario"].ToString();
                        string Mensaje = OsGiftCard.Rows[0]["Mensaje"].ToString();

                        if (await CrearGiftCard(CorreoBeneficiario, NombreBeneficiario, MontoDolares, TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision,Mensaje))
                        {
                            rept = "SATISFACTORIO";
                        }
                        else
                        {
                            mostrarError("Error generando la Gift Card");
                            rept = "FALLIDO";
                        }
                    }
                }

                //Attempt to commit the transaction.
            if (rept == "SATISFACTORIO")
                    command.Transaction.Commit();
                else if ((command.Transaction != null && !rollbackRealizado))
                {
                    // Si la orden ya estaba facturada no se deja nada a medias:
                    // se revierte siempre, sin importar el parametro ReversoAuto.
                    if (ReversoTransaccion || rept == "YA_FACTURADA")
                    command.Transaction.Rollback();
                    else
                        command.Transaction.Commit();
                }

                if (rept == "YA_FACTURADA")
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("La orden ya fue facturada");
                    _FrmMensajes.ShowDialog();
                }

                //Cursor = System.Windows.Forms.Cursors.Default;
                return rept;

            }

            catch (Exception ex)
            {
                rept = string.Format("Error: {0}", ex.Message);
                return rept;

                try
                {
                    command.Transaction.Rollback();
                }
                catch (Exception ex2)
                {
                    // Este bloque catch manejará cualquier error que pueda haber ocurrido
                    // en el servidor que haría que la reversión fallara, en una conexión cerrada.

                    Console.WriteLine("Rollback Exception Type: {0}", ex2.GetType());
                    Console.WriteLine("  Message: {0}", ex2.Message);
                }

            }

            finally
            {
                try
                {
                 btnCancelar1.PerformClick();
                LimpiarNotasCredito();
                _D_DetalleOrden.Limpiar_TEMP_ABONO(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision);
                Dt_PagoMovil.Clear();

                string OrSer_Statu = TB_CAORDSER.OrSer_Status;
                string Cod_Venta = TB_CAORDSER.Cod_Venta;

                _D_DetalleOrden.Datos_de_la_Orden(txtNumeroOrden.Text, TB_CAORDSER.Revision);

                if (rept == "SATISFACTORIO")
                {
                    if (TB_CAORDSER.OrSer_Saldo == 0)
                    {
                        FuncionSaldo0();// Funcion de dana, garantia, actualizar Fecha Ofrecida 

                        if (TB_CAORDSER.Cod_Venta == "002" && TB_CAORDSER.Asegurada == true && _D_DetalleOrden.TB_PARAMETROSPGE("ImprimeContrato") == "1")
                        {
                            // Para inmprimir o mostrar contrato de garantia solo cuando es trabajo convencio
                            RepContrato(concat);
                        }
                    }
                    if (TB_CAORDSER.OrSer_Saldo != 0 || TB_CAORDSER.Cod_DetVta == "10")
                    {
                           


                            mensaje = "Se ha realizado correctamente el abono";
                        _FrmMensajes.co = 1;
                        _FrmMensajes.avisomensaje(mensaje);
                        _FrmMensajes.ShowDialog();
                        LimpiarNotasCredito();

                        // Validamos si este es necesario imprimir el Reporte de Orden o de Contacto Para imprimirlo junto con el Reporte de Abono como un Sub Reporte 
                        if (OrSer_Statu == "004" && Cod_Venta != "001") // Estatus PorPagar , se ejecuto la funcion y es diferente de Venta directa
                        {
                            // Trabajo convencional reservado = 08 
                            if (TB_CAORDSER.Cod_DetVta != "08") // Solo se muestra o se imprime el reporte de la orden si no es trabajo convencional reservado 
                            {
                                // Si es trabajo de contacto se muestra este reporte 
                                if (TB_CAORDSER.Cod_DetVta == "02") // Si se procesa uan orden de contacto se muestra reporte de contacto  
                                {
                                    _FrmMostrarReporte.setParametros(concat);
                                    _FrmMostrarReporte.ConfigRep(true, true);

                                    if (_D_DetalleOrden.ParametroImpresion() == "1") // Si el parametro de impresion es 1 entonces imprime el reporte 
                                    {
                                        _FrmMostrarReporte.imprimir();

                                    }
                                    else
                                    {
                                        _FrmMostrarReporte.ShowDialog();

                                    }

                                }
                                else // si es otro tipo de trabajo 
                                {
                                     //CrearGiftCard("jreina@opticacaroni.com","JR",100);
                                    _FrmMostrarReporte.setParametros(concat);
                                    _FrmMostrarReporte.ConfigRep(true, false);

                                    if (_D_DetalleOrden.ParametroImpresion() == "1") // Si el parametro de impresion es 1 entonces imprime el reporte 
                                    {
                                        _FrmMostrarReporte.imprimir();

                                    }
                                    else
                                    {
                                        _FrmMostrarReporte.ShowDialog();

                                    }


                                }
                            }

                            else
                            {
                                _FrmMostrarReporte.setParametros(concat);
                                _FrmMostrarReporte.ConfigRep(false, false);

                                if (_D_DetalleOrden.ParametroImpresion() == "1") // Si el parametro de impresion es 1 entonces imprime el reporte 
                                {
                                    _FrmMostrarReporte.imprimir();

                                }
                                else
                                {
                                    _FrmMostrarReporte.ShowDialog();

                                }
                            }
                        }
                        else
                        {
                            _FrmMostrarReporte.setParametros(concat);
                            _FrmMostrarReporte.ConfigRep(false, false);

                            if (_D_DetalleOrden.ParametroImpresion() == "1") // Si el parametro de impresion es 1 entonces imprime el reporte 
                            {
                                _FrmMostrarReporte.imprimir();

                            }
                            else
                            {
                                _FrmMostrarReporte.ShowDialog();

                            }
                        }

                        //7//// Reporte de Declaracion se imprime si se abono la orden y el status antes era por pagar 
                        if (OrSer_Statu == "004" && (Cod_Venta == "003" | Cod_Venta == "002") && (_D_DetalleOrden.TB_PARAMETRO("ImprimeDocResp") =="1")) // Estatus PorPagar , se ejecuto la funcion es trabajo convencional o reparacion y el parametro de imprimirDeclaracion sea 1 
                        {
                            if (TB_CAORDSER.Cod_DetVta != "08")
                            {
                                ImprimirDeclaracion_CristalPropio_MonturaPropia();
                            }
                            else
                            {
                                _FrmMensajes.co = 1;
                                _FrmMensajes.avisomensaje("La orden de servicio se imprimirá cuando se asigne su RX correspondiente");
                                _FrmMensajes.ShowDialog();

                            }

                        }

                    }
                  else
                  {

                    //7//// Reporte de Declaracion se imprime si se facturo la orden y el status antes era por pagar 
                    if (OrSer_Statu == "004" && (Cod_Venta == "003" | Cod_Venta == "002") && (_D_DetalleOrden.TB_PARAMETRO("ImprimeDocResp") == "1")) // Estatus PorPagar , se ejecuto la funcion es trabajo convencional o reparacion y el parametro de imprimirDeclaracion sea 1 
                    {
                            if (TB_CAORDSER.Cod_DetVta != "08")
                            {
                                ImprimirDeclaracion_CristalPropio_MonturaPropia();
                            }
                            else
                            {
                                _FrmMensajes.co = 1;
                                _FrmMensajes.avisomensaje("La orden de servicio se imprimirá cuando se asigne su RX correspondiente");
                                _FrmMensajes.ShowDialog();

                            }

                    }

                        //7//// Reporte de Orden y Rep Contacto
                        if (OrSer_Statu == "004" && Cod_Venta != "001") // Estatus PorPagar , se ejecuto la funcion y es diferente de Venta directa
                    {
                        RepOrden(concat);// reporte de orden se emite cuando la orden tiene status por pagar 
                    }

                  }

                }

                }
                catch (Exception ex)
                {
                    // Manejo de excepciones dentro del bloque finally
                    Console.WriteLine("Ocurrió un error en la funcion ProcesarPagos, bloque finally: " + ex.Message);
                    // Puedes registrar el error o mostrar un mensaje al usuario
                }
            }


        }


        private void CbxBanco_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CbxBanco.SelectedIndex != -1)
            {

                Validar_FalBod(CbxBanco, txtTranferencia);
                //Valido que selecion estos metodos de pago para entrar en esta funcion
                if (CbxMetodosPago2.Text == "Tarjeta de Credito" | CbxMetodosPago2.Text == "Debito" | CbxMetodosPago2.SelectedValue.ToString() == "024" | CbxMetodosPago2.SelectedValue.ToString() == "025")
                {
                    PagarCASHEA(CbxBanco, txtMonto2Bs);
                }
                


                if (CbxBanco.Text == "Seguros Mercantil" | CbxBanco.Text == "SEGUROS MERCANTIL")
                {
                    int index = CbxBancoRecp.FindStringExact("Seguros Mercantil");
                    //
                    //txtTranferencia.MaxLength = 11;
                    //if (CbxMetodosPago2.Text != "Transferencia")
                    //{
                    //    _FrmMensajes.co = 1;
                    //    _FrmMensajes.avisomensaje("No puede usar este banco en este tipo de pago");
                    //    _FrmMensajes.ShowDialog();
                    //    return ;
                    //}
                    if (index != -1)
                    {
                        // El elemento existe. Puedes seleccionarlo si quieres:
                        CbxBancoRecp.SelectedIndex = index;
                    }
                    else
                    {
                        // No se encontró el texto exacto
                    }
                }

                if (CbxBanco.Text == "Gift Card" | CbxBanco.Text == "GIFT CARD")
                {
                    int index = CbxBancoRecp.FindStringExact("Gift Card");
                    //
                    //txtTranferencia.MaxLength = 11;
                    //if (CbxMetodosPago2.Text != "Transferencia")
                    //{
                    //    _FrmMensajes.co = 1;
                    //    _FrmMensajes.avisomensaje("No puede usar este banco en este tipo de pago");
                    //    _FrmMensajes.ShowDialog();
                    //    return ;
                    //}
                    if (index != -1)
                    {
                        // El elemento existe. Puedes seleccionarlo si quieres:
                        CbxBancoRecp.SelectedIndex = index;
                    }
                    else
                    {
                        // No se encontró el texto exacto
                    }
                }

                if (CbxBanco.Text == "Cupon" | CbxBanco.Text == "CUPON")
                {
                    int index = CbxBancoRecp.FindStringExact("Cupon");
                    if (index != -1)
                    {
                        CbxBancoRecp.SelectedIndex = index;
                    }
                }

            }
        }

        private void Validar_FalBod(System.Windows.Forms.ComboBox Banco, System.Windows.Forms.TextBox Tranfere)
        {
            if (Banco.Text == " FAL BOD" || Banco.SelectedValue == "007")
            {
                Tranfere.Text = "0000";
                Tranfere.Enabled = false;

            }
            else
            {

                //Tranfere.Text = "";
                Tranfere.Enabled = true;

            }
        }

        public string Validar_Cadena(string _cadena)
        {
            int MaxLength = 39;
            string Cadena = "";

            if (_cadena.Length > MaxLength)
            {
                Cadena = _cadena.Substring(0, MaxLength);
            }

            else
            {
                Cadena = _cadena;
            }

            return Cadena;
        }

        public void RepOrden(string concat)
        {

            //// Imprimir o mosotrar reporte de orden
            //// Trabajo convencional reservado = 08 
            //if (TB_CAORDSER.Cod_DetVta != "08") // Solo se muestra o se imprime el reporte de la orden si no es trabajo convencional reservado 
            //{
            //    // Si es trabajo de contacto se muestra este reporte 
            //    if (TB_CAORDSER.Cod_DetVta == "02") // Si se procesa uan orden de contacto se muestra reporte de contacto  
            //    {
            //        _FrmRepOrdenTContact.setParametros(concat);
            //        _FrmRepOrdenTContact.ConfigRep();

            //        if (_D_DetalleOrden.ParametroImpresion() == "1") // Si el parametro de impresion es 1 entonces imprime el reporte 
            //        {
            //            _FrmRepOrdenTContact.imprimir();

            //        }
            //        else
            //        {
            //            _FrmRepOrdenTContact.ShowDialog();

            //        }

            //    }
            //    else // si es otro tipo de trabajo 
            //    {
            //        _FrmRepOrden.setParametros(concat);
            //        _FrmRepOrden.ConfigRep();

            //        if (_D_DetalleOrden.ParametroImpresion() == "1") // Si el parametro de impresion es 1 entonces imprime el reporte 
            //        {
            //            _FrmRepOrden.imprimir();

            //        }
            //        else
            //        {
            //            _FrmRepOrden.ShowDialog();

            //        }

            //    }

            //}
            // Si el codigo detalle venta es igual a 08 entonces no hace nada 

            if (TB_CAORDSER.Cod_DetVta != "08") // Solo se muestra o se imprime el reporte de la orden si no es trabajo convencional reservado 
            {
                if (TB_CAORDSER.Cod_DetVta == "02") // Si se procesa uan orden de contacto se muestra reporte de contacto  
                {
                    _FrmRepOrden.setParametros(concat);
                    _FrmRepOrden.ConfigRep(false,true);

                    if (_D_DetalleOrden.ParametroImpresion() == "1") // Si el parametro de impresion es 1 entonces imprime el reporte 
                    {
                        _FrmRepOrden.imprimir();

                    }
                    else
                    {
                        //_FrmRepOrden.ShowDialog();
                        _FrmRepOrden.InicializarFormulario();
                    }


                }
                else
                {
                    _FrmRepOrden.setParametros(concat);
                    _FrmRepOrden.ConfigRep(true, false);

                    if (_D_DetalleOrden.ParametroImpresion() == "1") // Si el parametro de impresion es 1 entonces imprime el reporte 
                    {
                        _FrmRepOrden.imprimir();

                    }
                    else
                    {
                        //_FrmRepOrden.ShowDialog();
                        _FrmRepOrden.InicializarFormulario();
                    }

                }

            }


        }

        public void RepContrato(string concat)
        {

            // Para la impresion del reporte del contrato 
            _FrmRepContrat.setParametros(concat);
            _FrmRepContrat.ConfigRep();
            if (_D_DetalleOrden.ParametroImpresion() == "1")
            {
                _FrmRepContrat.imprimir();

            }
            else
            {
                _FrmRepContrat.ShowDialog();

            }



        }

        public string MovInventario(SqlCommand command)
        {
            // Para hacer el movimiento de inventario 
            _LAnulacion.CargarDetalleOrd(TB_CAORDSER.NumOrdserv, "O", "006", command); // Se coloca antes de la impresion de manera que si no encuentra la impresora el cacth no nos salte nada importante
            if (_LAnulacion.GuardoMovimientoArticulo == false)
            {
                string statusActual;
                statusActual = _D_DetalleOrden.ObtieneStatusOrden(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, command);
                if (statusActual == "005")
                {
                    mensaje = "La orden ya fue facturada";
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje(mensaje);
                    _FrmMensajes.ShowDialog();
                    command.Transaction.Rollback();
                    return mensaje;
                }
                mensaje = "Se produjo error al hacer el movimiento";
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(mensaje);
                _FrmMensajes.ShowDialog();
            }
            else
            {
                mensaje = "SATISFACTORIO";
            }

            return mensaje;
        }

        public string Verificar_Existencia (string Numero_orden ,string Cod_DetVta, string OrSer_Statu, SqlCommand command= null)
        {
           string Resp= _LAnulacion.Verificar_Existencia_Inv(Numero_orden, Cod_DetVta, OrSer_Statu, command);
            if (Resp!= "SATISFACTORIO")
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(Resp);
                _FrmMensajes.ShowDialog();
            }

            return Resp;
        }

        public void HabilitacionControl(string Able)
        {
            switch (Able)
            {
                case "Habilitar":
                    this.DgvListadoOrdenes.Enabled = true;
                    //Corrección IA: No habilitar BtnClientePagador si promo 259 y saldo ref <= 300
                    if (_D_DetalleOrden.OrdenTieneProm259(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv) && Math.Round(TB_CAORDSER.OrSer_Saldo_Mon ?? 0, 2) <= 300)
                    {
                        this.BtnClientePagador.Enabled = false;
                    }
                    else if (!string.IsNullOrEmpty(CedulaCtePagadorAlianza))
                    {
                        //Cliente pagador por convenio de alianza: el pagador lo determina el
                        //convenio, por lo que el cajero no puede cambiarlo.
                        this.BtnClientePagador.Enabled = false;
                    }
                    else
                    {
                        this.BtnClientePagador.Enabled = true;
                    }
                    //Fin Corrección IA
                    this.btnIngresar.Enabled = true;
                    LLenar_Datos_Convencional();
                    LLenar_Datos_Orden();
                   // this.btnPrincipal.Enabled = true;
                    break;

                case "Bloquear":
                    this.DgvListadoOrdenes.Enabled = false;
                    this.BtnClientePagador.Enabled = false;
                    this.btnIngresar.Enabled = false;
                    this.TxtCambioRef.Enabled = false;
                    this.textBox8.Enabled = false;
                    this.btnExamen.Enabled = false;
                    this.btnDetalleOrden.Enabled = false;

                    break;

            }


        }

        //Comentar
        private void txtNroNotaDevolucion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (rd_NotaDevolucion.Checked || rd_NunOrden.Checked)
                {
                    if (txtNroNotaDevolucion.Text != "")
                    {
                        _L_Facturacion.BuscarNotasDevolucion(txtNroNotaDevolucion.Text, rd_NotaDevolucion.Checked, txtCedula.Text.Substring(2, txtCedula.Text.Length - 2), DgvNotasDevolicion);
                        mensaje = _L_Facturacion.stringBuilder.ToString();
                        if (DgvNotasDevolicion.Rows.Count > 0)
                        {
                            CrearObjetosNotasDevolucion();

                        }

                        else
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje(mensaje);
                            _FrmMensajes.ShowDialog();
                        }

                    }

                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Debe ingresar un numero de 7 digitos");
                        _FrmMensajes.ShowDialog();
                    }
                }

                //else
                //{
                //    _FrmMensajes.co = 2;
                //    _FrmMensajes.avisomensaje("Seleciones el tipo de documento");
                //    _FrmMensajes.ShowDialog();
                //}
            }
        }

        //Comentar
        public void CrearObjetosNotasDevolucion()
        {
            try
            {

                DataGridViewCheckBoxColumn RdButom = new DataGridViewCheckBoxColumn();
                RdButom.Name = "RdButom";
                RdButom.Width = 50;
                RdButom.HeaderText = "";
                DgvNotasDevolicion.Columns.Add(RdButom);

                FormatoDataGridNotasDevolucion();

            }

            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }
        }

        //Comentar
        private void FormatoDataGridNotasDevolucion()
        {

            try
            {

                //Centrar todas las colucnas 
                DgvNotasDevolicion.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                //asignar Nombres a cada colucna 
                DgvNotasDevolicion.Columns["NRONOTA"].HeaderText = "Número Nota";
                DgvNotasDevolicion.Columns["NumOrdserv"].HeaderText = "Número de Orden";
                DgvNotasDevolicion.Columns["Motivo"].HeaderText = "Motivo";
                DgvNotasDevolicion.Columns["SaldoNota"].HeaderText = "Saldo";

                //Ancho de columna

                DgvNotasDevolicion.Columns["NRONOTA"].Width = 125;
                DgvNotasDevolicion.Columns["NumOrdserv"].Width = 160;
                DgvNotasDevolicion.Columns["Motivo"].Width = 120;
                DgvNotasDevolicion.Columns["SaldoNota"].Width = 80;
                DgvNotasDevolicion.Columns["RdButom"].Width = 57;

                //Bloquear Columna 
                DgvNotasDevolicion.Columns["NRONOTA"].ReadOnly = true;
                DgvNotasDevolicion.Columns["NumOrdserv"].ReadOnly = true;
                DgvNotasDevolicion.Columns["Motivo"].ReadOnly = true;
                DgvNotasDevolicion.Columns["SaldoNota"].ReadOnly = true;

                //Posicion  
                DgvNotasDevolicion.Columns["NRONOTA"].DisplayIndex = 0;
                DgvNotasDevolicion.Columns["NumOrdserv"].DisplayIndex = 1;
                DgvNotasDevolicion.Columns["Motivo"].DisplayIndex = 2;
                DgvNotasDevolicion.Columns["RdButom"].DisplayIndex = 4;
                DgvNotasDevolicion.Columns["SaldoNota"].DisplayIndex = 3;

                DgvNotasDevolicion.Columns["SaldoNota"].Visible = true;
                DgvNotasDevolicion.Columns["Motivo"].Visible = false;
                DgvNotasDevolicion.Columns["MontoAplicado"].Visible = false;

                DgvNotasDevolicion.Columns["SaldoNota"].DefaultCellStyle.Format = "##,##0.00";
            }


            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }
        }

        //Comentar
        private void btnCancelar4_Click(object sender, EventArgs e)
        {
            txtRef.Text = "1"; 
            LimpiaVariablesIdAbonoPagoMovil();
            LimpiarNotasDevolucion();
            VisualizarPanel("MostrarPanelPrincipal");
            LimpiarTxbox();
        }

        //Comentar
        public void LimpiarNotasDevolucion()
        {

            DgvNotasDevolicion.DataSource = "";
            DgvNotasDevolicion.DataMember = "";

            var dataGridViewColumn = DgvNotasDevolicion.Columns["RdButom"];

            if (dataGridViewColumn != null && dataGridViewColumn.Visible)

            {

                DgvNotasDevolicion.Columns.RemoveAt(DgvNotasDevolicion.Columns.Count - 1);
            }

            txtNroNotaDevolucion.Text = "";
            PosicionInicalNotaDevolucion = "";
            txtNroNotaDevolucion.Enabled = true;
            rd_NotaDevolucion.Enabled = true;
            rd_NotaDevolucion.Checked = false;
            rd_NunOrden.Enabled = true;
            rd_NunOrden.Checked = false;
            txtBsNotaDevolucion.Enabled = false;
            btnProcesar4.Enabled = false;

        }

        private void DgvNotasDevolicion_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //////Esta funcion  sirve para marcar y desmarcar la lista del DataGrid de NotasDevolucion 
            string PosicionActual = DgvNotasDevolicion.CurrentRow.Index.ToString();
            if (DgvNotasDevolicion.Columns[e.ColumnIndex].Name == "RdButom")
            {

                for (int Indice = 0; Indice <= DgvNotasDevolicion.Rows.GetLastRow(DataGridViewElementStates.Displayed); Indice++)
                {
                    if (PosicionInicalNotaDevolucion == "")
                    {
                        DgvNotasDevolicion.Rows[Indice].Cells["RdButom"].Value = false;
                    }

                }

                if (PosicionInicalNotaDevolucion == "")
                {
                    txtBsNotaDevolucion.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(DgvNotasDevolicion.CurrentRow.Cells["SaldoNota"].Value.ToString()));
                    NotaNumOrden = DgvNotasDevolicion.CurrentRow.Cells["NumOrdserv"].Value.ToString();
                    NotaNumNotaDevolucion = DgvNotasDevolicion.CurrentRow.Cells["NRONOTA"].Value.ToString();
                    NotaMontoAplicado = Convert.ToDecimal(DgvNotasDevolicion.CurrentRow.Cells["MontoAplicado"].Value);
                    MotivoNotaDevolucion = DgvNotasDevolicion.CurrentRow.Cells["Motivo"].Value.ToString();
                    DgvNotasDevolicion.CurrentRow.Cells["RdButom"].Value = true;
                    txtBsNotaDevolucion.Enabled = true;
                    btnProcesar4.Enabled = true;
                    txtNroNotaDevolucion.Enabled = false;
                    rd_NotaDevolucion.Enabled = false;
                    rd_NunOrden.Enabled = false;

                }

                if (PosicionInicalNotaDevolucion != "" && PosicionActual != PosicionInicalNotaDevolucion)

                {
                    txtBsNotaDevolucion.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(DgvNotasDevolicion.CurrentRow.Cells["SaldoNota"].Value.ToString()));
                    NotaNumOrden = DgvNotasDevolicion.CurrentRow.Cells["NumOrdserv"].Value.ToString();
                    NotaNumNotaDevolucion = DgvNotasDevolicion.CurrentRow.Cells["NRONOTA"].Value.ToString();
                    NotaMontoAplicado = Convert.ToDecimal(DgvNotasDevolicion.CurrentRow.Cells["MontoAplicado"].Value);
                    MotivoNotaDevolucion = DgvNotasDevolicion.CurrentRow.Cells["Motivo"].Value.ToString();
                    DgvNotasDevolicion.CurrentRow.Cells["RdButom"].Value = true;
                    txtBsNotaDevolucion.Enabled = true;
                    btnProcesar4.Enabled = true;
                    txtNroNotaDevolucion.Enabled = false;
                    rd_NotaDevolucion.Enabled = false;
                    rd_NunOrden.Enabled = false;

                }

                if (PosicionInicalNotaDevolucion != "" && PosicionActual == PosicionInicalNotaDevolucion)
                {
                    txtBsNotaDevolucion.Text = "";
                    NotaNumOrden = "";
                    NotaNumNotaDevolucion = "";
                    MotivoNotaDevolucion = "";
                    NotaMontoAplicado = 0;
                    DgvNotasDevolicion.CurrentRow.Cells["RdButom"].Value = false;
                    txtBsNotaDevolucion.Enabled = false;
                    btnProcesar4.Enabled = false;
                    txtNroNotaDevolucion.Enabled = true;
                    rd_NotaDevolucion.Enabled = true;
                    rd_NunOrden.Enabled = true;
                    PosicionInicalNotaDevolucion = "Repetido";
                    PosicionActual = "-4";
                }

            }
        }

        private void btnProcesar4_Click(object sender, EventArgs e)
        {
            LimpiaVariablesIdAbonoPagoMovil();
            double TotalNota = 0.00;
            double TotalOrden;
            TotalOrden = Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos));



            for (int Indice = 0; Indice <= DgvNotasDevolicion.Rows.GetLastRow(DataGridViewElementStates.Displayed); Indice++)
            {
                if (DgvNotasDevolicion.Rows[Indice].Cells["NRONOTA"].Value.ToString() == NotaNumNotaDevolucion && DgvNotasDevolicion.Rows[Indice].Cells["NumOrdserv"].Value.ToString() == NotaNumOrden)
                {

                    TotalNota = Convert.ToDouble(DgvNotasDevolicion.Rows[Indice].Cells["SaldoNota"].Value.ToString());

                }


            }

            if (TotalOrden >= (txtBsNotaDevolucion.Text == "" ? (Double)0.00 : Convert.ToDouble(txtBsNotaDevolucion.Text.Replace(".", ""))))
            {

                if (TotalNota >= (txtBsNotaDevolucion.Text == "" ? (Double)0.00 : Convert.ToDouble(txtBsNotaDevolucion.Text.Replace(".",""))) && (txtBsNotaDevolucion.Text.Replace(".", "") == "" ? (Double)0.00 : Convert.ToDouble(txtBsNotaDevolucion.Text.Replace(".", ""))) > 0)
                {
                    // Verifico que los datos del cliente de la orden sean los mismos que el de la nota 
                    // si no pido clave 

                    if ((TB_CAORDSER.CTE_Nacio + "-" + TB_CAORDSER.CTE_CedIden).Replace(" ", "") != (txtCedula.Text).Replace(" ", "") && NotaMontoAplicado > 0)
                    {
                        // Pasas el parámetro directamente en el constructor
                        FrmClaveAutorizada __FrmClaveAutorizada = new FrmClaveAutorizada("011");
                        __FrmClaveAutorizada.ShowDialog();

                        if (__FrmClaveAutorizada.DialogResult == DialogResult.OK)
                        {
                            if (__FrmClaveAutorizada.ClaveCorrecta == true)
                            {
                                string Autorizaa = VariablesGlobales.UsuarioAutorizado_FrmClaveAutorizada;
                                string DescripAuditorAbono = "OS: " + TB_CAORDSER.NumOrdserv + ", ClientePagador: " + (txtCedula.Text).Replace(" ", "") + ", Autorizado por: " + Autorizaa;
                                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "307", TB_USUARIO.COD_EMPLEADO, DescripAuditorAbono);
                            }
                            else
                            {
                                return;
                            }
                        }
                        else
                        {
                            return;
                        }
                    }

                    _L_Facturacion.GuardarAbonoGrid(2,Dt_Abonos, CbxMetodosPago.Text, "Bolivares", "", txtBsNotaDevolucion.Text, "", DtpFecha.Value.ToString(), CbxMetodosPago.SelectedValue.ToString(), "000", "", "", "", "", "", "", "", NotaNumNotaDevolucion);
                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                    //-----------ConvertirBolivares---------------------------
                    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                    LimpiarTxbox();
                    VisualizarPanel("MostrarPanelPrincipal");
                    LimpiarNotasDevolucion();
                }

                else
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("El monto debe ser igual o menor que el saldo total de la nota");
                    _FrmMensajes.ShowDialog();

                }



            }

            else
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("El monto debe ser igual o menor al saldo de la orden");
                _FrmMensajes.ShowDialog();

            }


        }

        private void PagarCASHEA(System.Windows.Forms.ComboBox Banco, System.Windows.Forms.TextBox Bolivares)
        {

            if (CbxMetodosPago2.SelectedValue.ToString() == "024" | CbxMetodosPago2.SelectedValue.ToString() == "025")
            {
                if (TB_CAORDSER.OrSer_Status == "004") //por pagar
                {
                    Double MenorMinimoAbono = Math.Round(0.50 * Convert.ToDouble((String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TB_CAORDSER.VtaTotal).Replace(".", ",")).Replace(".", ",")), 2);
                    Double TotalOrden = Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos));
                    // Si el saldo que pendiente es mayor al 50% de la orden 
                    if (TotalOrden >= MenorMinimoAbono && (CbxMetodosPago.SelectedValue.ToString() == "025"))
                    {
                        BolivaresConveridos(MenorMinimoAbono, Bolivares);
                        //Bolivares.Text = Convert.ToString(MenorMinimoAbono);
                        //Bolivares.Enabled = false;

                    }
                    // Si el saldo que pendiente es menor al 50% de la orden 
                    else
                    {
                        BolivaresConveridos(TotalOrden, Bolivares);
                        //Bolivares.Text = Convert.ToString(TotalOrden);
                        //Bolivares.Enabled = false;
                    }

                }
                else
                {
                    VisualizarPanel("MostrarPanelPrincipal");
                    LimpiarTxbox();

                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("No se permite utilizar Cashea en ordenes abonadas");
                    _FrmMensajes.ShowDialog();


                }
            }
            //else
            //{
            //    Bolivares.Enabled = true;
            //    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
            //    //-----------ConvertirBolivares---------------------------
            //    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);
            //    Bolivares.Text = Convert.ToString(Convert.ToDouble(txtMontoBs.Text.Replace(".","")));
            //    Bolivares.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(Bolivares.Text));
            //}

        }


        private bool ValidarPagosCASHEA(System.Windows.Forms.DataGridView Dt_Abono)
        {
            bool CASHEA = false;
            foreach (DataGridViewRow row in Dt_Abono.Rows)
            {
                string Codigo = row.Cells["CodBanco"].Value.ToString();
                string NombreBanco = row.Cells["Banco"].Value.ToString();
                if (Codigo == "110" | NombreBanco == "CASHEA")
                {
                    CASHEA = true;
                    Medio_Pago = "CASHEA";
                }
                if (Codigo == "116" )
                {
                    CASHEA = true;
                    Medio_Pago = "CASHEA MÁS CUOTAS";
                }

            }

            string CodPromo = "";
            // Obtengo el Examen asociado a esta orde
            DataSet DtsDetalle_Orden_consulta = _D_DetalleOrden.OptenerDetalleOrdenCompleto(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, null);

            foreach (DataRow row in DtsDetalle_Orden_consulta.Tables[1].Rows)
            {
                if (row["COD_Prom"].ToString() != "" && row["COD_Prom"].ToString() != " " && row["COD_Prom"].ToString() != null)
                {
                    CodPromo = row["COD_Prom"].ToString();
                    break;
                }
            }

            if (!string.IsNullOrEmpty(CodPromo) && CodPromo.Trim()== "259")
            {
                CASHEA = false;
            }

                return CASHEA;
        }
        private bool ValidarPagosPromocionesRealizados(System.Windows.Forms.DataGridView Dt_Abono, Double MontoMaximo)
        {
            bool PermiteRealizarPago = true;
            Double PagosCargados = 0;
            foreach (DataGridViewRow row in Dt_Abono.Rows)
            {
                string Codigo = row.Cells["CodBanco"].Value.ToString();
                string NombreBanco = row.Cells["Banco"].Value.ToString();
                if (Codigo == "112" | NombreBanco == "SEGUROS MERCANTIL")
                {
                    PagosCargados= PagosCargados + Convert.ToDouble(row.Cells["Bs"].Value.ToString().Replace(".", ""));
                }
            }

            if (PagosCargados > MontoMaximo)
                PermiteRealizarPago = false;

            return PermiteRealizarPago;
        }

        private bool ExistePagoCashea(System.Windows.Forms.DataGridView Dt_Abono)
        {
            foreach (DataGridViewRow row in Dt_Abono.Rows)
            {
                string Codigo = row.Cells["CodBanco"].Value?.ToString() ?? "";
                string NombreBanco = row.Cells["Banco"].Value?.ToString() ?? "";
                string CodPago = row.Cells["CodPago"].Value?.ToString() ?? "";
                if (Codigo == "116" | Codigo == "110" | NombreBanco.Trim().ToUpper() == "CASHEA" | CodPago == "024" | CodPago == "025")
                    return true;
            }
            return false;
        }

        private bool ValidarPagosPromociones(System.Windows.Forms.DataGridView Dt_Abono)
        {
            bool PermiteAbonar = true;

            foreach (DataGridViewRow row in Dt_Abono.Rows)
            {
                string Codigo = row.Cells["CodBanco"].Value.ToString();
                string NombreBanco = row.Cells["Banco"].Value.ToString();
                if (Codigo == "112" | NombreBanco == "SEGUROS MERCANTIL")
                {
                    PermiteAbonar = false;
                    Medio_Pago = "SEGUROS MERCANTIL";
                }

            }

            double TotalAbono = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));

            if (!PermiteAbonar && TotalAbono != Math.Round((TB_CAORDSER.OrSer_Saldo + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos))), 2))
            {
                 mensaje = "No se permite abonar con SEGUROS MERCANTIL";
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(mensaje);
                _FrmMensajes.ShowDialog();
            }
            else
            {
                PermiteAbonar = true;
            }

            return PermiteAbonar;
        }

        /// <summary>
        /// Valida que el banco 112 (SEGUROS MERCANTIL) solo se use en ordenes con la promo 259.
        /// Revisa ambos combos: pagador (CbxBanco) y receptor (CbxBancoRecp).
        /// </summary>
        private bool ValidarBancoSegurosMercantil()
        {
            const string COD_SEGUROS_MERCANTIL = "112";
            const string COD_PROMO_SEGUROS_MERCANTIL = "259";

            // Un banco que no se muestra no se esta usando. El combo conserva el valor que
            // tenga seleccionado aunque el metodo de pago actual lo tenga oculto, asi que
            // leerlo sin mirar la visibilidad produce un banco fantasma: con Cashea /
            // mas cuotas, donde los combos ni siquiera se ven, daba el mensaje de que no se
            // puede usar Seguros Mercantil cuando el cajero no estaba eligiendo ningun banco.
            string bancoPagador = CbxBanco.Visible
                ? (CbxBanco.SelectedValue?.ToString()?.Trim() ?? "")
                : "";
            string bancoReceptor = CbxBancoRecp.Visible
                ? (CbxBancoRecp.SelectedValue?.ToString()?.Trim() ?? "")
                : "";

            //No se esta usando el 112, no hay nada que validar
            if (bancoPagador != COD_SEGUROS_MERCANTIL &&
                bancoReceptor != COD_SEGUROS_MERCANTIL)
                return true;

            if (OrdenTienePromo(COD_PROMO_SEGUROS_MERCANTIL))
                return true;

            mensaje = "No puede usar el banco Seguros mercantil en esta venta";
            _FrmMensajes.co = 2;
            _FrmMensajes.avisomensaje(mensaje);
            _FrmMensajes.ShowDialog();
            return false;
        }

        /// <summary>
        /// Indica si el pago actual es una transferencia de una orden con la
        /// promocion Seguros Mercantil (259).
        /// </summary>
        private bool EsTransferenciaSegurosMercantil()
        {
            if (CbxMetodosPago2 == null || CbxMetodosPago2.Text == null)
                return false;

            if (CbxMetodosPago2.Text.Trim() != "Transferencia")
                return false;

            if (string.IsNullOrEmpty(TB_CAORDSER.NumOrdserv))
                return false;

            string clave = (TB_CAORDSER.Cod_Sucursal ?? "") + "|" +
                           (TB_CAORDSER.NumOrdserv ?? "") + "|" +
                           (TB_CAORDSER.Revision ?? "");

            if (clave != _clavePromoSegurosMercantil)
            {
                try
                {
                    _promoSegurosMercantilOrden = _D_DetalleOrden.OrdenTieneProm259(
                        TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv);
                    _clavePromoSegurosMercantil = clave;
                }
                catch (Exception)
                {
                    //Si no se puede validar la promo, se deja el campo en modo normal.
                    return false;
                }
            }

            return _promoSegurosMercantilOrden;
        }

        /// <summary>
        /// Prefija la A en el campo N° Transferencia cuando el pago es
        /// Seguros Mercantil + Transferencia y deja el cursor despues de la A.
        /// </summary>
        private void ConfigurarCampoTransferenciaSeguros()
        {
            if (!EsTransferenciaSegurosMercantil())
            {
                txtTranferencia.MaxLength = 15;

                //Si quedo la A del modo Seguros Mercantil, se retira al cambiar
                //a otro metodo de pago (Transferencia Divisa si admite texto libre).
                if (txtTranferencia.Text == "A" && CbxMetodosPago2.Text.Trim() != "Transferencia Divisa")
                    txtTranferencia.Text = "";

                return;
            }

            txtTranferencia.MaxLength = 11;

            string textoActual = txtTranferencia.Text ?? "";
            string digitos = SoloDigitos(textoActual);
            if (digitos.Length > 10)
                digitos = digitos.Substring(0, 10);

            string valorNormalizado = "A" + digitos;

            if (textoActual != valorNormalizado)
                txtTranferencia.Text = valorNormalizado;

            //Cursor inmediatamente despues de la A cuando el campo esta vacio
            //o cuando se normalizo el valor; si el usuario hizo clic para editar
            //un valor existente, se respeta la posicion del cursor.
            if (textoActual != valorNormalizado || valorNormalizado.Length <= 1)
                txtTranferencia.SelectionStart = valorNormalizado.Length;
        }

        /// <summary>
        /// Valida que el numero de transferencia Seguros Mercantil tenga
        /// exactamente A + 10 digitos.
        /// </summary>
        private bool ValidarNroTransferenciaSeguros()
        {
            string valor = (txtTranferencia.Text ?? "").Trim();

            if (valor.StartsWith("A", StringComparison.OrdinalIgnoreCase))
                valor = valor.Substring(1);

            valor = "A" + SoloDigitos(valor);

            if (Regex.IsMatch(valor, @"^A\d{10}$"))
            {
                txtTranferencia.Text = valor;
                return true;
            }

            _FrmMensajes.co = 2;
            _FrmMensajes.avisomensaje("El número de transferencia de Seguros Mercantil debe tener el formato A seguido de 10 dígitos");
            _FrmMensajes.ShowDialog();
            return false;
        }

        private static string SoloDigitos(string valor)
        {
            if (string.IsNullOrEmpty(valor))
                return "";

            StringBuilder resultado = new StringBuilder(valor.Length);
            foreach (char caracter in valor)
            {
                if (char.IsDigit(caracter))
                    resultado.Append(caracter);
            }

            return resultado.ToString();
        }

        /// <summary>
        /// Normaliza el valor devuelto por la SP para imprimirlo:
        /// antepone la A y conserva los digitos guardados (ordenes antiguas).
        /// </summary>
        private static string NormalizarNroTransferenciaSeguros(string valor)
        {
            string digitos = SoloDigitos(valor);
            if (digitos.Length == 0)
                return "";

            return "A" + digitos;
        }

        /// <summary>
        /// Devuelve true si alguna linea del detalle de la orden tiene la promo indicada.
        /// Se recorren todas las lineas porque la orden puede traer mas de una promo.
        /// </summary>
        private bool OrdenTienePromo(string codPromo)
        {
            try
            {
                DataSet DtsDetalle_Orden_consulta = _D_DetalleOrden.OptenerDetalleOrdenCompleto(
                    TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, TB_CAORDSER.Revision, null);

                if (DtsDetalle_Orden_consulta == null || DtsDetalle_Orden_consulta.Tables.Count < 2)
                    return false;

                foreach (DataRow row in DtsDetalle_Orden_consulta.Tables[1].Rows)
                {
                    string cod = row["COD_Prom"]?.ToString()?.Trim() ?? "";
                    if (cod == codPromo)
                        return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                //Si no se pudo validar la promo, no se permite el pago
                mensaje = "Error al validar la promocion de la orden: " + ex.Message;
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(mensaje);
                _FrmMensajes.ShowDialog();
                return false;
            }
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        public void FormatoDgvBilletes()
        {
            try
            {

                //asignar Nombres a cada colucna 


                DgvBilletes.Columns["Cod_Billete"].HeaderText = "Código de billete";
                DgvBilletes.Columns["Monto_Bill"].HeaderText = "Monto de billete";
                DgvBilletes.Columns["Tipo"].HeaderText = "Tipo";


                //Ancho de columna

                DgvBilletes.Columns["Cod_Billete"].Width = 150;
                DgvBilletes.Columns["Monto_Bill"].Width = 250;


                //Bloquear Columna 
                DgvBilletes.Columns["Cod_Billete"].ReadOnly = true;
                DgvBilletes.Columns["Monto_Bill"].ReadOnly = true;


                //Posicion  
                DgvBilletes.Columns["Cod_Billete"].DisplayIndex = 0;
                DgvBilletes.Columns["Monto_Bill"].DisplayIndex = 1;
                DgvBilletes.Columns["Tipo"].DisplayIndex = 2;



                //Alineación

                DgvBilletes.Columns["Cod_Billete"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                DgvBilletes.Columns["Monto_Bill"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                //oculta columna de tipo
                DgvBilletes.Columns["Tipo"].Visible = false;




            }


            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }




        }







        public void EstructuraDgvBilletes()
        {//Le da estructura al grid y se agrega la columna del boton 

            try
            {
                DgvBilletes.Columns["Cod_Billete"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvBilletes.Columns["Monto_Bill"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvBilletes.Columns["Tipo"].SortMode = DataGridViewColumnSortMode.NotSortable;


                DataGridViewButtonColumn Btnclm = new DataGridViewButtonColumn();


                Btnclm.HeaderText = "Borrar";
                Btnclm.Name = "Eliminar";
                Btnclm.UseColumnTextForButtonValue = true;
                DgvBilletes.Columns.Add(Btnclm);

            }


            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Error: {0}", ex.Message), "Error inesperado");
            }
        }

        private void DgvBilletes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // cuando se pulsa el boton eliminar del grid se elmina la fila
            if (DgvBilletes.Columns[e.ColumnIndex].Name == "Eliminar")
            {


                DgvBilletes.Rows.Remove(DgvBilletes.CurrentRow);


            }
        }

        private void DgvBilletes_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            //Para colocar un icono en el boton del grid
            if (e.ColumnIndex >= 0 && this.DgvBilletes.Columns[e.ColumnIndex].Name == "Eliminar" && e.RowIndex >= 0)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);
                e.CellStyle.BackColor = Color.Red;
                DataGridViewButtonCell celBoton = this.DgvBilletes.Rows[e.RowIndex].Cells["Eliminar"] as DataGridViewButtonCell;
                Icon iconAtomico;

                if (ModoClaro == false)
                {
                    iconAtomico = new Icon(Environment.CurrentDirectory + @"\\Eliminar_Billete2.ico");
                }
                else
                {
                    iconAtomico = new Icon(Environment.CurrentDirectory + @"\\Eliminar_Billete.ico");
                }

                e.Graphics.DrawIcon(iconAtomico, e.CellBounds.Left + 0, e.CellBounds.Top + 3);

                //Le da tamano al icono
                this.DgvBilletes.Rows[e.RowIndex].Height = iconAtomico.Height + 0;
                this.DgvBilletes.Columns[e.ColumnIndex].Width = iconAtomico.Width + 2;

                e.Handled = true;

            }
        }

        private void CbxBillete_SelectionChangeCommitted(object sender, EventArgs e)
        {
            string Moneda = "";

            if (CbxMoneda.Text == "Dólares")
            {

                Moneda = "DÓLAR";
            }
            if (CbxMoneda.Text == "Euros")
            {
                Moneda = "EURO";

            }
            // Cada vez que cambie la seleccion del combobobox se ejecuta esta funcion para insertar en el grid
            // Se consulta si existe el billete
            if (TxtCodBillete.Text.Replace(" ","")== "" | TxtCodBillete.Text.Replace(" ", "")== null)
            {
                return;
            }
            if (_D_DetalleOrden.ConsultarBilletes(TB_CAORDSER.NumOrdserv, TxtCodBillete.Text, Moneda) == "HABILITADO")
            {
                // Si no existe entonces se encuentra habilitado para insertar

                CargarDgvBilletes(CbxBillete.Text, TxtCodBillete.Text, Moneda);
                TxtCodBillete.Text = "";
                CbxBillete.SelectedIndex = -1;
            }

            else
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("El billete se encuentra duplicado");
                _FrmMensajes.ShowDialog();

            }




        }



        public void CargarDgvBilletes(string MontoBillete, string CodBillete, string TipoMoneda)
        {
            LimpiarDgvBilletes();
            DgvBilletes.DataSource = Dt_Billetes;
            FormatoDgvBilletes();
            EstructuraDgvBilletes();

            _L_Facturacion.GuardarBilletesGrid(Dt_Billetes, CodBillete, MontoBillete, TipoMoneda);

        }


        public void LimpiarDgvBilletes()
        {
            DgvBilletes.DataSource = "";
            DgvBilletes.DataMember = "";


            var dataGridViewColumn2 = DgvBilletes.Columns["Eliminar"];
            if (dataGridViewColumn2 != null && dataGridViewColumn2.Visible)

            {

                DgvBilletes.Columns.RemoveAt(DgvBilletes.Columns.Count - 1);
            }

        }

        public void LimpiarCamposBill()
        {
            TxtCodBillete.Text = " ";
            CbxBillete.SelectedIndex = -1;

        }

        private void btnPrincipal_CheckedChanged(object sender, EventArgs e)
        {
            tabControl.SelectTab(0);

            //KEDWIN
            FrmListaOrdenes.kedInstancia.BtnCancelar.Visible = true;
        }
        private void btnExamen_CheckedChanged(object sender, EventArgs e)
        {
            tabControl.SelectTab(1);

            //KEDWIN
            FrmListaOrdenes.kedInstancia.BtnCancelar.Visible = false;


            DgvFormula.ClearSelection();
            DgvObservaMon.ClearSelection();
            DgvMontura.ClearSelection();
            DgvArticulo.ClearSelection();
            DgvObservaconExamen.ClearSelection();
            DgvColoracion.ClearSelection();
            DgvMedidasMontura.ClearSelection();
            DgvMimesys.ClearSelection();
            DgvTotales.ClearSelection();
        }

        private void btnDetalleOrden_CheckedChanged(object sender, EventArgs e)
        {
            tabControl.SelectTab(2);

            //KEDWIN
            FrmListaOrdenes.kedInstancia.BtnCancelar.Visible = false;


            DgvFormula.ClearSelection();
            DgvObservaMon.ClearSelection();
            DgvMontura.ClearSelection();
            DgvArticulo.ClearSelection();
            DgvObservaconExamen.ClearSelection();
            DgvColoracion.ClearSelection();
            DgvMedidasMontura.ClearSelection();
            DgvMimesys.ClearSelection();
            DgvTotales.ClearSelection();

            // Poner la fila de subTotal verde 
            System.Drawing.Color color = System.Drawing.ColorTranslator.FromHtml("#07a79b");
            foreach (DataGridViewRow row in DgvTotales.Rows)
            {
                if (row.Cells["ReciboPago"].Value.ToString() == "SubTotal")
                {

                    row.DefaultCellStyle.BackColor = color;
                    row.DefaultCellStyle.ForeColor = System.Drawing.Color.White;

                }

                row.Height = 25;
            }

        }

        private void FormatoExamen()
        {
            try
            {

                //Centrar todas las colucnas 
                DgvFormula.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                DgvFormula.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

                if (TxtTrabajo.Text == "CONVENCIONAL")
                {
                    //asignar Nombres a cada colucna 
                    DgvFormula.Columns["Nombre"].HeaderText = "";
                    DgvFormula.Columns["Esfera"].HeaderText = "Esfera";
                    DgvFormula.Columns["Cilindro"].HeaderText = "Cilindro";
                    DgvFormula.Columns["Eje"].HeaderText = "Eje";
                    DgvFormula.Columns["ADD"].HeaderText = "ADD";
                    DgvFormula.Columns["Lejos"].HeaderText = "Lejos";
                    DgvFormula.Columns["Cerca"].HeaderText = "Cerca";
                    DgvFormula.Columns["Altura"].HeaderText = "Altura";
                    DgvFormula.Columns["Vision"].HeaderText = "Visión";

                    //Ancho de columna
                    DgvFormula.Columns["Nombre"].Width = 155;
                    DgvFormula.Columns["Esfera"].Width = 110;
                    DgvFormula.Columns["Cilindro"].Width = 110;
                    DgvFormula.Columns["Eje"].Width = 110;
                    DgvFormula.Columns["ADD"].Width = 110;
                    DgvFormula.Columns["Lejos"].Width = 110;
                    DgvFormula.Columns["Cerca"].Width = 110;
                    DgvFormula.Columns["Altura"].Width = 110;
                    DgvFormula.Columns["Vision"].Width = 127;


                    DgvFormula.Columns["Nombre"].ReadOnly = true;
                    DgvFormula.Columns["Esfera"].ReadOnly = true;
                    DgvFormula.Columns["Cilindro"].ReadOnly = true;
                    DgvFormula.Columns["Eje"].ReadOnly = true;
                    DgvFormula.Columns["ADD"].ReadOnly = true;
                    DgvFormula.Columns["Lejos"].ReadOnly = true;
                    DgvFormula.Columns["Cerca"].ReadOnly = true;
                    DgvFormula.Columns["Altura"].ReadOnly = true;
                    DgvFormula.Columns["Vision"].ReadOnly = true;

                    DgvFormula.Columns["Nombre"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["Esfera"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["Cilindro"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["Eje"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["ADD"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["Lejos"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["Cerca"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["Altura"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["Vision"].SortMode = DataGridViewColumnSortMode.NotSortable;

                    //quitar seleccion por defecto de datagrid
                    DgvFormula.ClearSelection();

                }

                if (TxtTrabajo.Text == "CONTACTO")
                {

                    //asignar Nombres a cada colucna 
                    DgvFormula.Columns["Nombre"].HeaderText = "";
                    DgvFormula.Columns["CurvaBase"].HeaderText = "Curva Base";
                    DgvFormula.Columns["Diametro"].HeaderText = "Diametro";
                    DgvFormula.Columns["Esfera"].HeaderText = "Esfera";
                    DgvFormula.Columns["Cilindro"].HeaderText = "Cilindro";
                    DgvFormula.Columns["Eje"].HeaderText = "Eje";
                    DgvFormula.Columns["ADD"].HeaderText = "ADD";
                    DgvFormula.Columns["Color"].HeaderText = "Color";

                    //Ancho de columna
                    DgvFormula.Columns["Nombre"].Width = 170;
                    DgvFormula.Columns["CurvaBase"].Width = 130;
                    DgvFormula.Columns["Diametro"].Width = 130;
                    DgvFormula.Columns["Esfera"].Width = 130;
                    DgvFormula.Columns["Cilindro"].Width = 130;
                    DgvFormula.Columns["Eje"].Width = 120;
                    DgvFormula.Columns["ADD"].Width = 120;
                    DgvFormula.Columns["Color"].Width = 120;

                    DgvFormula.Columns["Nombre"].ReadOnly = true;
                    DgvFormula.Columns["CurvaBase"].ReadOnly = true;
                    DgvFormula.Columns["Diametro"].ReadOnly = true;
                    DgvFormula.Columns["Esfera"].ReadOnly = true;
                    DgvFormula.Columns["Cilindro"].ReadOnly = true;
                    DgvFormula.Columns["Eje"].ReadOnly = true;
                    DgvFormula.Columns["ADD"].ReadOnly = true;
                    DgvFormula.Columns["Color"].ReadOnly = true;

                    DgvFormula.Columns["Nombre"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["CurvaBase"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["Diametro"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["Esfera"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["Cilindro"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["Eje"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["ADD"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DgvFormula.Columns["Color"].SortMode = DataGridViewColumnSortMode.NotSortable;
                    //quitar seleccion por defecto de datagrid
                    DgvFormula.ClearSelection();
                }

            }


            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }

        }

        private void FormatoMimessy()
        {
            try
            {

                //Centrar todas las colucnas 
                DgvMimesys.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                //asignar Nombres a cada colucna 
                DgvMimesys.Columns["Codigo_Mimesys"].HeaderText = "Código de Mimesys";

                DgvMimesys.Columns["Codigo_Mimesys"].Width = 500;

                DgvMimesys.Columns["Codigo_Mimesys"].ReadOnly = true;

                //Para ocultar los encabezados de columna
                DgvMimesys.ColumnHeadersVisible = false;

                DgvMimesys.Columns["Codigo_Mimesys"].SortMode = DataGridViewColumnSortMode.NotSortable;
                //quitar seleccion por defecto de datagrid
                DgvMimesys.ClearSelection();

            }

            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }

        }

        private void FormatoMontura()
        {
            try
            {
                //Centrar todas las colucnas 
                DgvMedidasMontura.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                //asignar Nombres a cada colucna 
                DgvMedidasMontura.Columns["Horizontal"].HeaderText = "Horizontal";
                DgvMedidasMontura.Columns["Vertical"].HeaderText = "Vertical";
                DgvMedidasMontura.Columns["Maxima"].HeaderText = "Máxima";
                DgvMedidasMontura.Columns["DEL"].HeaderText = "Puente";
                DgvMedidasMontura.Columns["DV"].HeaderText = "DV";
                DgvMedidasMontura.Columns["AP"].HeaderText = "AP";
                DgvMedidasMontura.Columns["AF"].HeaderText = "AF";
                DgvMedidasMontura.Columns["DDL"].HeaderText = "DDL";

                //Ancho de columna
                DgvMedidasMontura.Columns["Horizontal"].Width = 130;
                DgvMedidasMontura.Columns["Vertical"].Width = 130;
                DgvMedidasMontura.Columns["Maxima"].Width = 130;
                DgvMedidasMontura.Columns["DEL"].Width = 130;
                DgvMedidasMontura.Columns["DV"].Width = 130;
                DgvMedidasMontura.Columns["AP"].Width = 130;
                DgvMedidasMontura.Columns["AF"].Width = 130;
                DgvMedidasMontura.Columns["DDL"].Width = 140;

                DgvMedidasMontura.Columns["Horizontal"].ReadOnly = true;
                DgvMedidasMontura.Columns["Vertical"].ReadOnly = true;
                DgvMedidasMontura.Columns["Maxima"].ReadOnly = true;
                DgvMedidasMontura.Columns["DEL"].ReadOnly = true;
                DgvMedidasMontura.Columns["DV"].ReadOnly = true;
                DgvMedidasMontura.Columns["AP"].ReadOnly = true;
                DgvMedidasMontura.Columns["AF"].ReadOnly = true;
                DgvMedidasMontura.Columns["DDL"].ReadOnly = true;

                DgvMedidasMontura.Columns["Horizontal"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvMedidasMontura.Columns["Vertical"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvMedidasMontura.Columns["Maxima"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvMedidasMontura.Columns["DEL"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvMedidasMontura.Columns["DV"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvMedidasMontura.Columns["AP"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvMedidasMontura.Columns["AF"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvMedidasMontura.Columns["DDL"].SortMode = DataGridViewColumnSortMode.NotSortable;
                //quitar seleccion por defecto de datagrid
                DgvMedidasMontura.ClearSelection();

            }


            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }

        }

        private void FormatoColora()
        {
            try
            {
                // Establecer estilo para encabezados de columna
                DgvColoracion.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // Establecer estilo para todas las celdas
                DataGridViewCellStyle centerStyle = new DataGridViewCellStyle();
                centerStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                centerStyle.Font = new Font("Century Gothic", 8.25F);

                DgvColoracion.DefaultCellStyle = centerStyle;
                DgvColoracion.RowTemplate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // Aplicar a cada columna individualmente
                foreach (DataGridViewColumn column in DgvColoracion.Columns)
                {
                    column.DefaultCellStyle = centerStyle;
                    column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                //asignar Nombres a cada colucna 
                DgvColoracion.Columns["Codigo"].HeaderText = "Código";
                DgvColoracion.Columns["Descripcion"].HeaderText = "Descripción";
                DgvColoracion.Columns["Porcentaje_material"].HeaderText = "Porcentaje Material";

                //Ancho de columna
                DgvColoracion.Columns["Codigo"].Width = 170;
                DgvColoracion.Columns["Descripcion"].Width = 170;
                DgvColoracion.Columns["Porcentaje_material"].Width = 175;

                DgvColoracion.Columns["Codigo"].ReadOnly = true;
                DgvColoracion.Columns["Descripcion"].ReadOnly = true;
                DgvColoracion.Columns["Porcentaje_material"].ReadOnly = true; 

                DgvColoracion.Columns["Codigo"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvColoracion.Columns["Descripcion"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvColoracion.Columns["Porcentaje_material"].SortMode = DataGridViewColumnSortMode.NotSortable;
                //quitar seleccion por defecto de datagrid
                DgvColoracion.ClearSelection();

            }


            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }

        }

        private void FormatoObservacionExamen()
        {
            try
            {

                //Centrar todas las colucnas 
                DgvObservaconExamen.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                //asignar Nombres a cada colucna 
                DgvObservaconExamen.Columns["Observacion"].HeaderText = "Observación";

                DgvObservaconExamen.Columns["Observacion"].Width = 1050;

                DgvObservaconExamen.Columns["Observacion"].ReadOnly = true;

                //Para ocultar los encabezados de columna
                DgvObservaconExamen.ColumnHeadersVisible = false;
                //quitar seleccion por defecto de datagrid
                DgvObservaconExamen.ClearSelection();

            }

            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }

        }

        private void LLenar_Datos_Convencional()
        {
            try
            {
                bool resultado = _L_Facturacion.Cargar_Examen_Coloracion_Montura(DgvFormula, DgvMedidasMontura, DgvColoracion, DgvMimesys, DgvObservaconExamen, TxtTrabajo, TxtLabo, TxtServ, TxtFecOfre, TxtOptome, TxtNunExa, TxtFechaExa);
                if (resultado == true)

                {
                    if (TxtTrabajo.Text == "CONVENCIONAL")
                    {
                        FormatoExamen();
                        FormatoMontura();
                        FormatoColora();
                        FormatoObservacionExamen();
                        FormatoMimessy();

                        label64.Visible = true;
                        DgvMedidasMontura.Visible = true;
                        label65.Visible = true;
                        DgvColoracion.Visible = true;
                        label66.Visible = true;
                        DgvMimesys.Visible = true;

                        label70.Location = new Point(-4, 375);
                        label70.Size = (Size)new Point(1054, 21);
                        DgvObservaconExamen.Location = new Point(-8, 403);
                        DgvObservaconExamen.Size = (Size)new Point(1061, 19);
                        btnExamen.Enabled = true;

                    }

                    if (TxtTrabajo.Text == "CONTACTO")
                    {
                        FormatoExamen();
                        FormatoObservacionExamen();
                        label64.Visible = false;
                        DgvMedidasMontura.Visible = false;
                        label65.Visible = false;
                        DgvColoracion.Visible = false;
                        label66.Visible = false;
                        DgvMimesys.Visible = false;
                        label70.Location = new Point(-4, 235);
                        label70.Size = (Size)new Point(1061, 28);

                        DgvObservaconExamen.Location = new Point(3, 266);
                        DgvObservaconExamen.Size = (Size)new Point(1061, 19);
                        btnExamen.Enabled = true;

                    }
                }
            }
            catch (Exception ex)
            {
                string error = (string.Format("Error: {0}", ex.Message) + ", Error inesperado");
            }
        }

        private void FormatoArticulo()
        {
            try
            {

                //Centrar todas las colucnas 
                DgvArticulo.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                DgvArticulo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

                //asignar Nombres a cada colucna 
                DgvArticulo.Columns["Codigo_Articulo"].HeaderText = "Código";
                DgvArticulo.Columns["Cod_Laboratorio"].HeaderText = "Cód. Laboratorio ";
                DgvArticulo.Columns["Descripcion"].HeaderText = "Descripción";
                DgvArticulo.Columns["Cantidad"].HeaderText = "Cantidad";
                DgvArticulo.Columns["Precio"].HeaderText = "Precio";
                DgvArticulo.Columns["Descuento"].HeaderText = "% Descuento";
                DgvArticulo.Columns["Total"].HeaderText = "Total";
                DgvArticulo.Columns["Impuesto"].HeaderText = "% Impuesto";
                DgvArticulo.Columns["Ojo"].HeaderText = "Ojo";

                if (TxtTrabajo.Text.Replace(" ", "") == "CONTACTO")
                {
                    //Ancho de columna
                    DgvArticulo.Columns["Codigo_Articulo"].Width = 80;
                    DgvArticulo.Columns["Cod_Laboratorio"].Width = 120;
                    DgvArticulo.Columns["Descripcion"].Width = 320;
                    DgvArticulo.Columns["Cantidad"].Width = 80;
                    DgvArticulo.Columns["Precio"].Width = 80;
                    DgvArticulo.Columns["Descuento"].Width = 80;
                    DgvArticulo.Columns["Total"].Width = 150;
                    DgvArticulo.Columns["Impuesto"].Width = 80;
                    DgvArticulo.Columns["Ojo"].Width = 60;
                    DgvArticulo.Columns["Cod_Laboratorio"].Visible = true;
                }
                else
                {
                    //Ancho de columna
                    DgvArticulo.Columns["Codigo_Articulo"].Width = 80;
                    DgvArticulo.Columns["Descripcion"].Width = 320;
                    DgvArticulo.Columns["Cantidad"].Width = 100;
                    DgvArticulo.Columns["Precio"].Width = 100;
                    DgvArticulo.Columns["Descuento"].Width = 100;
                    DgvArticulo.Columns["Total"].Width = 170;
                    DgvArticulo.Columns["Impuesto"].Width = 100;
                    DgvArticulo.Columns["Ojo"].Width = 90;
                    DgvArticulo.Columns["Cod_Laboratorio"].Visible = false;
                }

                DgvArticulo.Columns["Codigo_Articulo"].ReadOnly = true;
                DgvArticulo.Columns["Descripcion"].ReadOnly = true;
                DgvArticulo.Columns["Cantidad"].ReadOnly = true;
                DgvArticulo.Columns["Precio"].ReadOnly = true;
                DgvArticulo.Columns["Descuento"].ReadOnly = true;
                DgvArticulo.Columns["Total"].ReadOnly = true;
                DgvArticulo.Columns["Impuesto"].ReadOnly = true;
                DgvArticulo.Columns["Ojo"].ReadOnly = true;
                DgvArticulo.Columns["Cod_Laboratorio"].ReadOnly = true;

                DgvArticulo.Columns["Codigo_Articulo"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvArticulo.Columns["Cod_Laboratorio"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvArticulo.Columns["Descripcion"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvArticulo.Columns["Cantidad"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvArticulo.Columns["Precio"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvArticulo.Columns["Descuento"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvArticulo.Columns["Total"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvArticulo.Columns["Impuesto"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvArticulo.Columns["Ojo"].SortMode = DataGridViewColumnSortMode.NotSortable;

                //quitar seleccion por defecto de datagrid
                DgvArticulo.ClearSelection();


            }


            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }

        }

        private void FormatoMedidasMonturas()
        {
            try
            {

                //Centrar todas las colucnas 
                DgvMontura.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                //asignar Nombres a cada colucna 
                DgvMontura.Columns["Horizontal"].HeaderText = "Horizontal";
                DgvMontura.Columns["Vertical"].HeaderText = "Vertical";
                DgvMontura.Columns["Maxima"].HeaderText = "Máxima";
                DgvMontura.Columns["Puente"].HeaderText = "Puente";


                //Ancho de columna
                DgvMontura.Columns["Horizontal"].Width = 175;
                DgvMontura.Columns["Vertical"].Width = 175;
                DgvMontura.Columns["Maxima"].Width = 175;
                DgvMontura.Columns["Puente"].Width = 175;


                DgvMontura.Columns["Horizontal"].ReadOnly = true;
                DgvMontura.Columns["Vertical"].ReadOnly = true;
                DgvMontura.Columns["Maxima"].ReadOnly = true;
                DgvMontura.Columns["Puente"].ReadOnly = true;

                DgvMontura.Columns["Horizontal"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvMontura.Columns["Vertical"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvMontura.Columns["Maxima"].SortMode = DataGridViewColumnSortMode.NotSortable;
                DgvMontura.Columns["Puente"].SortMode = DataGridViewColumnSortMode.NotSortable;

                //quitar seleccion por defecto de datagrid
                DgvMontura.ClearSelection();

            }


            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }

        }

        private void FormatoCalculo()
        {
            try
            {
                System.Drawing.Color color = System.Drawing.ColorTranslator.FromHtml("#07a79b");

                // Poner la fila de subTotal verde 
                foreach (DataGridViewRow row in DgvTotales.Rows)
                {
                    if (row.Cells["ReciboPago"].Value.ToString() == "SubTotal")
                    {

                        row.DefaultCellStyle.BackColor = color;
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.White;

                    }
                    row.Height = 25;
                }

                DgvTotales.ClearSelection();
                DgvTotales.AutoResizeRows(DataGridViewAutoSizeRowsMode.DisplayedCells);

                //Centrar todas las colucnas 
                DgvTotales.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                //asignar Nombres a cada colucna 
                DgvTotales.Columns["ReciboPago"].HeaderText = "";
                DgvTotales.Columns["Monto"].HeaderText = "Monto";


                DgvTotales.Columns["ReciboPago"].Width = 185;
                DgvTotales.Columns["Monto"].Width = 185;

                //DgvTotales.Rows[0].Height = 30;
                //DgvTotales.Rows[1].Height = 30;
                //DgvTotales.Rows[2].Height = 30;
                //DgvTotales.Rows[3].Height = 30;
                //DgvTotales.Rows[4].Height = 30;


                DgvTotales.Columns["ReciboPago"].ReadOnly = true;
                DgvTotales.Columns["Monto"].ReadOnly = true;

                //Para ocultar los encabezados de columna
                DgvTotales.ColumnHeadersVisible = false;

            }


            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }

        }

        private void FormatoObserva()
        {
            try
            {

                //Centrar todas las colucnas 
                DgvObservaMon.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                //asignar Nombres a cada colucna 
                DgvObservaMon.Columns["Observacion"].HeaderText = "Observación";

                DgvObservaMon.Columns["Observacion"].Width = 700;

                DgvObservaMon.Columns["Observacion"].ReadOnly = true;

                //Para ocultar los encabezados de columna
                DgvObservaMon.ColumnHeadersVisible = false;

                //Para ocultar los encabezados de columna
                DgvObservaMon.ColumnHeadersVisible = false;
                //quitar seleccion por defecto de datagrid
                DgvObservaMon.ClearSelection();

            }

            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }

        }

        private void LLenar_Datos_Orden()
        {
            try
            {
                bool resultado = _L_Facturacion.Cargar_Detalle_Orden_Parte1(DgvArticulo, DgvMontura, DgvTotales, DgvObservaMon, txtMontura_quorun, txtPromocion, txtMontura_propia, txtCristales_propio, TxtEmpresa, lbPromocion);
                if (resultado == true)
                {
                    FormatoArticulo();
                    FormatoMedidasMonturas();
                    FormatoCalculo();
                    FormatoObserva();


                    btnDetalleOrden.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                string error = (string.Format("Error: {0}", ex.Message) + ", Error inesperado");
            }
        }

        private bool ValidarPagosIva(System.Windows.Forms.DataGridView Dt_Abono)
        {
            bool IVA = false;
            foreach (DataGridViewRow row in Dt_Abono.Rows)
            {
                string Codigo = row.Cells["CodPago"].Value.ToString();
                if (Codigo == "013" | Codigo == "027")
                {
                    IVA = true;
                    Medio_Pago = row.Cells["TipoPago"].Value.ToString();
                }

            }
            return IVA;
        }

        private void LLenar_Datos_PagoMovil()
        {
            try
            {
                //Nacionalidad
                _L_Facturacion.ComboboxNacionalidad(CbxNacionalidadPagoMovil);

                //Prefijos de Celular
                _L_Facturacion.ComboboxPrefijosCelular(CbxCelularPagoMovil);


                // llenar Bancos
                _L_Facturacion.LLenarComboboxBancos(CbxBancoPagoMovil, false, "PM");


                TxtCedulaPagoMovil.Text = txtCedula.Text.Substring(2, txtCedula.Text.Length - 2);
                if  (_L_Facturacion.TlfCliente != "")
                {
                    TxtCedularPagoMovil.Text = _L_Facturacion.TlfCliente.Substring(7, _L_Facturacion.TlfCliente.Length - 7);
                }
                TxtMontoPagoMovil.Text = TxtVuelto.Text;
                CbxNacionalidadPagoMovil.Enabled = true;
                CbxCelularPagoMovil.Enabled = true;
                String d = "";
                if (_L_Facturacion.TlfCliente != "")
                {
                    d = _L_Facturacion.TlfCliente.Substring(0, _L_Facturacion.TlfCliente.Length - 11);
                }
               

                //Recorrer el combobox  Prefijos
                for (int i = 0; i <= CbxCelularPagoMovil.Items.Count; i++)
                {

                    if (i == 6)
                    {
                        CbxCelularPagoMovil.SelectedIndex = 0;
                        TxtCedularPagoMovil.Text = "";
                        break;
                    }


                    if (d != CbxCelularPagoMovil.Text)
                    {
                        CbxCelularPagoMovil.SelectedIndex = i;
                    }
                    else
                    {
                        break;
                    }

                }

                //Recorrer el combobox  Nacionalidad 
                // Recorrer el ComboBox Nacionalidad para encontrar coincidencia con la cédula
                if (!string.IsNullOrEmpty(txtCedula.Text))
                {
                    char inicialCedula = txtCedula.Text.Trim().ToUpper()[0]; // Obtener primer carácter de la cédula

                    for (int i = 0; i < CbxNacionalidadPagoMovil.Items.Count; i++)
                    {
                        // Obtener el texto del ítem actual (ej: "Venezolano" o "Extranjero")
                        string textoItem = CbxNacionalidadPagoMovil.GetItemText(CbxNacionalidadPagoMovil.Items[i]);

                        if (!string.IsNullOrEmpty(textoItem) &&
                            textoItem.Trim().ToUpper()[0] == inicialCedula)
                        {
                            CbxNacionalidadPagoMovil.SelectedIndex = i;
                            break; // Salir del bucle al encontrar la primera coincidencia
                        }
                    }
                }

                CbxNacionalidadPagoMovil.Text = txtCedula.Text.Substring(1,1);


            }
            catch (Exception ex)
            {
                string error = (string.Format("Error: {0}", ex.Message) + ", Error inesperado");
            }
        }

        private void TxtVuelto_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void TxtMontoPagoMovil_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                TxtMontoPagoMovil.Text = "";
            }
        }

        private void TxtRecibidoREF_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 8)
            {
                e.Handled = false;
                return;
            }


            bool IsDec = false;
            int nroDec = 0;

            for (int i = 0; i < TxtRecibidoREF.Text.Length; i++)
            {
                if (TxtRecibidoREF.Text[i] == ',')

                    IsDec = true;

                if (IsDec && nroDec++ >= 2)
                {
                    e.Handled = true;
                    return;
                }
            }


            if (e.KeyChar >= 44 && e.KeyChar <= 57)
                e.Handled = false;
            else if (e.KeyChar == 46)
                e.Handled = (IsDec) ? true : false;
            else
                e.Handled = true;


            //para que solo acepte numeros y una sola coma
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }

            if (e.KeyChar == ',' && (sender as TextBox).Text.IndexOf(',') > -1)
            {
                e.Handled = true;
            }


            if (TxtRecibidoREF.Text.Contains("") && e.KeyChar == 44)
            {
                //separamos por punto
                string[] parts = TxtRecibidoREF.Text.Split(',');
                //si el primer elemento está vacío, significa que no se escribió nada antes de, entonces, añadimos el cero al textbox.
                if (parts[0].Length <= 0)
                {
                    TxtRecibidoREF.Text = "0" + TxtRecibidoREF.Text;
                    //UPDATE: colocamos el cursor al final del texto
                    TxtRecibidoREF.SelectionStart = TxtRecibidoREF.Text.Length;
                }
            }

            if ((int)e.KeyChar == (int)Keys.Enter)
            {
                if (TxtRecibidoREF.Text != "")
                {
                    if (Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text)) >= Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)))
                    {
                        if (CbxMoneda.SelectedIndex.ToString() == "1")
                        {
                            TxtVuelto.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)), 2));
                            //TxtMontoPagoMovil.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round(Convert.ToDouble(TB_TASA_Euro.Tasa) * ((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text))), 2));
                            Double OtrosAbonos = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));
                            string saldo_bolivares = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")))), 2));
                            //fact solo con divisa o haciendo un pago sin cambiar el monto
                            //if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text))
                            //{
                            //    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - (Convert.ToDouble(TxtSaldoOrd.Text) + Convert.ToDouble(txtIGTF.Text)), 2));
                            //}
                            //else
                            //{
                            if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text) || OtrosAbonos > 0)
                            {
                                TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(saldo_bolivares) - OtrosAbonos) + Convert.ToDouble(txtIGTF.Text)), 2));
                            }
                            else
                            {
                                TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(txtRef.Text)) * Convert.ToDouble(txtTasaFact.Text)), 2));
                            }
                        }
                        else
                        {
                            TxtVuelto.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)), 2));
                            //TxtMontoPagoMovil.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round(Convert.ToDouble(TB_TASA_Dolar.Tasa) * ((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text))), 2));
                            //TxtMontoPagoMovil.Text = String.Format(CultureInfo.InvariantCulture, "{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - (Convert.ToDouble(TxtSaldoOrd_2.Text) + Convert.ToDouble(txtIGTF.Text)),2));
                            
                            //double BsRestaCambio = 0.00;
                            //BsRestaCambio = Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos));
                           
                            Double OtrosAbonos = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));
                            string saldo_bolivares = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")))), 2));
                            //fact solo con divisa o haciendo un pago sin cambiar el monto
                            //if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text))
                            //{
                            //    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - (Convert.ToDouble(TxtSaldoOrd.Text) + Convert.ToDouble(txtIGTF.Text)), 2));
                            //}
                            //else
                            //{
                                if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text) || OtrosAbonos > 0)
                                {
                                    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(saldo_bolivares) - OtrosAbonos) + Convert.ToDouble(txtIGTF.Text)), 2));
                                }
                                else
                                {
                                    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(txtRef.Text)) * Convert.ToDouble(txtTasaFact.Text)), 2));
                                }
                            //}
                        }
                    }

                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("El monto recibido REF debe ser mayor al total en divisa");
                        _FrmMensajes.ShowDialog();
                        TxtRecibidoREF.Text = "";
                        TxtRecibidoREF.Focus();
                    }
                }
            }
        }

        private void TxtRecibidoREF_Click(object sender, EventArgs e)
        {
            TxtRecibidoREF.Text = "";
        }

        private void TxtRecibidoREF_Validating(object sender, CancelEventArgs e)
        {
            if (TxtRecibidoREF.Text != "")
            {

                if (Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text)) >= Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)))
                {

                    if (CbxMoneda.SelectedIndex.ToString() == "1")
                    {
                        TxtVuelto.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)), 2));
                        //TxtMontoPagoMovil.Text = String.Format(CultureInfo.InvariantCulture, "{0:#,0.00}", Math.Round(Convert.ToDouble(TB_TASA_Euro.Tasa) * ((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text))), 2));
                        Double OtrosAbonos = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));
                        string saldo_bolivares = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")))), 2));
                        //fact solo con divisa o haciendo un pago sin cambiar el monto
                        //if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text))
                        //{
                        //    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - (Convert.ToDouble(TxtSaldoOrd.Text) + Convert.ToDouble(txtIGTF.Text)), 2));
                        //}
                        //else
                        //{
                        if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text) || OtrosAbonos > 0)
                        {
                            TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(saldo_bolivares) - OtrosAbonos) + Convert.ToDouble(txtIGTF.Text)), 2));
                        }
                        else
                        {
                            TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(txtRef.Text)) * Convert.ToDouble(txtTasaFact.Text)), 2));
                        }
                    }
                    else
                    {
                        TxtVuelto.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text)), 2));
                        //TxtMontoPagoMovil.Text = String.Format(CultureInfo.InvariantCulture, "{0:#,0.00}", Math.Round(Convert.ToDouble(TB_TASA_Dolar.Tasa) * ((Convert.ToDouble(TxtRecibidoREF.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtRecibidoREF.Text))) - Convert.ToDouble(txtRef.Text == "" ? (Double)0.00 : Convert.ToDouble(txtRef.Text))), 2));
                        Double OtrosAbonos = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));
                        string saldo_bolivares = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")))), 2));
                        //fact solo con divisa o haciendo un pago sin cambiar el monto
                        //if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text))
                        //{
                        //    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - (Convert.ToDouble(TxtSaldoOrd.Text) + Convert.ToDouble(txtIGTF.Text)), 2));
                        //}
                        //else
                        //{
                        if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text) || OtrosAbonos > 0)
                        {
                            TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(saldo_bolivares) - OtrosAbonos) + Convert.ToDouble(txtIGTF.Text)), 2));
                        }
                        else
                        {
                            TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(txtRef.Text)) * Convert.ToDouble(txtTasaFact.Text)), 2));
                        }

                    }

                }
                else
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("El monto recibido REF debe ser mayor al total en divisa");
                    _FrmMensajes.ShowDialog();
                    TxtRecibidoREF.Text = "";
                    TxtRecibidoREF.Focus();
                }

            }
        }

        private void TxtMontoPagoMovil_Validating(object sender, CancelEventArgs e)
        {
            if (TxtMontoPagoMovil.Text == "")
            {
                TxtMontoPagoMovil.Text = "0,00";
            }
            else
            {
                //TxtMontoPagoMovil.Text = String.Format(CultureInfo.InvariantCulture, "{0:0.00}", TxtMontoPagoMovil.Text).Replace(".", ",");
                Double OtrosAbonos = Convert.ToDouble(_L_Facturacion.TotalizarAbono(DgvAbonos));
                string saldo_bolivares = Convert.ToString(Math.Round((double)((Convert.ToDouble(TxtSaldoOrd.Text.Replace(".", "")))), 2));
                //fact solo con divisa o haciendo un pago sin cambiar el monto
                //if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text))
                //{
                //    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - (Convert.ToDouble(TxtSaldoOrd.Text) + Convert.ToDouble(txtIGTF.Text)), 2));
                //}
                //else
                //{
                if (Convert.ToDouble(txtRef.Text) >= Convert.ToDouble(TxtSaldoRef_2.Text) || OtrosAbonos > 0)
                {
                    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(saldo_bolivares) - OtrosAbonos) + Convert.ToDouble(txtIGTF.Text)), 2));
                }
                else
                {
                    TxtMontoPagoMovil.Text = string.Format("{0:#,0.00}", Math.Round((Convert.ToDouble(TxtRecibidoREF.Text) * Convert.ToDouble(txtTasaFact.Text)) - ((Convert.ToDouble(txtRef.Text)) * Convert.ToDouble(txtTasaFact.Text)), 2));
                }
            }


            if (Convert.ToDouble(TxtMontoPagoMovil.Text == "" ? (Double)0.00 : Convert.ToDouble(TxtMontoPagoMovil.Text)) > Math.Round(20 * Convert.ToDouble(TB_TASA_Dolar.Tasa), 2))
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(" El limite de pagos móvil es de 20$, Verifique");
                _FrmMensajes.ShowDialog();
                txtRef.Text = "";
                txtRef.Focus();
            }


        }

        private void BolivaresConveridos(Double Bolivares, System.Windows.Forms.TextBox BolivaresDeseados)
        {
            try
            {
            BolivaresDeseados.Text= String.Format(CultureInfo.InvariantCulture, "{0:0.00}",Bolivares).Replace(".", ",");
            BolivaresDeseados.Text = String.Format("{0:#,0.00}", Bolivares);

            }
            catch (Exception ex)
            {
                string error = (string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.avisomensaje(error);
                _FrmMensajes.ShowDialog();

            }

        }

        private void txtMonto2Bs_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMonto2Bs.Text) && txtMonto2Bs.Text == "") txtMonto2Bs.Text = "0,00";
            else
            {
                txtMonto2Bs.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(txtMonto2Bs.Text));
            }
        }

        private void txtMontoBs_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMontoBs.Text) && txtMontoBs.Text == "") txtMontoBs.Text = "0,00";
            else
            {
                txtMontoBs.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(txtMontoBs.Text));
            }
        }

        public string ImprimirCambio(string Correlativo, DataTable PagoMovilRealizados, string CodigoSucursal, string NumeroOrden, string Revision, string NumeroFactura, SqlCommand command)
        {
            uint resp = 0;
            try
            {
                //'''''' * ********DATOS DEL VUELTO PAGO MOVIL ************
                string Respuesta = "SATISFACTORIO";
                Double MontoRecibidoRef1 = 0;
                Double MontoVueltoRef1 = 0;
                Double MontoVueltoBs1 = 0;
                string CteNacionalidad1 = "";
                string Cedula1 = "";
                string CodBancoReceptor1 = "";
                string Telefono1 = "";
                string Nombre_Sucursal = _D_DetalleOrden.Nombre_Surculsal_PagoMovil(CodigoSucursal, command);
                if (PagoMovilRealizados != null)
                {
                    if (PagoMovilRealizados.Rows.Count > 0)
                    {
                        foreach (DataRow Row in PagoMovilRealizados.Rows)
                        {


                            MontoRecibidoRef1 = Convert.ToDouble(Row["MontoRecibidoRef"].ToString());
                            MontoVueltoRef1 = Convert.ToDouble(Row["MontoVueltoRef"].ToString().Replace(".", ","));
                            MontoVueltoBs1 = Convert.ToDouble(Row["MontoVueltoBs"].ToString().Replace(".", ""));
                            CteNacionalidad1 = Row["Nacionalidad"].ToString();
                            Cedula1 = Row["Cedula"].ToString();
                            CodBancoReceptor1 = Row["Banco"].ToString();
                            Telefono1 = Row["PrefijoCelular"].ToString() + "-" + Row["Celular"].ToString();
                            string NombreBanco_PagoMovil = _D_DetalleOrden.NombreBanco_PagoMovil(CodBancoReceptor1, command);

                            

                            //Factura Automatica
                            if (_L_Facturacion.ValidaFactManual(command) == false)
                            {
                                objVmax.AbrirPuerto(Convert.ToString(glbPuertoCOM));
                                resp = objVmax.AbrirDNF();
                                resp = objVmax.TextoNoFiscal("----------------------------------------");
                                resp = objVmax.TextoNoFiscal(" ");
                                resp = objVmax.TextoNoFiscal("Os: " + NumeroOrden);
                                resp = objVmax.TextoNoFiscal("Factura:  " + NumeroFactura);
                                resp = objVmax.TextoNoFiscal("Correlativo: " + Correlativo);
                                resp = objVmax.TextoNoFiscal("Nombre de la sucursal: " + Nombre_Sucursal);
                                resp = objVmax.TextoNoFiscal("Cliente: " + CteNacionalidad1 + "-" + Cedula1);
                                resp = objVmax.TextoNoFiscal("Telefono: " + Telefono1);
                                resp = objVmax.TextoNoFiscal("Banco: " + NombreBanco_PagoMovil);
                                resp = objVmax.TextoNoFiscal("Monto:    " + MontoVueltoBs1);
                                resp = objVmax.TextoNoFiscal(" ");
                                resp = objVmax.TextoNoFiscal("----------------------------------------");
                                resp = objVmax.CerrarDNF();
                                resp = objVmax.CerrarPuerto();
                            }

                            //Factura Manual
                            else
                            {
                                _FrmMostrarRep.ConfigRep();

                                if (_D_DetalleOrden.ParametroImpresion() == "1") // Si el parametro de impresion es 1 entonces imprime el reporte 
                                {
                                    _FrmMostrarRep.imprimir(NumeroOrden, NumeroFactura, Correlativo, Nombre_Sucursal, CteNacionalidad1 + "-" + Cedula1, Telefono1, NombreBanco_PagoMovil, Convert.ToString(MontoVueltoBs1));

                                }
                                else
                                {
                                    _FrmMostrarRep.Mostrar(NumeroOrden, NumeroFactura, Correlativo, Nombre_Sucursal, CteNacionalidad1 + "-" + Cedula1, Telefono1, NombreBanco_PagoMovil, Convert.ToString(MontoVueltoBs1));
                                    _FrmMostrarRep.ShowDialog();

                                }

                            }

                            MontoRecibidoRef1 = 0;
                            MontoVueltoRef1 = 0;
                            MontoVueltoBs1 = 0;
                            CteNacionalidad1 = "";
                            Cedula1 = "";
                            CodBancoReceptor1 = "";
                            Telefono1 = "";
                            Correlativo = Convert.ToString(Convert.ToInt64(Correlativo) + 1);

                            if (resp != 0)
                            {
                                objVmax.Cancelar();
                                objVmax.Cerrar();
                                resp = objVmax.CerrarPuerto();

                                objVmax.AbrirPuerto(glbPuertoCOM.ToString());
                                objVmax.ObtenerContadores();
                                objVmax.CerrarPuerto();
                                UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');

                                ImprimirFacturaFiscall = false;
                                return "Error";
                            }






                        }
                    }
                }
                return Respuesta;
            }

            catch (Exception ex)
            {

                string Respuesta = string.Format("Error: {0}", ex.Message);
                objVmax.Cancelar();
                objVmax.Cerrar();
                resp = objVmax.CerrarPuerto();

                objVmax.AbrirPuerto(glbPuertoCOM.ToString());
                objVmax.ObtenerContadores();
                objVmax.CerrarPuerto();
                UltimoNumeroFacturaCancelado2 = objVmax.RetornoContadores.uiUltFacturaAnulada.ToString().PadLeft(7, '0');

                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("Ocurrió un error imprimiendo el cambio");
                _FrmMensajes.ShowDialog();
                //A pesar del error devuelvvo satisfactorio para que no retorne la transacciòn, a este nivel ya salio la factura
                return "SATISFACTORIO";
            }
        }

        private void txtBsNotaCredito_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBsNotaCredito.Text) && txtBsNotaCredito.Text == "") txtBsNotaCredito.Text = "0,00";
            else
            {
                txtBsNotaCredito.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(txtBsNotaCredito.Text));
            }
        }

        private void txtBsNotaDevolucion_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtBsNotaDevolucion.Text) && txtBsNotaDevolucion.Text == "") txtBsNotaDevolucion.Text = "0,00";
            else
            {
                txtBsNotaDevolucion.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(txtBsNotaDevolucion.Text));
            }
        }

        private void TxtCedularPagoMovil_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Validacion para que solo permita numeros 
            if (!(char.IsNumber(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
            {
                e.Handled = true;
            }
        }

        private void TxtCedulaPagoMovil_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Validacion para que solo permita numeros 
            if (!(char.IsNumber(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
            {
                e.Handled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        { 
            


        }

        private void TxtNumFact_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            // Permitir números del 0 al 9 y la tecla Backspace
            if (e.KeyChar == '\b' )
            {
                if(TxtNumFact.TextLength <= 1)
                {
                    // Seleccionar texto desde la posición 1
                    TxtNumFact.Select(1, TxtNumFact.Text.Length - 1);
                    TxtNumFact.SelectionStart = 1;
                    TxtNumFact.SelectionLength = 0;
                }
                else
                {
                    return;
                }

            }
        }

        private void TxtNumFact_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TxtNroCorrelativo.Focus();
            }

        }
        private void TxtNumFact_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtNumFact.Text) && TxtNumFact.Text == "")
                TxtNumFact.Text = "M";
        }

        private void TxtNumFact_Validating(object sender, CancelEventArgs e)
        {
            if (TxtNumFact.Text == "")
            {
                TxtNumFact.Text = "M";
            }
        }

        private void TxtNumFact_TextChanged(object sender, EventArgs e)
        {
            // Verificar si el texto inicia con "M"
            if (!TxtNumFact.Text.StartsWith("M") && (TxtNumFact.Text == "" || string.IsNullOrEmpty(TxtNumFact.Text)))
            {
                // Agregar "M" al principio
                TxtNumFact.Text = "M" + TxtNumFact.Text;
                TxtNumFact.SelectionStart = 1;
                TxtNumFact.SelectionLength = 0;
            }
        }

        public void ImprimirDeclaracion_CristalPropio_MonturaPropia()
        {
            try
            {
                // Busco si esta orden tiene CristalPropio o MonturaPropia
                if (TB_CAORDSER.MonturaPropia == true | TB_CAORDSER.cristalpropio == true)
                {

                    int numCopias = Convert.ToUInt16(_D_DetalleOrden.TB_PARAMETRO("NumCopContResp"));
                    string Sucursal = _D_DetalleOrden.TB_PARAMETRO("SucursalId");
                    string DiaActivo = _D_Inicio.DiaActivo().ToString("dd-MMM-yyyy").Replace(".","");
                    string NombreCompleto = "";

                    DataTable dtCliente = _D_DetalleOrden.BucarTB_CTEPPAL(TB_CAORDSER.CTE_CedIden, TB_CAORDSER.CTE_Nacio);

                    if (dtCliente.Rows.Count > 0)
                    {
                        foreach (DataRow drItem in dtCliente.Rows)
                        {
                            string PrimerNombre = drItem["CTE_PNombre"].ToString();
                            string PrimerApellido = drItem["CTE_PApellido"].ToString();
                            NombreCompleto = PrimerNombre + " " + PrimerApellido;
                            break;
                        }

                    }
                    _D_DetalleOrden.Nombre_Surculsal_PagoMovil(Sucursal,null);
                    string Sucursal_Descripcion =_D_DetalleOrden.Nombre_Surculsal_PagoMovil(Sucursal, null) ;
                    string compania = _D_DetalleOrden.TB_PARAMETRO("Compania");

                    _FrmMostarDeclaracion.Parametros(Sucursal_Descripcion, DiaActivo, TB_CAORDSER.NumOrdserv, NombreCompleto, TB_CAORDSER.CTE_Nacio + "-" + TB_CAORDSER.CTE_CedIden, TB_CAORDSER.OrSer_Observ, (TB_CAORDSER.Cod_Venta == "003" ? "X" : ""), (TB_CAORDSER.cristalpropio == true ? "X" : ""), (TB_CAORDSER.MonturaPropia == true ? "X" : ""), compania);
                    _FrmMostarDeclaracion.ConfigRep();
                    if (_D_DetalleOrden.ParametroImpresion() == "1") // Si el parametro de impresion es 1 entonces imprime el reporte 
                    {
                        _FrmMostarDeclaracion.imprimir_NumeroCopia(numCopias);

                    }
                    else
                    {
                        _FrmMostarDeclaracion.ShowDialog();

                    }

                }
            }
            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
            }
        }
        public void LimpiaVariablesIdAbonoPagoMovil()
        {
            idAbonoPagoMovil = 0;
            CantAbonosPrevios = 0;
            //textBox8.Text = "0,00";
            //TxtCambioRef.Text = "0,00";
            return;
        }

        private void label110_Click(object sender, EventArgs e)
        {

        }

        private void txtRef_TextChanged(object sender, EventArgs e)
        {

        }

        private void label74_Click(object sender, EventArgs e)
        {

        }

        private void Bs_Click(object sender, EventArgs e)
        {

        }

        private void txtTotalRef_TextChanged(object sender, EventArgs e)
        {

        }

        private void GbxVentasDia_Enter(object sender, EventArgs e)
        {

        }

        private void DgvColoracion_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DgvFormula_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private (string Esatado, bool Facturar) 
            ValidaPagosRequeridos (string Cod_Sucursal, string NumOrdserv, string Revision, SqlCommand command)
        {
            string Estado = "SATIFACTORIO";
           
            try
            { 
            bool Factura = true;
            string CodPromo = "";
            // Obtengo el Examen asociado a esta orde
            DataSet DtsDetalle_Orden_consulta = _D_DetalleOrden.OptenerDetalleOrdenCompleto(Cod_Sucursal,NumOrdserv, Revision, command);

            foreach (DataRow row in DtsDetalle_Orden_consulta.Tables[1].Rows)
            {
                if (row["COD_Prom"].ToString() != "" && row["COD_Prom"].ToString() != " " && row["COD_Prom"].ToString() != null)
                {
                    CodPromo = row["COD_Prom"].ToString();
                    break;
                }
            }

            if (!string.IsNullOrEmpty(CodPromo))
            {
                    DataTable dt = _D_DetalleOrden.VerificarCondicionesPago(CodPromo, command);

                    foreach (DataRow row in dt.Rows)
                    {
                        if (!string.IsNullOrWhiteSpace(row["TipoPagoRequerido"].ToString()) || !string.IsNullOrWhiteSpace(row["TipoBancoRequerido"].ToString()))
                        {
                            // Crear los parámetros para la función Validar Pagos 
                            Dictionary<string, string> parametros = CrearDictionary(CodPromo, NumOrdserv, Revision);
                            DataSet resultado = _D_DetalleOrden.
                                AplicarCondicionPromoFactura(parametros, command);
                            if (resultado.Tables.Count > 0 && resultado.Tables[0].Rows.Count > 0 && resultado.Tables[0].Rows[0]["Resultado"].ToString() != "APLICA" )
                            {
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(resultado.Tables[0].Rows[0]["Resultado"].ToString());
                                _FrmMensajes.ShowDialog();
                                return (Estado, false);
                            }
                        }
                    }
                }

            //seguros mercantil, cuando no tiene promo no puede aplicar el banco 112
                if (CodPromo == "   ")
                {
                    
                            // Crear los parámetros para la función Validar Pagos 
                            Dictionary<string, string> parametros = CrearDictionary(CodPromo, NumOrdserv, Revision);
                            DataSet resultado = _D_DetalleOrden.AplicarCondicionPromoFactura(parametros, command);
                            if (resultado.Tables.Count > 0 && resultado.Tables[0].Rows.Count > 0 && resultado.Tables[0].Rows[0]["Resultado"].ToString() != "APLICA")
                            {
                                _FrmMensajes.co = 2;
                                _FrmMensajes.avisomensaje(resultado.Tables[0].Rows[0]["Resultado"].ToString());
                                _FrmMensajes.ShowDialog();
                                return (Estado, false);
                            }
                   
                }

                return (Estado, Factura);
            }
            catch (Exception ex)
            {
                 Estado = string.Format("Error: {0}", ex.Message);
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(string.Format("Error: {0}", ex.Message) + ", Error inesperado");
                _FrmMensajes.ShowDialog();
                return (Estado, false);
            }
        }

        public Dictionary<string, string> CrearDictionary(string parametro01, string parametro02, string parametro03, string parametro04 = null, string parametro05 = null) 
        {
            return new Dictionary<string, string>
             {
                    { "@PARAMETRO01", parametro01 },
                    { "@PARAMETRO02", parametro02 },
                    { "@PARAMETRO03", parametro03 },
                    { "@PARAMETRO04", parametro04 },
                    { "@PARAMETRO05", parametro05 }
             };
        }

        // Variable a nivel de formulario para recordar la última orden creada
        private string _lastOrderUuid = "";
        private double _montoPlanPago = 0;
        private async void VerificarConexionCashea()
        {
            //this.Cursor = Cursors.WaitCursor;
            try
            {
                lblMensajeCashea.Text =  "";
                // 1. Cambiamos 'bool' por 'var' para recibir el objeto CasheaResult
                var resultado = await _logicaCashea.ValidarEstadoServicio();

                // 3. Evaluamos el éxito usando la propiedad IsSuccess del objeto
                if (!resultado.IsSuccess)
                {
                    lblMensajeCashea.Visible = true;
                    lblMensajeCashea.Text = "No hay conexión";
                    lblMensajeCashea.ForeColor = Color.Red;
                }

                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "104", TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");

            }
            catch (Exception ex)
            {
                lblMensajeCashea.Text = "Error local: " + ex.Message;
            }
            finally
            {
                //this.Cursor = Cursors.Default;
            }
        }

        private void btnCancelarCashea_Click(object sender, EventArgs e)
        {
            CancelarOrdenCashea();
            VisualizarPanel("MostrarPanelPrincipal");
            LimpiarTxbox();
            tmCashea.Stop();


        }

        private async void CrearOrdenCashea(double monto, string numFactura, string cedula)
        {
            
            // Cambiamos el cursor a espera mientras consulta la API
            //this.Cursor = Cursors.WaitCursor;

            // 1. Llamada a la lógica
            var respuesta = await _logicaCashea.CrearOrdenCashea(monto, numFactura, cedula);

            // 2. AUDITORÍA (Lo que necesitabas):
            _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "105", TB_USUARIO.COD_EMPLEADO, $"Url: {respuesta.Url} Resultado: - HTTP {respuesta.StatusCode} - {respuesta.Message}");


            // 3. Validación de éxito usando .IsSuccess y .Data
            if (respuesta.IsSuccess && respuesta.Data != null)
            {
                // ÉXITO: Accedemos al Uuid a través de .Data
                //MessageBox.Show($"Orden creada con éxito. ID Cashea: {respuesta.Data.Uuid}");
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("Orden cashea creada con éxito");
                _FrmMensajes.ShowDialog();

                _lastOrderUuid = respuesta.Data.Uuid; // <--- Aquí es donde daba el error

                btnProcesar2.Enabled = true;
                _procesandoPagoCashea = false;

                PnlSecundario.Visible = false;
               
                string pruebaCashea = _D_DetalleOrden.TB_PARAMETRO("PruebaCashea");

                if (pruebaCashea == "1")
                {
                    btnSimularEscaneo.Visible = true;
                }
                else
                {
                    btnSimularEscaneo.Visible = false;
                }
                pnlQrCashea.Visible = true;
                //pnlQrCashea.Location = new Point(335, -110);
                this.pnlQrCashea.Location = new Point(335, 1);
                pnlQrCashea.BringToFront();
                IniciarConteoCashea();
            }
            else
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("No hay conexión, no se creo la orden en cashea, intente de nuevo");
                _FrmMensajes.ShowDialog();
                _procesandoPagoCashea = false;
                btnProcesar2.Enabled = true;
                //MessageBox.Show($"Error ({respuesta.StatusCode}): {respuesta.Message}");
            }

            //this.Cursor = Cursors.Default;
        }
        string casheaStatusPago = "";
        private async void ObtenerPagosCashea(string Uuid)
        {
            lblStatusInicial.Text = "";
            casheaStatusPago = "";
            if (string.IsNullOrEmpty(_lastOrderUuid)) return;

            //this.Cursor = Cursors.WaitCursor;
            try
            {
                // Usamos el contenedor genérico para obtener datos y códigos HTTP
                CasheaResult<CasheaPaymentPlanResponse> resultado = null;

                if (rbCodigoQR.Checked)
                {
                    // Flujo normal: Consultamos el plan tras el escaneo
                    resultado = await _logicaCashea.ObtenerPlanPago(_lastOrderUuid);
                    _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "106", TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");
                }
                else if (rbSinConexion.Checked)
                {
                    // Flujo Alternativo: Validación por código de 6 dígitos
                    string codigoSeguridad = txtCodigoSeguridadCashea.Text.Trim();

                    if (string.IsNullOrEmpty(codigoSeguridad))
                    {
                        MessageBox.Show("Por favor, ingrese el código de seguridad que muestra la App del cliente.", "Código Requerido");
                        return;
                    }
                    // Suponiendo que implementaste ValidarCodigoSeguridad con CasheaResult<T>
                    resultado = await _logicaCashea.ValidarCodigoSeguridad(_lastOrderUuid, codigoSeguridad);
                    _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "107", TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");

                }

                // AUDITORÍA: Registramos el resultado de la operación en ePOS


                if (resultado != null && resultado.IsSuccess && resultado.Data != null)
                {
                    casheaStatusPago = resultado.Data.DownPaymentStatus;
                    pnlQrCashea.Visible = false;
                    pnlMontoCashea.Visible = true;
                    this.pnlMontoCashea.Location = new Point(316, 1);

                    var plan = resultado.Data;

                    // Llenado de campos de UI
                    txtCedulaCashea.Text = txtCedula.Text;//TB_CAORDSER.CTE_Nacio + TB_CAORDSER.CTE_CedIden;

                    // Usamos PascalCase para las propiedades según tu modelo definido
                    txtMontoInicialCashea.Text = plan.DownPayment.ToString("N2");
                    txtMontoFinanCashea.Text = plan.FinancedAmount.ToString("N2");
                    if (plan.DownPayment > 0 && plan.DownPaymentStatus.ToString() == "PAID")
                    {
                        lblStatusInicial.Text = "Inicial pagada en APP";
                        CasheainicialAPP = "SI";
                    }
                    else
                    {
                        lblStatusInicial.Text = "";
                        CasheainicialAPP = "NO";
                    }
                    _montoPlanPago = plan.DownPayment;
                    if (plan.DownPayment > 0 & plan.FinancedAmount > 0)
                    {
                        btnReintentarMontosCashea.Enabled = false;
                        //btnProcesarMontosCashea.Enabled = true;
                    }
                    else
                    {
                        btnReintentarMontosCashea.Enabled = true;
                        //btnProcesarMontosCashea.Enabled = false;
                    }
                    //if (plan.DownPaymentStatus == "PAID")
                    //{
                    //    MessageBox.Show("El pago inicial ya fue realizado desde la App. Puede proceder a facturar.", "Información");
                    //}
                    tmCashea.Stop();
                }
                else
                {
                    // Manejo de errores específicos según el StatusCode
                    //string mensajeError = resultado?.Message ?? "Error desconocido";
                    //if (resultado?.StatusCode == 404)
                    //    mensajeError = "La orden no ha sido escaneada aún o el código es inválido.";
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("La orden no ha sido escaneada aún o el código es inválido");
                    _FrmMensajes.ShowDialog();
                    //MessageBox.Show($"No se pudo obtener el plan (Código {resultado?.StatusCode}): {mensajeError}", "Atención");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error crítico: " + ex.Message);
            }
            finally
            {
                //this.Cursor = Cursors.Default;
            }
        }
        //private async void ObtenerPagosCashea(string Uuid)
        //{
        //    if (string.IsNullOrEmpty(_lastOrderUuid)) return;

        //    this.Cursor = Cursors.WaitCursor;
        //    try
        //    {
        //        CasheaPaymentPlanResponse plan = null;

        //        // Determinamos qué endpoint llamar según la selección del cajero
        //        if (rbCodigoQR.Checked)
        //        {
        //            // Flujo normal: El cliente escanea el QR y consultamos el plan
        //            plan = await _logicaCashea.ObtenerPlanPago(_lastOrderUuid);
        //        }
        //        else if (rbSinConexion.Checked)
        //        {
        //            // Flujo Alternativo: El cajero ingresa el código de 6 dígitos que ve en el app del cliente
        //            string codigoSeguridad = txtCodigoSeguridadCashea.Text.Trim();

        //            if (string.IsNullOrEmpty(codigoSeguridad))
        //            {
        //                MessageBox.Show("Por favor, ingrese el código de seguridad que muestra la App del cliente.", "Código Requerido");
        //                return;
        //            }

        //            plan = await _logicaCashea.ValidarCodigoSeguridad(_lastOrderUuid, codigoSeguridad);
        //        }

        //        pnlQrCashea.Visible = false;
        //        pnlMontoCashea.Visible = true;

        //        if (plan != null)
        //        {
        //            // Si el plan se obtuvo (por cualquiera de las dos vías), procesamos la UI


        //            // Suponiendo que TB_CAORDSER es tu objeto de datos actual
        //            txtCedulaCashea.Text = TB_CAORDSER.CTE_Nacio + TB_CAORDSER.CTE_CedIden;


        //            // Formateamos y mostramos los montos
        //            txtMontoInicialCashea.Text = plan.DownPayment.ToString("N2");
        //            txtMontoFinanCashea.Text = plan.FinancedAmount.ToString("N2");

        //            _montoPlanPago = plan.DownPayment;

        //            // Tip de coordinación: Si el estatus es PAID, el botón de finalizar debe saberlo
        //            // para no intentar cobrar de nuevo si ya fue pagado en la App.
        //            if (plan.DownPaymentStatus == "PAID")
        //            {
        //                MessageBox.Show("El pago inicial ya fue realizado desde la App. Puede proceder a facturar.", "Información");
        //            }
        //        }
        //        //else
        //        //{
        //        //    string mensaje = rbCodigoQR.Checked
        //        //        ? "Aún no hay un plan de pago. ¿El cliente ya escaneó el QR?"
        //        //        : "Código de seguridad inválido o expirado.";

        //        //    MessageBox.Show(mensaje, "Esperando Cliente");
        //        //}
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error: " + ex.Message);
        //    }
        //    finally
        //    {
        //        this.Cursor = Cursors.Default;
        //    }
        //}

        private void btnProcesarQRCashea_Click(object sender, EventArgs e)
        {
            //tmCashea.Stop();
            ObtenerPagosCashea(_lastOrderUuid);
        }

        private async void CancelarOrdenCashea()
        {
           // this.Cursor = Cursors.WaitCursor;
            try
            {
                // En tu FrmFacturacion
                //_casheaService = new CasheaService(_D_Inicio.Sucursal(), TB_USUARIO.COD_EMPLEADO);

                var resultado = await _logicaCashea.CancelarOrden(_lastOrderUuid);

                if (resultado.IsSuccess)
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("La orden ha sido anulada en Cashea");
                    _FrmMensajes.ShowDialog();
                    //MessageBox.Show("La orden ha sido anulada correctamente en Cashea.");
                    //LimpiarInterfazCashea(); // Método para resetear paneles
                    _lastOrderUuid = "";
                    txtMontoInicialCashea.Text = "0,00";
                    txtMontoFinanCashea.Text = "0,00";
                }
                else
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("No se pudo anular en Cashea");
                    _FrmMensajes.ShowDialog();
                    //MessageBox.Show($"No se pudo anular en Cashea: {resultado.Message}");
                }

                // AUDITORÍA: Registro de la anulación con código HTTP
                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "111", TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cancelar: " + ex.Message);
            }
            finally
            {
                //this.Cursor = Cursors.Default;
            }
        }

        private async Task<bool> ConfirmarOrdenCashea() // Cambiado de void a Task<bool>
        {
            if (string.IsNullOrEmpty(_lastOrderUuid)) return false;

            //Cursor.Current = new Cursor(Properties.Resources.relojArena__1_.Handle);
            //this.Cursor = Cursors.WaitCursor;
            try
            {
                // 1. Confirmamos el pago inicial en la API
                var resultado = await _logicaCashea.ConfirmarPago(_lastOrderUuid, _montoPlanPago);

                // 2. AUDITORÍA: Registro con el StatusCode para trazabilidad
                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(),"108",TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");

                if (resultado.IsSuccess)
                {
                    //MessageBox.Show("Venta procesada exitosamente con Cashea.", "Éxito");
                    return true; // Retornamos éxito
                }
                else
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("Error al confirmar pago en Cashea");
                    _FrmMensajes.ShowDialog();
                    //MessageBox.Show($"Error al confirmar pago en Cashea (HTTP {resultado.StatusCode}): {resultado.Message}", "Error de Validación");
                    return false; // Retornamos falla
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en el cierre: " + ex.Message);
                return false;
            }
            finally
            {
                //this.Cursor = Cursors.Default;
            }
        }

        private async void btnSimularEscaneo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_lastOrderUuid))
            {
                MessageBox.Show("Primero debes crear una orden para poder simular el escaneo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Cambiamos el cursor para indicar que está procesando
            //this.Cursor = Cursors.WaitCursor;

            try
            {
                var resultado = await _logicaCashea.SimularEscaneoCliente(_lastOrderUuid);

                // Registro en el auditor de ePOS
                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "112", TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");

                if (resultado.IsSuccess)
                {
                    MessageBox.Show("QR Simulado con éxito. El cliente ya puede ver el plan de pagos.");
                }
                else
                {
                    MessageBox.Show($"Error al simular QR (Código {resultado.StatusCode}): {resultado.Message}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al simular: " + ex.Message);
            }
            finally
            {
                //this.Cursor = Cursors.Default;
            }
        }

        private void btnCancelarMontosCashea_Click(object sender, EventArgs e)
        {
            CancelarOrdenCashea();
            VisualizarPanel("MostrarPanelPrincipal");
            LimpiarTxbox();
            
        }

        private async void btnProcesarMontosCashea_Click(object sender, EventArgs e)
        {
            //bool casheaAceptaTotalFinancido = Convert.ToBoolean(_D_DetalleOrden.TB_PARAMETRO("CasheaTotalFina"));
            // Comparamos si el texto devuelto es exactamente "1"
            bool casheaAceptaTotalFinancido = _D_DetalleOrden.TB_PARAMETRO("CasheaTotalFina").ToString().Trim() == "1";
            // 1. Convertimos el texto a número una sola vez para que el código sea más limpio y eficiente
            double montoInicial = Convert.ToDouble(txtMontoInicialCashea.Text);

            if (CasheainicialAPP == "NO")
            {
                // 2. Nueva condición: 
                // Pasa si el monto es mayor a 0, O BIEN, si el monto es 0 Y la variable permite el total financiado.
                if (montoInicial > 0 || (montoInicial == 0 && casheaAceptaTotalFinancido))
                {
                    Double tasa = Convert.ToDouble(TB_TASA_Dolar.Tasa.ToString());

                    string miReferenciaCashea = await ObtenerReferenciaCashea();

                    if (montoInicial > 0)
                    {
                        _L_Facturacion.GuardarAbonoGrid(2, Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, "", (Convert.ToDouble(txtMontoFinanCashea.Text) * tasa).ToString("N2"), miReferenciaCashea, DtpFecha.Value.ToString(), "024", "116", "116", TxtVuelto.Text, "", "", "", "", "", "", "000");
                    }
                    else
                    {
                        _L_Facturacion.GuardarAbonoGrid(2, Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, "", Convert.ToDouble(TB_CAORDSER.OrSer_Saldo).ToString("N2"), miReferenciaCashea, DtpFecha.Value.ToString(), "024", "116", "116", TxtVuelto.Text, "", "", "", "", "", "", "000");
                    }
                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                    //-----------ConvertirBolivares---------------------------
                    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                    lbMinAbo.Text = Convert.ToString(Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)));
                    VisualizarPanel("MostrarPanelPrincipal");
                    LimpiarTxbox();
                }
                else
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("No se permite el financiamiento del monto total de la orden");
                    _FrmMensajes.ShowDialog();
                }
            }
            else
            {
                if (CasheainicialAPP == "SI" && casheaAceptaTotalFinancido)
                {
                    
                    Double tasa = Convert.ToDouble(TB_TASA_Dolar.Tasa.ToString());

                    string miReferenciaCashea = await ObtenerReferenciaCashea();

                    _L_Facturacion.GuardarAbonoGrid(2, Dt_Abonos, CbxMetodosPago2.Text, CbxMoneda.Text, "", Convert.ToDouble(TB_CAORDSER.OrSer_Saldo).ToString("N2"), miReferenciaCashea, DtpFecha.Value.ToString(), "024", "116", "116", TxtVuelto.Text, "", "", "", "", "", "", "000");
                        
                    BolivaresConveridos(Convert.ToDouble(_L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos)), txtMontoBs);
                    //-----------ConvertirBolivares---------------------------
                    //txtMontoBs.Text = _L_Facturacion.CalcularNuevoTotalOrden(DgvAbonos);

                    lbMinAbo.Text = Convert.ToString(Convert.ToDouble(lbMinAbo.Text) + Convert.ToDouble(_L_Facturacion.TotalIgtf(DgvAbonos)));
                    VisualizarPanel("MostrarPanelPrincipal");
                    LimpiarTxbox();
                }
                else
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("No se permite el pago de la inicial en la app de cashea");
                    _FrmMensajes.ShowDialog();
                }
                
            }
        }

        //private async void ObtenerOrdenCashea()
        //{
        //    this.Cursor = Cursors.WaitCursor;
        //    try
        //    {
        //        var detalles = await _logicaCashea.ConsultarDetallesOrden(_lastOrderUuid);

        //        if (detalles != null && detalles.Payment.Installments != null)
        //        {
        //            // Registramos en tu tabla local para auditoría interna
        //            RegistrarCuotasCashea(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, detalles.identifierNumber, TB_USUARIO.COD_USR, detalles.Payment.Installments);

        //            // Opcional: Mostrar en un DataGridView para que el cajero confirme las fechas
        //            //dgvCuotas.DataSource = detalles.Payment.Installments;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error al cancelar: " + ex.Message);
        //    }
        //    finally
        //    {
        //        this.Cursor = Cursors.Default;
        //    }
        //}

        private async void ObtenerOrdenCashea()
        {
            if (string.IsNullOrEmpty(_lastOrderUuid)) return;

            //Cursor.Current = new Cursor(Properties.Resources.relojArena__1_.Handle);
            //this.Cursor = Cursors.WaitCursor;
            try
            {
                // 1. Llamada a la lógica usando nuestro contenedor genérico
                var resultado = await _logicaCashea.ConsultarDetallesOrden(_lastOrderUuid);

                // 2. AUDITORÍA: Registramos el intento de consulta con el código HTTP
                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "109", TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");

                // 3. Verificación de éxito y existencia de datos
                if (resultado.IsSuccess && resultado.Data != null)
                {
                    var detalles = resultado.Data;

                    // Verificamos que existan las cuotas (Installments) dentro del objeto Payment
                    // Nota: Asegúrate que tu modelo use PascalCase o coincida con la definición
                    if (detalles.Payment != null && detalles.Payment.Installments != null)
                    {
                        // Registramos en tu tabla local para auditoría interna de la sucursal
                        RegistrarCuotasCashea(TB_CAORDSER.Cod_Sucursal , TB_CAORDSER.NumOrdserv , detalles.identifierNumber , TB_USUARIO.COD_USR , detalles.Payment.Installments);

                        // Mostramos en el DataGridView para que el cajero confirme visualmente
                        //dgvCuotas.DataSource = detalles.Payment.Installments;

                        //MessageBox.Show("Plan de cuotas recuperado y registrado exitosamente.", "Sincronización OK");
                    }
                    else
                    {
                        //MessageBox.Show("La orden no contiene información de cuotas disponible.", "Aviso");
                    }
                }
                else
                {
                    // Manejo de errores basado en la respuesta de la API
                    //MessageBox.Show($"No se pudieron obtener los detalles (Código {resultado.StatusCode}): {resultado.Message}", "Error de Consulta");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado en la comunicación: " + ex.Message, "Error Crítico");
            }
            finally
            {
                //this.Cursor = Cursors.Default;
            }
        }

        private async Task<string> ObtenerReferenciaCashea()
        {
            if (string.IsNullOrEmpty(_lastOrderUuid)) return string.Empty;

            try
            {
                var resultado = await _logicaCashea.ConsultarDetallesOrden(_lastOrderUuid);

                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "109", TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");

                // Retornamos el valor directamente si es exitoso
                if (resultado.IsSuccess && resultado.Data != null)
                {
                    return resultado.Data.identifierNumber ?? string.Empty;
                }
            }
            catch (Exception ex)
            {
                // En caso de error, puedes decidir si retornar vacío o lanzar la excepción
                // Por ahora retornamos vacío para no romper el flujo
                return string.Empty;
            }

            return string.Empty; // Retorno por defecto si nada de lo anterior funcionó
        }
    

        public void RegistrarCuotasCashea(string codSucursal, string nroOren, string nroContrato, string userCrea, List<Installment> cuotas)
        {
            // Usamos InvariantCulture para asegurar que el punto decimal de la API 
            // se convierta correctamente sin importar la configuración de la PC
            var culturaGlobal = System.Globalization.CultureInfo.InvariantCulture;

            foreach (var cuota in cuotas)
            {
                try
                {
                    // 1. Convertimos el número de cuota a string
                    // Si es 0, podrías incluso pasar "INICIAL", pero si tu DB espera número, "0" está bien.
                    string nroCuotaString = cuota.InstallmentNumber.ToString();

                    // 2. Convertimos el monto a decimal de forma segura
                    // Usamos InvariantCulture porque las APIs suelen devolver montos con punto (120.50)
                    decimal montoDecimal = Convert.ToDecimal(cuota.Amount, culturaGlobal);
                    string status = cuota.Status.ToString();
                    // 3. Llamada a tu capa lógica
                    _L_Cashea.RegistrarCuotasCashea(codSucursal,nroOren,nroContrato,nroCuotaString,montoDecimal,userCrea, CasheainicialAPP);
                }
                catch (Exception ex)
                {
                    // Es buena idea loguear si una cuota específica falla para no detener todo el proceso
                    Console.WriteLine($"Error registrando cuota {cuota.InstallmentNumber}: {ex.Message}");
                }
            }
        }

        private async void ActualizarNroFacturaCashea()
        {
            if (string.IsNullOrEmpty(_lastOrderUuid)) return;

            string nroFacturaFiscal = TB_FACTURAS.Fact_Num;// txtNumeroFactura.Text; // El nro que generó tu sistema

            //Cursor.Current = new Cursor(Properties.Resources.relojArena__1_.Handle);
            //this.Cursor = Cursors.WaitCursor;
            try
            {
                //bool actualizado = await _logicaCashea.ActualizarFacturaOrden(_lastOrderUuid, nroFacturaFiscal);
                var resultado = await _logicaCashea.ActualizarFacturaOrden(_lastOrderUuid, nroFacturaFiscal);

                // AUDITORÍA: Fundamental para conciliación legal posterior
                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "110", TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");

                if (resultado.IsSuccess)
                {

                    RegistrarOrdenCashea(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, nroFacturaFiscal, _lastOrderUuid, true, TB_USUARIO.COD_USR);
                    //MessageBox.Show("Número de factura sincronizado con Cashea.", "Sincronización OK");
                }
                else
                {
                    RegistrarOrdenCashea(TB_CAORDSER.Cod_Sucursal, TB_CAORDSER.NumOrdserv, nroFacturaFiscal, _lastOrderUuid, false, TB_USUARIO.COD_USR);
                    // No es un error fatal para el cliente, pero sí para tu conciliación
                    //MessageBox.Show("No se pudo actualizar el nro de factura en Cashea. Deberá hacerlo manual en el portal.", "Aviso");
                }

                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al sincronizar factura: " + ex.Message);
            }
            finally
            {
                //this.Cursor = Cursors.Default;
            }
        }

        public void RegistrarOrdenCashea(string codSucursal, string nroOrden, string nroFactura, string nroOrdenCashea, bool status, string userCrea)
        {
           // 3. Llamada a tu capa lógica
           _L_Cashea.RegistrarOrdenCashea(codSucursal, nroOrden, nroFactura, nroOrdenCashea, status, userCrea);
               
        }


        private void txtCedulaCashea_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void TxtCodBillete_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label84_Click(object sender, EventArgs e)
        {

        }

        private void pnlQrCashea_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label85_Click(object sender, EventArgs e)
        {

        }

        private void rbSinConexion_CheckedChanged(object sender, EventArgs e)
        {
            txtCodigoSeguridadCashea.Enabled = true;
            //rbCodigoQR.Checked = false;
            //rbSinConexion.Checked = true;
        }

        private void rbCodigoQR_CheckedChanged(object sender, EventArgs e)
        {
            txtCodigoSeguridadCashea.Text = "";
            txtCodigoSeguridadCashea.Enabled = false;
            //rbSinConexion.Checked = false;
            //rbCodigoQR.Checked = true;
        }

        private void btnReintentarMontosCashea_Click(object sender, EventArgs e)
        {
            reintentosCashea = reintentosCashea + 1;

            if (maxCantidadReintentosCahea >= reintentosCashea)
            {
                ObtenerPagosCashea(_lastOrderUuid);
            }
            else
            {
                //btnReintentarMontosCashea.Enabled = false;
                CancelarOrdenCashea();
                VisualizarPanel("MostrarPanelPrincipal");
                LimpiarTxbox();
            }
        }

        private void IniciarConteoCashea()
        {
            segundosTotalesCashea = 300; // Reset a 5 minutos
            tmCashea.Interval = 1000;    // Asegurar que sea 1 segundo

            // Formato inicial 05:00
            lblTimer.Text = "05:00";
            lblTimer.Visible = true;

            tmCashea.Start();
        }

        private void tmCashea_Tick(object sender, EventArgs e)
        {
            if (segundosTotalesCashea > 0)
            {
                segundosTotalesCashea--;

                // Calculamos minutos y segundos restantes
                int minutos = segundosTotalesCashea / 60;
                int segundos = segundosTotalesCashea % 60;

                // Formateamos como "00:00" usando D2 (decimal con 2 dígitos)
                lblTimer.Text = string.Format("{0:D2}:{1:D2}", minutos, segundos);

                // Opcional: Cambiar a rojo cuando quede menos de 1 minuto
                if (segundosTotalesCashea <= 60)
                {
                    lblTimer.ForeColor = Color.Red;
                }
            }
            else
            {
                
                lblTimer.Text = "00:00";
                CancelarOrdenCashea();
                VisualizarPanel("MostrarPanelPrincipal");
                LimpiarTxbox();
                tmCashea.Stop();


                //// Manejo del error por tiempo agotado
                //_FrmMensajes.avisomensaje("El tiempo para procesar el pago con Cashea ha expirado.");
                //_FrmMensajes.ShowDialog();

                // Aquí deberías ejecutar tu lógica de cancelación de orden
            }
        }

        public void CargarConfiguracionCashea()
        {
            string nombreCajaActual = Environment.MachineName;
            DataTable dt = _L_Cashea.ObtenerConfigCashea("CASHEA", nombreCajaActual);

            foreach (DataRow row in dt.Rows)
            {
                string nombre = row["Parametro"].ToString();
                string valorCifrado = row["Valor"].ToString();

                switch (nombre)
                {
                    case "Cashea_ApiKey":
                        ConfigServiciosExternos.Cashea_ApiKey = ConfigServiciosExternos.Decodificar(valorCifrado);
                        break;
                    case "Cashea_BaseUrl":
                        ConfigServiciosExternos.Cashea_BaseUrl = ConfigServiciosExternos.Decodificar(valorCifrado);
                        break;
                    case "Cashea_Uuid_Caja":
                        ConfigServiciosExternos.Cashea_UuidCaja = ConfigServiciosExternos.Decodificar(valorCifrado);
                        break;
                }
            }
        }

        public void CargarConfiguracionGiftCard()
        {
            string nombreCajaActual = Environment.MachineName;
            DataTable dt = _L_Cashea.ObtenerConfigCashea("GIFTCARD", nombreCajaActual);

            foreach (DataRow row in dt.Rows)
            {
                string nombre = row["Parametro"].ToString();
                string valorCifrado = row["Valor"].ToString();

                switch (nombre)
                {
                    case "GiftCard_ConsumerKey":
                        ConfigServiciosExternos.GiftCard_ConsumerKey = ConfigServiciosExternos.Decodificar(valorCifrado);
                        break;
                    case "GiftCard_ConsumerSecret":
                        ConfigServiciosExternos.GiftCard_ConsumerSecret = ConfigServiciosExternos.Decodificar(valorCifrado);
                        break;
                    case "GiftCard_BaseUrl":
                        ConfigServiciosExternos.GiftCard_BaseUrl = ConfigServiciosExternos.Decodificar(valorCifrado);
                        break;
                }
            }
        }


        private void DgvAbonos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtCedula_TextChanged(object sender, EventArgs e)
        {

        }

        private void PnlNotaCredito_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void btnQR_CheckedChanged(object sender, EventArgs e)
        {

                
        }

        private async Task<bool> CrearGiftCard(string email, string nombre, int monto, string codSucursal, string nroOrden, string revision, string mensaje)
        {
            try
            {
                //MessageBox.Show("entro a función CrearGiftCard");
                // 2. Mapear los datos reales desde los controles de tu formulario
                // Nota: Asume que tienes campos de texto para el correo del cliente y el monto
                var request = new CreateGiftCardRequest
                {
                    Recipient = email, // Correo de quien recibe la tarjeta
                    Sender = nombre,            // Identificador de origen
                    Balance = monto, // El saldo asignado
                    Message = mensaje,
                    MetaData = new List<GiftCardMeta>
            {
                // Metadatos útiles para auditoría en el panel de WooCommerce
                new GiftCardMeta { Key = "sucursal", Value = "" },
                new GiftCardMeta { Key = "operador", Value = "UsuarioPOS" }
            }
                };

                //MessageBox.Show("entro capa lógica CrearNuevaGiftCard");
                // 3. Invocar de manera asíncrona la capa lógica
                var resultado = await _lGiftCard.CrearNuevaGiftCard(request);

                // Auditoría: trazabilidad de llamada al API GiftCard - Creación (patrón Cashea)
                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "116", TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");

                //MessageBox.Show("paso capa lógica CrearNuevaGiftCard");
                // 4. Evaluar la respuesta estandarizada
                if (resultado.IsSuccess)
                {
                    // El objeto resultado.Data contiene el ID, Code y Balance que devolvió WooCommerce
                    string codigoGenerado = resultado.Data.Code;
                    int idInternoWoo = resultado.Data.Id;

                    _lGiftCard.AgregarGiftCard(codSucursal, nroOrden , revision, 0, "", "", "", idInternoWoo,codigoGenerado, true, TB_USUARIO.COD_USR, TB_USUARIO.COD_USR);


                    // Muestra mensaje de éxito al operador
                    //MessageBox.Show($"¡Gift Card generada exitosamente!\n\nCódigo: {codigoGenerado}\nSaldo: {resultado.Data.Balance:N2}",
                    //                "Proceso Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    string mensajeExito = $"Gift Card generada exitosamente";
                    _FrmMensajes.co = 1; // Éxito/Información
                    _FrmMensajes.avisomensaje(mensajeExito);
                    _FrmMensajes.ShowDialog();

                    // [AQUÍ TU LÓGICA INTERNA DE FACTURACIÓN]:
                    // - Guardar 'codigoGenerado' en la tabla local de tu base de datos si es necesario.
                    // - Mandar a imprimir el ticket físico con el código de barra para el cliente.
                    this.DialogResult = DialogResult.OK; // O el flujo de cierre que corresponda
                    return true;
                  
                }
                else
                {
                    // Si falla la validación del API o el servidor rechaza los datos (ej: código de estado 400)
                    MessageBox.Show($"No se pudo emitir la Gift Card.\nDetalle: {resultado.Message}",
                                    "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            catch (FormatException)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje($"No se pudo emitir la Gift Card");
                _FrmMensajes.ShowDialog();
                return false;
            }
            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje($"Ocurrió un error inesperado: {ex.Message}");
                _FrmMensajes.ShowDialog();
                return false;
            }
        }

        private async Task<decimal?> ConsultarGiftCard(string codigoGiftCard)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(codigoGiftCard))
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("Por favor, ingrese un código de Gift Card válido.");
                    _FrmMensajes.ShowDialog();
                    return null; // ❌ Cambiado de false a null
                }

                var resultado = await _lGiftCard.ConsultarGiftCardPorCodigo(codigoGiftCard);

                // Auditoría: trazabilidad de llamada al API GiftCard (patrón Cashea)
                _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "114", TB_USUARIO.COD_EMPLEADO, $"Url: {resultado.Url} Resultado: - HTTP {resultado.StatusCode} - {resultado.Message}");

                
                if (resultado.IsSuccess && resultado.Data != null)
                {
                    string codigoTarjeta = resultado.Data.Code;
                    decimal saldoRestante = resultado.Data.Remaining;
                    string estado = resultado.Data.IsActive;
                    int idInternoWoo = resultado.Data.Id;

                    if (estado.ToLower() == "on")
                    {
                        if (saldoRestante <= 0)
                        {
                            _FrmMensajes.co = 2;
                            _FrmMensajes.avisomensaje($"La Gift Card está activa, pero no tiene saldo disponible");
                            _FrmMensajes.ShowDialog();
                            return null; // ❌ Cambiado de false a null
                        }

                        // ==========================================================
                        // 🌟 ¡LA CLAVE!: RETENEMOS LOS DATOS EN LAS VARIABLES GLOBALES
                        // ==========================================================
                        _idgiftCardWebValidado = idInternoWoo;
                        _codigoGiftCardValidado = codigoTarjeta;
                        // ==========================================================

                        //string mensajeExito = $"¡Gift Card válida!\n\nCódigo: {codigoTarjeta}\nSaldo Disponible: {saldoRestante:N2} USD";
                        //_FrmMensajes.co = 1;
                        //_FrmMensajes.avisomensaje(mensajeExito);
                        //_FrmMensajes.ShowDialog();

                        return saldoRestante; // 🌟 ¡LA CLAVE!: Retornamos el valor decimal directamente
                    }
                    else
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("La Gift Card consultada se encuentra inactiva.");
                        _FrmMensajes.ShowDialog();
                        return null;
                    }
                }
                else
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje($"Código de Gift Card inválido");
                    _FrmMensajes.ShowDialog();
                    return null;
                }
            }
            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje($"Ocurrió un error inesperado al consultar: {ex.Message}");
                _FrmMensajes.ShowDialog();
                return null;
            }
        }
        private async Task<bool> ConsultarGiftCardPorId(int giftCardId)
        {
            try
            {
                // 1. Invocar de manera asíncrona la capa lógica
                var resultado = await _lGiftCard.ConsultarGiftCardPorId(giftCardId);

                // 2. Evaluar la respuesta estandarizada
                if (resultado.IsSuccess && resultado.Data != null)
                {
                    string codigoTarjeta = resultado.Data.Code;
                    decimal saldoRestante = resultado.Data.Remaining;
                    string estado = resultado.Data.IsActive; // "on" u "off"

                    // 3. Validar si la tarjeta está activa para operar en caja
                    if (estado.ToLower() == "on")
                    {
                        // [ASIGNACIÓN EN PANTALLA]: Mapeamos los datos a tus controles del formulario
                        //txtCodigoBarras.Text = codigoTarjeta;
                        //txtSaldoDisponible.Text = saldoRestante.ToString("N2");

                        // Muestra mensaje informativo de éxito al operador
                        string mensajeExito = $"¡Gift Card válida!\n\nCódigo: {codigoTarjeta}\nSaldo Disponible: {saldoRestante:N2} USD";
                        _FrmMensajes.co = 1; // Éxito/Información
                        _FrmMensajes.avisomensaje(mensajeExito);
                        _FrmMensajes.ShowDialog();

                        return true; // Retornamos true igual que en CrearGiftCard
                    }
                    else
                    {
                        // Si la tarjeta existe pero está vencida o desactivada ("off")
                        _FrmMensajes.co = 2; // Alerta/Advertencia
                        _FrmMensajes.avisomensaje("La Gift Card consultada se encuentra INACTIVA.");
                        _FrmMensajes.ShowDialog();
                        return false;
                    }
                }
                else
                {
                    // Si el servidor de WooCommerce responde que no existe el ID o hay error
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje($"No se pudo consultar la Gift Card.\nDetalle: {resultado.Message}");
                    _FrmMensajes.ShowDialog();
                    return false;
                }
            }
            catch (FormatException)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("El ID de la Gift Card no tiene un formato numérico válido.");
                _FrmMensajes.ShowDialog();
                return false;
            }
            catch (Exception ex)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje($"Ocurrió un error inesperado al consultar: {ex.Message}");
                _FrmMensajes.ShowDialog();
                return false;
            }
        }

       

        private async void BtnConsultarGiftCard_Click_1(object sender, EventArgs e)
        {
            if (txtTranferencia.Text.Trim().Length == 19)
            {
                decimal? resultadoSaldo = await ConsultarGiftCard(txtTranferencia.Text.Trim());

                if (resultadoSaldo.HasValue)
                {
                    // 🌟 Almacenamos el estado de forma global
                    _saldoGiftCardActual = resultadoSaldo.Value;
                    //_codigoGiftCardValidado = txtTranferencia.Text.Trim();

                    // Preparas tu interfaz
                    txtMonto2Bs.Enabled = true;
                    txtMonto2Bs.Text = resultadoSaldo.Value.ToString("F2");
                    txtMonto2Bs.Focus();
                    btnProcesar2.Enabled = true;
                }
                else
                {
                    // Si la consulta falló, nos aseguramos de limpiar cualquier rastro anterior
                    _saldoGiftCardActual = null;
                    _codigoGiftCardValidado = string.Empty;
                    _idgiftCardWebValidado = 0;
                    _montoAplicadoGiftCardValidado = 0;
                }
            }
            else
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("El código de la Gift Card debe ser de 19 caracteres");
                _FrmMensajes.ShowDialog();
                return;
            }
        }

        private void txtTranferencia_Click(object sender, EventArgs e)
        {
            if (EsTransferenciaSegurosMercantil())
            {
                ConfigurarCampoTransferenciaSeguros();
                return;
            }

            if (txtTranferencia.Text == "XXXX-XXXX-XXXX-XXXX")
            {
                txtTranferencia.Text = ""; // Limpiamos la caja por completo
                txtTranferencia.ForeColor = System.Drawing.Color.Black; // Volvemos al color normal
            }
        }
        //private async void CargarCajasEnCombo()
        //{
        //    try
        //    {
        //        var listaCajas = await _logicaCashea.ListarCajasPos();

        //        if (listaCajas != null && listaCajas.Count > 0)
        //        {
        //            cmbCajasCashea.DataSource = listaCajas;
        //            cmbCajasCashea.DisplayMember = "Name"; // Lo que ve el cajero
        //            cmbCajasCashea.ValueMember = "Uuid";   // El ID que usaremos para el pago
        //        }
        //        else
        //        {
        //            MessageBox.Show("No se encontraron cajas configuradas para este comercio.",
        //                            "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Error al cargar cajas: {ex.Message}");
        //    }
        //}

        //private void CbxBancoRecp_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (CbxBancoRecp.SelectedValue.ToString() == "112" || CbxBancoRecp.Text == "SEGUROS MERCANTIL")
        //    {
        //        //if (TB_CAORDSER.OrSer_Status == "004") //por pagar
        //        //{

        //        //}
        //        //else
        //        //{

        //        //    _FrmMensajes.co = 2;
        //        //    _FrmMensajes.avisomensaje("No se permite utilizar SEGUROS MERCANTIL en ordenes abonadas");
        //        //    _FrmMensajes.ShowDialog();


        //        //}
        //    }

        //}

        //Para Probar los reportes

        //private void button1_Click_1(object sender, EventArgs e)
        //{
        //    string concat = TB_CAORDSER.Cod_Sucursal + TB_CAORDSER.NumOrdserv + TB_CAORDSER.Revision;
        //    _FrmMostrarReporte.setParametros(concat);
        //    _FrmMostrarReporte.ConfigRep(true, true);

        //    if (_D_DetalleOrden.ParametroImpresion() == "1") // Si el parametro de impresion es 1 entonces imprime el reporte 
        //    {
        //        _FrmMostrarReporte.imprimir();

        //    }
        //    else
        //    {
        //        _FrmMostrarReporte.ShowDialog();

        //    }
        //}

        //private void button2_Click(object sender, EventArgs e)
        //{
        //    string concat = TB_CAORDSER.Cod_Sucursal + TB_CAORDSER.NumOrdserv + TB_CAORDSER.Revision;

        //    _FrmMostrarReporte.setParametros(concat);
        //    _FrmMostrarReporte.ConfigRep(true, false);

        //    if (_D_DetalleOrden.ParametroImpresion() == "1") // Si el parametro de impresion es 1 entonces imprime el reporte 
        //    {
        //        _FrmMostrarReporte.imprimir();

        //    }
        //    else
        //    {
        //        _FrmMostrarReporte.ShowDialog();

        //    }
        //}
    }
}