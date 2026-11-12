using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaLogica.Inicio_Logica;
using CapaLogica.Colores_Logica;
using CapaDatos.Inicio_Datos;
using EnvioPagoMovil;
using CapaDatos.DetalleOrden_Datos;
using CapaEntidades;
using CapaDatos.Anulacion;
using CapaLogica.CierreCaja_Logica;
using CapaDatos.ListaOrdenes_Datos;
using CapaDatos.TasaDia_Datos;
using CapaLogica.CargarOrdenes;

namespace CapaVisual_Login
{
    public partial class FrmPrincipal : Form, IMessageFilter
    {
        public FrmPrincipal()
        {
            InitializeComponent();

            // Atajo F2 / Ctrl+F2 -> Marcar asistencia (ver PreFilterMessage).
            // Se usa un filtro de mensajes porque las pantallas de la aplicacion se
            // hospedan dentro de PnlListadoOrdenes y KeyPreview no recibe sus teclas.
            // Se retira en FrmPrincipal_FormClosed.
            Application.AddMessageFilter(this);
        }

        private const int WM_KEYDOWN = 0x0100;

        /// <summary>
        /// Atajo de teclado para registrar asistencia sin esperar a que la validacion
        /// lo exija:
        ///   F2      -> abre FrmAsistencia (excepto en la pantalla de carga de ordenes
        ///              y en celdas de grilla, donde F2 ya tiene otro uso).
        ///   Ctrl+F2 -> abre FrmAsistencia desde cualquier pantalla.
        /// </summary>
        public bool PreFilterMessage(ref System.Windows.Forms.Message m)
        {
            if (m.Msg != WM_KEYDOWN)
                return false;

            if ((Keys)m.WParam.ToInt32() != Keys.F2)
                return false;

            // Solo con el formulario principal como ventana activa: si hay un dialogo
            // modal abierto (FrmMensajes, FrmClaveGerente, ...) se ignora la tecla.
            if (Form.ActiveForm != this)
                return false;

            bool conCtrl = (Control.ModifierKeys & Keys.Control) == Keys.Control;

            if (!conCtrl)
            {
                Control foco = ObtenerControlConFoco();

                // Se recorre la cadena de padres porque el foco puede estar en el
                // control de edicion de una celda o dentro de una pantalla hospedada.
                for (Control c = foco; c != null; c = c.Parent)
                {
                    // F2 sobre una celda del DataGridView inicia la edicion.
                    if (c is DataGridView)
                        return false;

                    // En Cargar Orden F2 ya se usa para buscar cliente / articulo.
                    if (c is FrmCargarOrden)
                        return false;
                }
            }

            MostrarFormularioAsistencia();
            return true; // consume la tecla para que no llegue al control
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr GetFocus();

        /// <summary>
        /// Control que realmente tiene el foco del teclado. No sirve
        /// Form.ActiveControl porque las pantallas se hospedan en un Panel
        /// (los Panel no son ContainerControl) y la cadena se cortaria ahi.
        /// </summary>
        private static Control ObtenerControlConFoco()
        {
            IntPtr hWnd = GetFocus();
            if (hWnd == IntPtr.Zero)
                return null;

            return Control.FromHandle(hWnd);
        }

        /// <summary>
        /// Abre FrmAsistencia en modal. Si ya esta abierto, solo lo trae al frente.
        /// </summary>
        private void MostrarFormularioAsistencia()
        {
            foreach (Form abierto in Application.OpenForms)
            {
                if (abierto is FrmAsistencia)
                {
                    abierto.Activate();
                    return;
                }
            }

            using (var frmAsistencia = new FrmAsistencia())
            {
                frmAsistencia.ShowDialog(this);
            }
        }

        //**** Instancias******
        FrmListaOrdenes _FrmListaOrdenes = new FrmListaOrdenes();
        FrmInicio _FrmInicio = new FrmInicio();
        FrmMensajes _FrmMensajes = new FrmMensajes();
        FrmConfiguracion _FrmConfiguracion = new FrmConfiguracion();
        FrmRepContratGart _FrmRepContrat = new FrmRepContratGart();
        FrmFacturacion _FrmFacturacion = new FrmFacturacion();
        FrmRepProSinPag _FrmRepProSinPaq = new FrmRepProSinPag();
        FrmRepOrden _FrmRepOrden = new FrmRepOrden();
        FrmRepOrdenTContact _FrmRepOrdenTContact = new FrmRepOrdenTContact();
        FrmRepNotaDev _FrmRepNotaDev = new FrmRepNotaDev();
        FrmMostrarReporte frmMostrar = new FrmMostrarReporte();
        D_Inicio _D_Inicio = new D_Inicio();
        L_Colores _L_Colores = new L_Colores();
        FrmPagoMovil _FrmPagoMovil = new FrmPagoMovil();
        FrmListaFactura _FrmListaFactura = new FrmListaFactura();
        D_Anulacion _D_Anulacion = new D_Anulacion();
        FrmCargarOrden _FrmCargarOrden = new FrmCargarOrden();
        FrmCierredeCaja _FrmCierreDeCaja = new FrmCierredeCaja();
        FrmTasaDia _FrmTasaDia = new FrmTasaDia();
        FrmPrueba _frmPrueba = new FrmPrueba();
        FrmReimpresionDocumentos _FrmReimpresionDocumentos = new FrmReimpresionDocumentos();
        FrmPromoCasada _FrmPromoCasada = new FrmPromoCasada();
        private L_Articulo _L_Articulo = new L_Articulo();

        private D_DetalleOrden _D_DetalleOrden = new D_DetalleOrden();
        public bool osc;
        public string mostrarclientes;
        private string mensaje = "";
        bool menuUtilitariosExpandido = false;

        //L_CierreCaja _L_CierreCaja = new L_CierreCaja();
        private L_CierreCaja _L_CierreCaja = new L_CierreCaja();
        private D_ListaOrdenes _D_ListaOrdenes = new D_ListaOrdenes();
        private D_TasaSecuencia _D_TasaSecuencia = new D_TasaSecuencia();
        string Sucursal;

        private FrmClaveGerente _FrmClaveGerente = new FrmClaveGerente();

        //public void addformulario(Form formulario)
        //{
        //    if (formulario == null) throw new ArgumentNullException(nameof(formulario));

        //    formulario.TopLevel = false;
        //    formulario.FormBorderStyle = FormBorderStyle.None;
        //    formulario.Dock = DockStyle.Fill;

        //    PnlListadoOrdenes.Controls.Clear();
        //    PnlListadoOrdenes.Controls.Add(formulario);
        //    formulario.Show();
        //    formulario.BringToFront();
        //}

        public void addformulario(Form F)
        {
            F.TopLevel = false;
            this.PnlListadoOrdenes.Controls.Add(F);
            F.Show();
            F.BringToFront();
            return;

        }

        public void addformularioCargaOrdenes(Form F)
        {
            F.TopLevel = false;

            // Establecer la ubicación y el tamaño del formulario
            F.Location = new Point(50, 50); // Coordenadas
            F.Size = new Size(1472, 1168); // Tamaño

            // Agregar el formulario al panel y mostrarlo
            this.PnlListadoOrdenes.Controls.Add(F);
            F.Show();
            F.BringToFront();
        }

        //public void addformularioCargaOrdenes(Form formulario)
        //{
        //    if (formulario == null) throw new ArgumentNullException(nameof(formulario));

        //    formulario.TopLevel = false;
        //    formulario.FormBorderStyle = FormBorderStyle.None;
        //    formulario.Dock = DockStyle.None;
        //    formulario.Location = new Point(50, 50); // Coordenadas
        //    formulario.Size = new Size(1472, 1168); // Tamaño

        //    PnlListadoOrdenes.Controls.Clear();
        //    PnlListadoOrdenes.Controls.Add(formulario);
        //    formulario.Show();
        //    formulario.BringToFront();
        //}

        private void BtnInicio_Click_1(object sender, EventArgs e)
        {


            pnlUtilitarios.Visible = false;

            System.Drawing.Color col2 = System.Drawing.ColorTranslator.FromHtml("#257b78");
            System.Drawing.Color col4 = System.Drawing.ColorTranslator.FromHtml("#2f6b64");
            System.Drawing.Color col3 = System.Drawing.ColorTranslator.FromHtml(" #07a79b");

            if (this.BackColor == col2)
            {
                BtnInicio.BackColor = Color.FromArgb(4, 185, 166);
                btnconfiguracion.BackColor = col2;
                BtnListadoOrdenes.BackColor = col2;
                btnClienteEspera.BackColor = col2;
                btnPagoMovil.BackColor = col2;
                btnListaFactura.BackColor = col2;
                btnCargarOrdenes.BackColor = col2;
            }
            else
            {
                BtnInicio.BackColor = Color.FromArgb(4, 185, 166);
                btnconfiguracion.BackColor = Color.White;
                BtnListadoOrdenes.BackColor = Color.White;
                btnClienteEspera.BackColor = Color.White;
                btnPagoMovil.BackColor = Color.White;
                btnListaFactura.BackColor = Color.White;
                btnCargarOrdenes.BackColor = Color.White;
                btnUtilitarios.BackColor = Color.White;
                btnPromoCasada.BackColor = Color.White;
            }




            if (_FrmConfiguracion.Signal == "yes")
            {
                if (this.BackColor == col2)
                {
                    ActualizacionInicio();
                    _FrmInicio.ConfigOscuro(col2, col3, col4);
                }

                else
                {

                    ActualizacionInicio();
                }
            }

            else
            {
                _FrmInicio.Actualizar_Tasas();
                PnlListadoOrdenes.Controls.Clear();
                addformulario(_FrmInicio);
                _FrmInicio.Actualizar_UltimaVenta_VentasDia();
            }

            if (menuUtilitariosExpandido)
                ContraerMenuUtilitarios();

        }

        private void BtnListadoOrdenes_Click(object sender, EventArgs e)
        {
            _FrmInicio.Actualizar_Tasas(); 
            pnlUtilitarios.Visible = false;

            System.Drawing.Color col2 = System.Drawing.ColorTranslator.FromHtml("#257b78");



            if (this.BackColor == col2)
            {
                BtnListadoOrdenes.BackColor = Color.FromArgb(4, 185, 166);
                BtnInicio.BackColor = col2;
                btnconfiguracion.BackColor = col2;
                btnClienteEspera.BackColor = col2;
                btnPagoMovil.BackColor = col2;
                btnListaFactura.BackColor = col2;
                btnCargarOrdenes.BackColor = col2;
            }
            else
            {
                BtnListadoOrdenes.BackColor = Color.FromArgb(4, 185, 166);
                BtnInicio.BackColor = Color.White;
                btnconfiguracion.BackColor = Color.White;
                btnClienteEspera.BackColor = Color.White;
                btnPagoMovil.BackColor = Color.White;
                btnListaFactura.BackColor = Color.White;
                btnCargarOrdenes.BackColor = Color.White;
                btnUtilitarios.BackColor = Color.White;
                btnPromoCasada.BackColor = Color.White;
            }

            DateTime currentDate = _D_Inicio.DiaActivo();
            string formattedDate = currentDate.ToString("yyyyMMdd");

            if (DateTime.Now.Date < currentDate.Date)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("El día activo es mayor a la fecha de hoy");
                _FrmMensajes.ShowDialog();
                return;
            }

            //**** Se creo una nueva Funcion para validar la Asistencia 
            if (!_L_CierreCaja.BuscoAsistencia3(DateTime.Now.ToString("yyyyMMdd"), mostrarPregunta, mostrarError, mostrarErrorAsistencia: mostrarErrorAsistencia))
                return;

            //if (!ValidarConfirmacionDivisas())
            //{
            //    return;
            //}
            //if (!ValidarRecepTrnSol())
            //{
            //    return;
            //}

            string bloqFacturacion = _D_DetalleOrden.TB_PARAMETRO("FactEliminada");

            if (bloqFacturacion == "0")
            {
                PnlListadoOrdenes.Controls.Clear();
                addformulario(_FrmListaOrdenes);
                Focus();
                //_FrmListaOrdenes.cerrar();
                //_FrmListaOrdenes.ListadoOrdenosRebot();

                string Sucursal = _D_DetalleOrden.TB_PARAMETRO("SucursalId");
                _D_Anulacion.CaragarAuditor(Sucursal, "010", TB_USUARIO.COD_EMPLEADO, "Entrada a ventas pendientes");
            }
            else
            {
                mensaje = "Se eliminaron registros de la base de datos, comuníquese con el Departamento de sistemas";
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje(mensaje);
                _FrmMensajes.StartPosition = FormStartPosition.Manual; // Permite posicionarlo manualmente
                _FrmMensajes.Location = new System.Drawing.Point(600, 300); // Coordenadas específ
                _FrmMensajes.ShowDialog();
            }

            if (menuUtilitariosExpandido)
                ContraerMenuUtilitarios();
        }

        private void FrmPrincipal_Load_1(object sender, EventArgs e)
        {
            Sucursal = _D_DetalleOrden.TB_PARAMETRO("SucursalId");

            BtnInicio.PerformClick();
            string dia = (DateTime.UtcNow.ToShortDateString());
            string DiaActivo = _D_Inicio.DiaActivo().ToShortDateString();
            LblFechday.Text = DiaActivo;
            Btnosc.Visible = true;
            BtnClaro.Visible = false;

            string PMAutomatico = _D_DetalleOrden.TB_PARAMETRO("PMAutomatico");
            if (Envio.validarPermisos() == true && PMAutomatico  == "1")
            {
                
                btnPagoMovil.Visible = true;
                pictBoxPagoMovil.Visible = true;
            }
            else
            {
                btnPagoMovil.Visible = false;
                pictBoxPagoMovil.Visible = false;
                
                //Solo Para homologar
                //btnPagoMovil.Visible = true;
                //pictBoxPagoMovil.Visible = true;
            }
            lblUsuario.Text = TB_USUARIO.USER_NOMBRE + " " + TB_USUARIO.USER_APELLIDO;
        }


        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            //this.Close();
            string Sucursal = _D_DetalleOrden.TB_PARAMETRO("SucursalId");
            _D_Anulacion.CaragarAuditor(Sucursal, "002", TB_USUARIO.COD_EMPLEADO, "Cerrar Sesión (Salida del Sistema)");

            Application.Exit();

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void Btnosc_Click(object sender, EventArgs e)
        {
          

            L_Colores.Oscuro = true;
            L_Colores.Claro = false;
            osc = true;

            //En esta funcion se configuran los colores para el fondo y para grid de listado de ordenes 
            //col 1 es blanco, col 2 es azul agua oscuro, col 3 es azul agua claro 
            System.Drawing.Color col1 = System.Drawing.ColorTranslator.FromHtml("#ffffff");
            System.Drawing.Color col2 = System.Drawing.ColorTranslator.FromHtml("#257b78");
            GbxMenuPrincipal.BackColor = col2;
            System.Drawing.Color col4 = System.Drawing.ColorTranslator.FromHtml("#2f6b64");
            System.Drawing.Color col3 = System.Drawing.ColorTranslator.FromHtml("#07a79b");
            //col 5 es Noble Black, col6 es Nordic Noir
            System.Drawing.Color col5 = System.Drawing.ColorTranslator.FromHtml("#1c2422");
            System.Drawing.Color col6 = System.Drawing.ColorTranslator.FromHtml("#003536");


            _FrmInicio.ConfigOscuro(col2, col3, col4);
            _FrmListaOrdenes.FormatoDataGrid2(col2, col3, col4);
            _FrmConfiguracion.FormatoConfig2(col2, col3, col4);
            _FrmFacturacion.FormatoFacturacion2(col2, col3, col4);
            _FrmListaFactura.FormatoDataGrid_Oscuro_ListaFact(col2, col3, col4);
            //_FrmCargarOrden.FormatoDataGrid_Oscuro_Dgv_Tap3_Articulo(col2, col3, col4);
            _FrmCierreDeCaja.FormatoOsc(col1, col3, col5, col6);
            _FrmCargarOrden.FormatoOscuro(col2, col3, col4);
            _FrmPromoCasada.FormatoOsc(col1, col3, col2, col6, col4);

            BtnListadoOrdenes.BackColor = col2;
            BtnInicio.BackColor = col2;
            btnconfiguracion.BackColor = col2;
            btnClienteEspera.BackColor = col2;
            btnListaFactura.BackColor = col2;
            btnPagoMovil.BackColor = col2;
            btnCargarOrdenes.BackColor = col2;
            btnUtilitarios.BackColor = col2;
            btnPromoCasada.BackColor = col2;

            BtnInicio.ForeColor = Color.White;
            BtnListadoOrdenes.ForeColor = Color.White;
            btnClienteEspera.ForeColor = Color.White;
            btnconfiguracion.ForeColor = Color.White;
            LblFechday.ForeColor = Color.White;
            btnListaFactura.ForeColor = Color.White;
            btnPagoMovil.ForeColor = Color.White;
            btnCargarOrdenes.ForeColor = Color.White;
            BackColor = col2;
            button2.ForeColor = Color.White;
            btnUtilitarios.ForeColor = Color.White;
            btnPromoCasada.ForeColor = Color.White;

            //FrmListaOrdenes frmListaOrdenes = new FrmListaOrdenes();
            //frmListaOrdenes.BackColor = col2;

            //_FrmListaOrdenes.EstructuraGrid();
            foreach (var form in Application.OpenForms.Cast<Form>())
            {
                form.BackColor = col2;
            }

            Btnosc.Visible = false;
            BtnClaro.Visible = true;

            // Cambiar iconos a color oscuro
            PicBoxInicClaro.Visible = false;
            PicBoxClientClaro.Visible = false;
            PicBoxCargaOrdenClaro.Visible = false;
            PicBoxListClaro.Visible = false;
            PicBoxConfigClaro.Visible = false;
            pictBoxPagoMovil.Visible = false;
            pictBoxListaFactura.Visible = false;

            PicBoxInicOsc.Visible = true;
            PicBoxListOsc.Visible = true;
            PicBoxClientOsc.Visible = true;
            PicBoxCargaOrdenOsc.Visible = true;
            PicBoxConfigOsc.Visible = true;
           // pictBoxPagoMovilOsc.Visible = true;
            pictureBox2.Visible = true;

            pictureBox6.Visible = true;
            pictureBox5.Visible = false;
            pictBoxUtilitarioOscuro.Visible = true;
            pictureBox3.Visible = false;

            string PMAutomatico = _D_DetalleOrden.TB_PARAMETRO("PMAutomatico");
            if (Envio.validarPermisos() == true && PMAutomatico == "1")
            {
                btnPagoMovil.Visible = true;
                pictBoxPagoMovilOsc.Visible = true;
            }
            else
            {
                btnPagoMovil.Visible = false;
                pictBoxPagoMovilOsc.Visible = false;
            }
        }

        private void 
            BtnClaro_Click(object sender, EventArgs e)
        {
            //En esta funcion se configuran los colores para el fondo y para grid de listado de ordenes 
            //col 1 es blanco, col 3 es azul agua claro 

            L_Colores.Claro = true;
            L_Colores.Oscuro = false;
            System.Drawing.Color col1 = System.Drawing.ColorTranslator.FromHtml("#ffffff");
            System.Drawing.Color col3 = System.Drawing.ColorTranslator.FromHtml(" #07a79b");
            System.Drawing.Color col5 = System.Drawing.ColorTranslator.FromHtml("#1c2422");
            GbxMenuPrincipal.BackColor = col1;
            BackColor = col1;

            BtnListadoOrdenes.BackColor = Color.White;
            BtnInicio.BackColor = Color.White;
            btnconfiguracion.BackColor = Color.White;
            btnClienteEspera.BackColor = Color.White;
            btnListaFactura.BackColor = Color.White;
            btnPagoMovil.BackColor = Color.White;
            btnCargarOrdenes.BackColor = Color.White;
            btnPromoCasada.ForeColor = Color.Black;
            button2.ForeColor = Color.Black;
            BtnInicio.ForeColor = Color.Black;
            BtnListadoOrdenes.ForeColor = Color.Black;
            btnClienteEspera.ForeColor = Color.Black;
            btnconfiguracion.ForeColor = Color.Black;
            LblFechday.ForeColor = Color.Black;
            btnListaFactura.ForeColor = Color.Black;
            btnPagoMovil.ForeColor = Color.Black;
            btnCargarOrdenes.ForeColor = Color.Black;
            btnUtilitarios.ForeColor = Color.Black;
            btnUtilitarios.BackColor = Color.White;
            btnPromoCasada.BackColor = Color.White;

            _FrmInicio.ConfigClara(col1, col3);
            _FrmListaOrdenes.FormatoDataGrid1(col1, col3);
            _FrmConfiguracion.FormatoConfig1(col1, col3);
            _FrmFacturacion.FormatoFacturacion1(col1, col3);
            _FrmListaFactura.FormatoDataGrid_Claro_ListaFact(col1, col3);
            _FrmCargarOrden.FormatoDataGrid_Claro_Dgv_Tap3_Articulo(col1, col3);
            _FrmCargarOrden.FormatoOscuro(col1, col3, col1);
            _FrmCierreDeCaja.FormatoClaro(col1, col3, col5);
            _FrmPromoCasada.FormatoClaro(col1, col3, col5);

            //_FrmListaOrdenes.EstructuraGrid();
            foreach (var form in Application.OpenForms.Cast<Form>())
            {
                form.BackColor = col1;

            }

            Btnosc.Visible = true;
            BtnClaro.Visible = false;



            // Cambiar iconos a color claro
            PicBoxInicClaro.Visible = true;
            PicBoxClientClaro.Visible = true;
            PicBoxCargaOrdenClaro.Visible = true;
            PicBoxListClaro.Visible = true;
            PicBoxConfigClaro.Visible = true;
            //pictBoxPagoMovil.Visible = true;
            pictBoxListaFactura.Visible = true;

            PicBoxInicOsc.Visible = false;
            PicBoxListOsc.Visible = false;
            PicBoxClientOsc.Visible = false;
            PicBoxCargaOrdenOsc.Visible = false;
            PicBoxConfigOsc.Visible = false;
            //pictBoxPagoMovil.Visible = false;
            pictureBox2.Visible = false;
            pictureBox6.Visible = false;  
            pictureBox5.Visible = true;
            pictureBox3.Visible = true;
            pictBoxUtilitarioOscuro.Visible = false;

            string PMAutomatico = _D_DetalleOrden.TB_PARAMETRO("PMAutomatico");
            if (Envio.validarPermisos() == true && PMAutomatico == "1")
            {
                btnPagoMovil.Visible = true;
                pictBoxPagoMovil.Visible = true;
            }
            else
            {
                btnPagoMovil.Visible = false;
                pictBoxPagoMovil.Visible = false;
            }

        }

        private void btnconfiguracion_Click(object sender, EventArgs e)
        {
            pnlUtilitarios.Visible = false;

            System.Drawing.Color col2 = System.Drawing.ColorTranslator.FromHtml("#257b78");
            if (this.BackColor == col2)
            {
                btnconfiguracion.BackColor = Color.FromArgb(4, 185, 166);
                BtnInicio.BackColor = col2;
                BtnListadoOrdenes.BackColor = col2;
                btnClienteEspera.BackColor = col2;
                btnPagoMovil.BackColor = col2;
                btnListaFactura.BackColor = col2;
                btnCargarOrdenes.BackColor = col2;
                btnUtilitarios.BackColor = col2;
                btnPromoCasada.BackColor = col2;
            }
            else
            {
                btnconfiguracion.BackColor = Color.FromArgb(4, 185, 166);
                BtnInicio.BackColor = Color.White;
                BtnListadoOrdenes.BackColor = Color.White;
                btnClienteEspera.BackColor = Color.White;
                btnPagoMovil.BackColor = Color.White;
                btnListaFactura.BackColor = Color.White;
                btnCargarOrdenes.BackColor = Color.White;
                btnUtilitarios.BackColor = Color.White;
                btnPromoCasada.BackColor = Color.White;
            }


            if (menuUtilitariosExpandido)
                ContraerMenuUtilitarios();


            PnlListadoOrdenes.Controls.Clear();
            addformulario(_FrmConfiguracion);
            Focus();

        }


        public void ActualizacionInicio()
        {


            System.Drawing.Color col2 = System.Drawing.ColorTranslator.FromHtml("#257b78");
            System.Drawing.Color col4 = System.Drawing.ColorTranslator.FromHtml("#2f6b64");
            System.Drawing.Color col3 = System.Drawing.ColorTranslator.FromHtml(" #07a79b");
            _FrmInicio.Close();
            FrmInicio pp = new FrmInicio();




            if (this.BackColor == col2)
            {
                pp.ConfigOscuro(col2, col3, col4);
            }
            addformulario(pp);

            if (mostrarclientes == "yes")
            {
                pp.MostrarPnlClientesESpera();

            }
            mostrarclientes = "no";
            Focus();




        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click_2(object sender, EventArgs e)
        {

            _FrmRepContrat.setParametros("01300000030");
            _FrmRepContrat.ConfigRep();
            _FrmRepContrat.ShowDialog();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            System.Drawing.Color col2 = System.Drawing.ColorTranslator.FromHtml("#257b78");
            System.Drawing.Color col4 = System.Drawing.ColorTranslator.FromHtml("#2f6b64");
            System.Drawing.Color col3 = System.Drawing.ColorTranslator.FromHtml(" #07a79b");


            if (_FrmConfiguracion.Signal == "yes")
            {
                if (this.BackColor == col2)
                {
                    ActualizacionInicio();
                    _FrmInicio.ConfigOscuro(col2, col3, col4);
                }

                else
                {

                    ActualizacionInicio();
                }
            }

            else
            {
                PnlListadoOrdenes.Controls.Clear();
                addformulario(_FrmInicio);

            }

        }

        private void btnClienteEspera_Click(object sender, EventArgs e)
        {
            _FrmInicio.Actualizar_Tasas(); 
            pnlUtilitarios.Visible = false; 
            
            System.Drawing.Color col2 = System.Drawing.ColorTranslator.FromHtml("#257b78");
            System.Drawing.Color col4 = System.Drawing.ColorTranslator.FromHtml("#2f6b64");
            System.Drawing.Color col3 = System.Drawing.ColorTranslator.FromHtml(" #07a79b");

            if (this.BackColor == col2)
            {
                btnClienteEspera.BackColor = Color.FromArgb(4, 185, 166);
                btnconfiguracion.BackColor = col2;
                BtnInicio.BackColor = col2;
                BtnListadoOrdenes.BackColor = col2;
                btnPagoMovil.BackColor = col2;
                btnListaFactura.BackColor = col2;
                btnCargarOrdenes.BackColor = col2;
                btnUtilitarios.BackColor = col2;
            }
            else
            {
                btnClienteEspera.BackColor = Color.FromArgb(4, 185, 166);
                btnconfiguracion.BackColor = Color.White;
                BtnInicio.BackColor = Color.White;
                BtnListadoOrdenes.BackColor = Color.White;
                btnPagoMovil.BackColor = Color.White;
                btnListaFactura.BackColor = Color.White;
                btnCargarOrdenes.BackColor = Color.White;
                btnUtilitarios.BackColor = Color.White;
                btnPromoCasada.BackColor = Color.White;
            }

            // _FrmClienteEspera.ShowDialog();





            if (_FrmConfiguracion.Signal == "yes")
            {
                mostrarclientes = "yes";
                ActualizacionInicio();

            }
            else
            {
                addformulario(_FrmInicio);
                _FrmInicio.MostrarPnlClientesESpera();


            }

            if (menuUtilitariosExpandido)
                ContraerMenuUtilitarios();


        }

        private void label46_Click(object sender, EventArgs e)
        {


        }

        private void BtnMinimizar_Click(object sender, EventArgs e)
        {
            // Para minimizar Caronipos
            this.WindowState = FormWindowState.Minimized;
        }

        private void button1_Click_3(object sender, EventArgs e)
        {
          
        }

        private void button1_Click_4(object sender, EventArgs e)
        {
           
        }

        private void button1_Click_5(object sender, EventArgs e)
        {
           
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

        private void btnPagoMovil_Click(object sender, EventArgs e)
        {
            pnlUtilitarios.Visible = false; 
            System.Drawing.Color col2 = System.Drawing.ColorTranslator.FromHtml("#257b78");

            if (this.BackColor == col2)
            {
                btnPagoMovil.BackColor = Color.FromArgb(4, 185, 166);
                BtnListadoOrdenes.BackColor = col2;
                BtnInicio.BackColor = col2;
                btnconfiguracion.BackColor = col2;
                btnClienteEspera.BackColor = col2;
                btnListaFactura.BackColor = col2;
                btnCargarOrdenes.BackColor = col2;
                btnUtilitarios.BackColor = col2;
            }
            else
            {
                btnPagoMovil.BackColor = Color.FromArgb(4, 185, 166);
                BtnInicio.BackColor = Color.White;
                btnconfiguracion.BackColor = Color.White;
                btnClienteEspera.BackColor = Color.White;
                BtnListadoOrdenes.BackColor = Color.White;
                btnListaFactura.BackColor = Color.White;
                btnCargarOrdenes.BackColor = Color.White;
                btnUtilitarios.BackColor = Color.White;
                btnPromoCasada.BackColor = Color.White;
            }

            DateTime currentDate = _D_Inicio.DiaActivo();
            string formattedDate = currentDate.ToString("yyyyMMdd");

            if (DateTime.Now.Date < currentDate.Date)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("El día activo es mayor a la fecha de hoy");
                _FrmMensajes.ShowDialog();
                return;
            }

            //if (!_L_CierreCaja.ObtieneAsistenciaPendiente(formattedDate, TB_USUARIO.COD_USR))
            //{
            //    _FrmMensajes.co = 2;
            //    _FrmMensajes.avisomensaje("Debe marcar asistencia para el día activo");
            //    _FrmMensajes.StartPosition = FormStartPosition.Manual; // Permite posicionarlo manualmente
            //    _FrmMensajes.Location = new System.Drawing.Point(600, 300); // Coordenadas específ
            //    _FrmMensajes.ShowDialog();
            ////if (!_L_CierreCaja.ObtieneAsistenciaPendiente(formattedDate, TB_USUARIO.COD_USR))
            ////{
            ////    _FrmMensajes.co = 2;
            ////    _FrmMensajes.avisomensaje("Debe marcar asistencia para el día activo");
            ////    _FrmMensajes.StartPosition = FormStartPosition.Manual; // Permite posicionarlo manualmente
            ////    _FrmMensajes.Location = new System.Drawing.Point(600, 300); // Coordenadas específ
            ////    _FrmMensajes.ShowDialog();
            ////    return;
            ////}

            //**** Se creo una nueva Funcion para validar la Asistencia 
            if (!_L_CierreCaja.BuscoAsistencia(DateTime.Now.ToString("yyyyMMdd"), mostrarPregunta, mostrarError, mostrarErrorAsistencia: mostrarErrorAsistencia))
                return;

            if (menuUtilitariosExpandido)
                ContraerMenuUtilitarios();

            PnlListadoOrdenes.Controls.Clear();
            addformulario(_FrmPagoMovil);
            _FrmPagoMovil.btnlupa_Click_1(this, EventArgs.Empty);
            Focus();
        }

        private void btnListaFactura_Click(object sender, EventArgs e)
        {
            _FrmInicio.Actualizar_Tasas(); 
            pnlUtilitarios.Visible = false; 
            System.Drawing.Color col2 = System.Drawing.ColorTranslator.FromHtml("#257b78");

            //DateTime currentDate = _D_Inicio.DiaActivo();
            //string formattedDate = currentDate.ToString("yyyyMMdd");

            //if (!_L_CierreCaja.ObtieneAsistenciaPendiente(formattedDate, TB_USUARIO.COD_USR))
            //{
            //    _FrmMensajes.co = 2;
            //    _FrmMensajes.avisomensaje("Debe marcar asistencia para el día activo");
            //    _FrmMensajes.StartPosition = FormStartPosition.Manual; // Permite posicionarlo manualmente
            //    _FrmMensajes.Location = new System.Drawing.Point(600, 300); // Coordenadas específ
            //    _FrmMensajes.ShowDialog();
            //    return;
            //}

            if (this.BackColor == col2)
            {
                btnListaFactura.BackColor = Color.FromArgb(4, 185, 166);
                btnconfiguracion.BackColor = Color.FromArgb(4, 185, 166);
                BtnInicio.BackColor = col2;
                BtnListadoOrdenes.BackColor = col2;
                btnClienteEspera.BackColor = col2;
                btnPagoMovil.BackColor = col2;
                btnListaFactura.BackColor = col2;
                btnCargarOrdenes.BackColor = col2;
                btnUtilitarios.BackColor = col2;
                btnPromoCasada.BackColor = col2;


            }
            else
            {
                btnListaFactura.BackColor = Color.FromArgb(4, 185, 166);
                BtnInicio.BackColor = Color.White;
                BtnListadoOrdenes.BackColor = Color.White;
                btnClienteEspera.BackColor = Color.White;
                btnPagoMovil.BackColor = Color.White;
                btnListaFactura.BackColor = Color.White;
                btnCargarOrdenes.BackColor = Color.White;
                btnUtilitarios.BackColor = Color.White;
                btnPromoCasada.BackColor = Color.White;
            }


            //**** Se creo una nueva Funcion para validar la Asistencia 
            if (!_L_CierreCaja.BuscoAsistencia(DateTime.Now.ToString("yyyyMMdd"), mostrarPregunta, mostrarError, mostrarErrorAsistencia: mostrarErrorAsistencia))
                return;


            if (menuUtilitariosExpandido)
                ContraerMenuUtilitarios();

            PnlListadoOrdenes.Controls.Clear();
            addformulario(_FrmListaFactura);
            Focus();

        }

        private void btnCargarOrdenes_Click(object sender, EventArgs e)
        {
            if (!_L_CierreCaja.BuscoAsistencia(DateTime.Now.ToString("yyyyMMdd"), mostrarPregunta, mostrarError, mostrarErrorAsistencia: mostrarErrorAsistencia))
                return;
                DataTable VerificaFechaHoraEnvio = _D_Inicio.VerificaFechaHoraEnvio(_D_Inicio.DiaActivo());

            string status = string.Empty; // Valor por defecto

            // 1. Validamos que la tabla no sea nula y que tenga al menos una fila
            if (VerificaFechaHoraEnvio != null && VerificaFechaHoraEnvio.Rows.Count > 0)
            {
                // 2. Validamos que la celda no sea nula antes de convertir a String
                if (VerificaFechaHoraEnvio.Rows[0][0] != DBNull.Value)
                {
                    status = VerificaFechaHoraEnvio.Rows[0][0].ToString();
                }
            }

            if (_D_DetalleOrden.TB_PARAMETRO("AmbDesarrollo") == "0")
            {

                // Ahora ya puedes usar 'status' sin miedo a que truene el código
                if (!string.IsNullOrEmpty(status))
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("Tiene ordenes pendientes por enviar");
                _FrmMensajes.ShowDialog();
                return;
                // Aquí pones tu switch o tus if de los bloqueos...
                //if (status == "BLOQUEO POR ENVIO")
                //{
                //    _FrmMensajes.co = 2;
                //    _FrmMensajes.avisomensaje("Ya transcurrió el tiempo máximo de espera para el envío de ordenes\nDebe enviar las ordenes pendientes desde EPOS al laboratorio para desbloquear el sistema");
                //    _FrmMensajes.ShowDialog();
                //    //MessageBox.Show("Ya transcurrió el tiempo máximo de espera para el envío de ordenes\nDebe enviar las ordenes pendientes desde EPOS al laboratorio para desbloquear el sistema",
                //    //                "Sistema Bloqueado por Envío en Epos",
                //    //                MessageBoxButtons.OK,
                //    //                MessageBoxIcon.Information,
                //    //                MessageBoxDefaultButton.Button1);
                //}
                //else if (status == "BLOQUEO POR FAX")
                //{
                //    _FrmMensajes.co = 2;
                //    _FrmMensajes.avisomensaje("Ya transcurrió el tiempo máximo de espera para el envío de ordenes\nDebe enviar las ordenes pendientes desde el MENÚ DE APLICACIONES al laboratorio para desbloquear el sistema");
                //    _FrmMensajes.ShowDialog(); 
                //    //MessageBox.Show("Ya transcurrió el tiempo máximo de espera para el envío de ordenes\nDebe enviar las ordenes pendientes desde el MENÚ DE APLICACIONES al laboratorio para desbloquear el sistema",
                //    //                "Sistema Bloqueado por envío de Fax Módem",
                //    //                MessageBoxButtons.OK,
                //    //                MessageBoxIcon.Information,
                //    //                MessageBoxDefaultButton.Button1);
                //}
                //else if (status == "BLOQUEO POR ENVIO DE ANULACIONES")
                //{
                //    _FrmMensajes.co = 2;
                //    _FrmMensajes.avisomensaje("Ya transcurrió el tiempo máximo de espera para el envío de anulaciones\nDebe enviar las anulaciones pendientes desde EPOS al laboratorio para desbloquear el sistema");
                //    _FrmMensajes.ShowDialog();

                //    //MessageBox.Show("Ya transcurrió el tiempo máximo de espera para el envío de anulaciones\nDebe enviar las anulaciones pendientes desde EPOS al laboratorio para desbloquear el sistema",
                //    //                "Sistema Bloqueado por Envío de anulaciones en Epos",
                //    //                MessageBoxButtons.OK,
                //    //                MessageBoxIcon.Information,
                //    //                MessageBoxDefaultButton.Button1);
                //}
                //else if (status == "BLOQUEO POR ENVIO DE REVISIONES")
                //{
                //    _FrmMensajes.co = 2;
                //    _FrmMensajes.avisomensaje("Ya transcurrió el tiempo máximo de espera para el envío de revisiones\nDebe enviar las revisiones pendientes desde EPOS al laboratorio para desbloquear el sistema");
                //    _FrmMensajes.ShowDialog();
                //    //MessageBox.Show("Ya transcurrió el tiempo máximo de espera para el envío de revisiones\nDebe enviar las revisiones pendientes desde EPOS al laboratorio para desbloquear el sistema",
                //    //                "Sistema Bloqueado por Envío de revisiones en Epos",
                //    //                MessageBoxButtons.OK,
                //    //                MessageBoxIcon.Information,
                //    //                MessageBoxDefaultButton.Button1);
                //}

            }

            

            

            _FrmInicio.Actualizar_Tasas();
            pnlUtilitarios.Visible = false;
            System.Drawing.Color col2 = System.Drawing.ColorTranslator.FromHtml("#257b78");

            

            if (this.BackColor == col2)
            {
                btnCargarOrdenes.BackColor = Color.FromArgb(4, 185, 166);
                BtnListadoOrdenes.BackColor = col2;
                BtnInicio.BackColor = col2;
                btnconfiguracion.BackColor = col2;
                btnClienteEspera.BackColor = col2;
                btnPagoMovil.BackColor = col2;
                btnListaFactura.BackColor = col2;
                btnUtilitarios.BackColor = col2;
            }
            else
            {
                btnCargarOrdenes.BackColor = Color.FromArgb(4, 185, 166);
                BtnListadoOrdenes.BackColor = Color.White;
                BtnInicio.BackColor = Color.White;
                btnconfiguracion.BackColor = Color.White;
                btnClienteEspera.BackColor = Color.White;
                btnPagoMovil.BackColor = Color.White;
                btnListaFactura.BackColor = Color.White;
                btnUtilitarios.BackColor = Color.White;
                btnPromoCasada.BackColor = Color.White;
            }

           
            DateTime currentDate = _D_Inicio.DiaActivo();
            string formattedDate = currentDate.ToString("yyyyMMdd");
            string StatusTasa = "";
            string StatusSec = "";
            DataSet dsConsTasa = _D_TasaSecuencia.TasaDia(_D_DetalleOrden.TB_PARAMETRO("SucursalId"), _D_Inicio.DiaActivo().ToString("yyyy/MM/dd"));

            for (int x = 0; x < dsConsTasa.Tables[0].Rows.Count; x++)
            {
                StatusTasa = (string)dsConsTasa.Tables[0].Rows[x]["Fecha_Activa_Ppal"];
                StatusSec = (string)dsConsTasa.Tables[0].Rows[x]["Fecha_Activa_PpalSec"];
            }
            if  (_D_DetalleOrden.TB_PARAMETRO("ActivarSecAdia") == "0")
            {
                StatusSec = "SI";
            }


            //if (TB_USUARIO.COD_EMPLEADO != "99999")
            //{
            if (DateTime.Now.Date < currentDate.Date)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("El día activo es mayor a la fecha de hoy");
                _FrmMensajes.ShowDialog();
                return;
            }
         

                if (StatusTasa != "SI" || StatusSec != "SI")
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("Debe actualizar la tasa de las monedas y activación de secuencia diaria");
                    _FrmMensajes.StartPosition = FormStartPosition.Manual; // Permite posicionarlo manualmente
                    _FrmMensajes.Location = new System.Drawing.Point(600, 300); // Coordenadas específ
                    _FrmMensajes.ShowDialog();
                    return;
                }
                else if (DateTime.Now.Date > currentDate.Date)
                {
                    _FrmMensajes.co = 2;
                    _FrmMensajes.avisomensaje("Debe cerrar caja del día anterior para continuar");
                    _FrmMensajes.ShowDialog();
                    return;
                }

                //**** Se creo una nueva Funcion para validar la Asistencia 
                if (!_L_CierreCaja.BuscoAsistencia(DateTime.Now.ToString("yyyyMMdd"), mostrarPregunta,mostrarError, mostrarErrorAsistencia: mostrarErrorAsistencia))
                    return;

                //**********Funcion Vieja validar Asistencia ********************************************
                //if (!_L_CierreCaja.ObtieneAsistenciaPendiente(formattedDate, TB_USUARIO.COD_USR))
                //{
                //    _FrmMensajes.co = 2;
                //    _FrmMensajes.avisomensaje("Debe marcar asistencia para el día activo");
                //    _FrmMensajes.StartPosition = FormStartPosition.Manual; // Permite posicionarlo manualmente
                //    _FrmMensajes.Location = new System.Drawing.Point(600, 300); // Coordenadas específ
                //    _FrmMensajes.ShowDialog();
                //    return;
                //}

                if (!ValidarConfirmacionDivisas())
                {
                    return;
                }
                if (!ValidarRecepTrnSol())
                {
                    return;
                }
            }
            //}
            TB_CAORDSER.Cod_DetVta = "";
            PnlListadoOrdenes.Controls.Clear();
            // Refresca la configuración de consolidados desde TB_CONFIG_SERVICIOSEXTERNOS
            // cada vez que se abre la carga de órdenes (sin reiniciar la aplicación).
            _FrmCargarOrden.CargarConfiguracionConsolidados();
            addformularioCargaOrdenes(_FrmCargarOrden);
            Focus();
            //_FrmListaOrdenes.cerrar();
            //_FrmListaOrdenes.ListadoOrdenosRebot();

            //FrmCargarOrden nuevoFormulario = new FrmCargarOrden();

            // Cargar usando la función que limpia y configura el panel
            //CerrarYRecargarFormulario(nuevoFormulario);

            if (menuUtilitariosExpandido)
                ContraerMenuUtilitarios();

        }

        private void GbxMenuPrincipal_Enter(object sender, EventArgs e)
        {

        }

        private void btnUtilitarios_Click(object sender, EventArgs e)
        {


            if (menuUtilitariosExpandido)
                ContraerMenuUtilitarios();
            else
                ExpandirMenuUtilitarios();

            System.Drawing.Color col2 = System.Drawing.ColorTranslator.FromHtml("#257b78");
            System.Drawing.Color col4 = System.Drawing.ColorTranslator.FromHtml("#2f6b64");
            System.Drawing.Color col3 = System.Drawing.ColorTranslator.FromHtml(" #07a79b");

            if (this.BackColor == col2)
            {
                BtnInicio.BackColor = Color.FromArgb(4, 185, 166);
                btnconfiguracion.BackColor = col2;
                BtnListadoOrdenes.BackColor = col2;
                btnClienteEspera.BackColor = col2;
                btnPagoMovil.BackColor = col2;
                btnListaFactura.BackColor = col2;
                btnCargarOrdenes.BackColor = col2;
                btnUtilitarios.BackColor= col2;
            }
            else
            {
                BtnInicio.BackColor = Color.White;
                btnconfiguracion.BackColor = Color.White;
                BtnListadoOrdenes.BackColor = Color.White;
                btnClienteEspera.BackColor = Color.White;
                btnPagoMovil.BackColor = Color.White;
                btnListaFactura.BackColor = Color.White;
                btnCargarOrdenes.BackColor = Color.White;
                btnPromoCasada.BackColor = Color.White;
                btnUtilitarios.BackColor = Color.FromArgb(4, 185, 166);
            }
        }

        private void ExpandirMenuUtilitarios()
        {
            int desplazamiento = pnlUtilitarios.Height;

            pnlUtilitarios.Visible = true;

            button2.Top += desplazamiento;
            pictureBox4.Top += desplazamiento;

            btnconfiguracion.Top += desplazamiento;
            PicBoxConfigClaro.Top += desplazamiento;

            btnPromoCasada.Top += desplazamiento;
            pictureBox5.Top += desplazamiento;

            menuUtilitariosExpandido = true;
            PicBoxConfigOsc.Top += desplazamiento;
            pictureBox6.Top += desplazamiento;
        }

        private void ContraerMenuUtilitarios()
        {
            int desplazamiento = pnlUtilitarios.Height;

            pnlUtilitarios.Visible = false;

            button2.Top -= desplazamiento;
            pictureBox4.Top -= desplazamiento;

            btnconfiguracion.Top -= desplazamiento;
            PicBoxConfigClaro.Top -= desplazamiento;

            btnPromoCasada.Top -= desplazamiento;
            pictureBox5.Top -= desplazamiento;
            pictureBox6.Top -= desplazamiento;
            PicBoxConfigOsc.Top -= desplazamiento;
            menuUtilitariosExpandido = false;
        }

        private void btnCierredeCaja_Click(object sender, EventArgs e)
        {
            DateTime currentDate = _D_Inicio.DiaActivo();
            string formattedDate = currentDate.ToString("yyyyMMdd");

            //if (TB_USUARIO.COD_EMPLEADO != "99999")
            //{
            //    //Si no tiene asistencia marcada
            //    DataTable dsC = _L_CierreCaja.VerificaAsistenciaPendiente(formattedDate, "PEND");
            //    if (dsC.Rows.Count > 0)
            //    //if (!_L_CierreCaja.ObtieneAsistenciaPendiente(formattedDate, TB_USUARIO.COD_USR))
            //    {
            //        _FrmMensajes.co = 2;
            //        _FrmMensajes.avisomensaje("Debe marcar asistencia para el día activo");
            //        _FrmMensajes.StartPosition = FormStartPosition.Manual; // Permite posicionarlo manualmente
            //        _FrmMensajes.Location = new System.Drawing.Point(600, 300); // Coordenadas específ
            //        _FrmMensajes.ShowDialog();
            //        return;
            //    }
            //}

           if (menuUtilitariosExpandido)
           ContraerMenuUtilitarios();

            string DiaActual = (DateTime.Now.ToString("dd/MM/yyyy"));
            string DiaActivo = _D_Inicio.DiaActivo().ToShortDateString();



            //if (TB_USUARIO.COD_EMPLEADO != "99999")
            //{
            if (_D_Inicio.DiaActivo() >= DateTime.Now)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("Imposible cerrar la caja, el día activo es mayor a la fecha de hoy");
                _FrmMensajes.StartPosition = FormStartPosition.Manual; // Permite posicionarlo manualmente
                _FrmMensajes.Location = new System.Drawing.Point(600, 300); // Coordenadas específ
                _FrmMensajes.ShowDialog();
                return;

            }
            //}

            

            if (_L_CierreCaja.ChequeaFacturasdelDia(formattedDate, TB_USUARIO.COD_USR))
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("Existen INCONSISTENCIAS en los abonos de las facturas del día. Comuníquese con el Dpto de sistemas");
                _FrmMensajes.StartPosition = FormStartPosition.Manual; // Permite posicionarlo manualmente
                _FrmMensajes.Location = new System.Drawing.Point(600, 300); // Coordenadas específ
                _FrmMensajes.ShowDialog();
                return;
            }

            //Le enviamos el index asociados al valor selecionado en el combobox 
            DataSet Ordenesrango = _D_ListaOrdenes.CargarOrdPorRango(formattedDate, formattedDate, "004", "", 1, 12);

               // DataSet Ordenesrango = _D_ListaOrdenes.CargarOrdPorRango(DateTime.Now.ToString("dd/MM/yyyy"), DateTime.Now.ToString("dd/MM/yyyy"), "004", "", 1, 12);
                if (Ordenesrango.Tables[0].Rows.Count > 0)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("No puede cerrar la caja, hay ventas pendientes");
                _FrmMensajes.StartPosition = FormStartPosition.Manual; // Permite posicionarlo manualmente
                _FrmMensajes.Location = new System.Drawing.Point(600, 300); // Coordenadas específ
                _FrmMensajes.ShowDialog();
                return;
            }

            string sucursal = _D_DetalleOrden.TB_PARAMETRO("sucursalId");

            if (_D_DetalleOrden.TB_PARAMETRO("VerificaEnvioCi") == "1")
            {
                    //string condicion = "(TB_CAORDSER.Cod_DetVta <>''08'') AND (TB_CAORDSER.Cod_Sucursal=''" + sucursal + "'') AND (TB_CAORDSER.Cod_Venta <> ''001'') AND (TB_CAORDSER.OrSer_Status <> ''004'') AND (TB_CAORDSER.OrSer_Status <> ''003'') AND (TB_CAORDSER.OrSer_Status <> ''006'') AND (TB_CAORDSER.Fec_Envio IS NULL)  AND (TB_CAORDSER.Fec_Recibido IS NULL) AND (TB_CAORDSER.Fec_Entrega IS NULL) AND (TB_SUCURSALLABORATORIOSERVICIO.Envio_Digital = ''1'') AND (TB_CAORDSER.Anulado=''0'') ORDER BY TB_CAORDSER.NumOrdserv";
                    string condicion = "(TB_CAORDSER.Cod_DetVta <>'08') AND (TB_CAORDSER.Cod_Sucursal='122') AND (TB_CAORDSER.Cod_Venta <>'001') AND (TB_CAORDSER.OrSer_Status <>'004') AND (TB_CAORDSER.OrSer_Status <>'003') AND (TB_CAORDSER.OrSer_Status <>'006') AND (TB_CAORDSER.Fec_Envio IS NULL) AND (TB_CAORDSER.Fec_Recibido IS NULL) AND (TB_CAORDSER.Fec_Entrega IS NULL) AND (TB_SUCURSALLABORATORIOSERVICIO.Envio_Digital = '1') AND (TB_CAORDSER.Anulado='0') ORDER BY TB_CAORDSER.NumOrdserv";
                    string bandera = "ENVOS";

                    if (_L_CierreCaja.ORDSERVCRITERIOSVARIOS(bandera, condicion))
                    {
                        _FrmMensajes.co = 2;
                        _FrmMensajes.avisomensaje("Realice todos los envios digitales antes de realizar el cierre definitivo");
                        _FrmMensajes.StartPosition = FormStartPosition.Manual; // Permite posicionarlo manualmente
                        _FrmMensajes.Location = new System.Drawing.Point(600, 300); // Coordenadas específ
                        _FrmMensajes.ShowDialog();
                        return;
                    }
                }
            //}

            _FrmCierreDeCaja.CancelarSolicitado(() => BtnInicio.PerformClick());
            PnlListadoOrdenes.Controls.Clear();
            _FrmCierreDeCaja.CargarInicio();
            _FrmCierreDeCaja.RegresarInicio();
            addformulario(_FrmCierreDeCaja);
            _FrmCierreDeCaja.CargarDatos();
            Focus();

        }

        private void btn_FrmCierreDeCaja_Click(object sender, EventArgs e)
        {
            PnlListadoOrdenes.Controls.Clear();
            addformulario(_FrmCierreDeCaja);
            Focus();
        }

        private void btnTasaSec_Click(object sender, EventArgs e)
        {
            DateTime currentDate = _D_Inicio.DiaActivo();
            if (DateTime.Now.Date < currentDate.Date)
            {
                _FrmMensajes.co = 2;
                _FrmMensajes.avisomensaje("El día activo es mayor a la fecha de hoy");
                _FrmMensajes.ShowDialog();
                return;
            }
            
            pnlUtilitarios.Visible = false; 
            PnlListadoOrdenes.Controls.Clear();
            addformulario(_FrmTasaDia);
            Focus();
            if (menuUtilitariosExpandido)
                ContraerMenuUtilitarios();
            _FrmTasaDia.CancelarSolicitado(() => BtnInicio.PerformClick());
        }

        private void button1_Click_6(object sender, EventArgs e)
        {
            PnlListadoOrdenes.Controls.Clear();
            addformulario(_frmPrueba);
            Focus();
        }


        public void ActualizarTextoLabel(string nuevoTexto)
        {
            LblFechday.Text = nuevoTexto;
        }

        public void CerrarYRecargarFormulario(Form nuevoFormulario)
        {
            // Limpiar eventos y controles anteriores
            foreach (Control ctrl in PnlListadoOrdenes.Controls)
            {
                if (ctrl is Form frm)
                {
                    frm.Hide();
                    frm.Close();       // Cierra de forma estándar
                    frm.Dispose();     // Libera recursos
                }
                ctrl.Dispose();        // Por si hay otros controles residuales
            }

            PnlListadoOrdenes.Controls.Clear();
            GC.Collect();              // Fuerza limpieza de memoria (opcional)

            // Cargar nuevo formulario
            nuevoFormulario.TopLevel = false;
            nuevoFormulario.Dock = DockStyle.Fill;
            PnlListadoOrdenes.Controls.Add(nuevoFormulario);
            nuevoFormulario.Show();
        }

        private void btnReimpresion_Click(object sender, EventArgs e)
        {
            pnlUtilitarios.Visible = false;
            PnlListadoOrdenes.Controls.Clear();
            addformulario(_FrmReimpresionDocumentos);
            Focus();
            _FrmReimpresionDocumentos.CancelarSolicitado(() => BtnInicio.PerformClick());

            if (menuUtilitariosExpandido)
                ContraerMenuUtilitarios();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlUtilitarios.Visible = false;

            FrmPrueba frmReportes = new FrmPrueba();

            frmReportes.ReportesCierreCaja(false);
        }

        // Variables de clase / ámbito
        //private bool ArchPend;
        //private DateTime glbFechaActiva;
        //private string glbSucursalActual;
        //private ICommand Command;   // Ajusta al tipo real de tu Command
        //private IManBD ManBD;       // Ajusta a tu tipo de acceso a datos

        public bool  ValidarConfirmacionDivisas()
        {
            // 1) Declaraciones iniciales
            double total = 0;
            string fechaMax = string.Empty;
            //DateTime currentDate = glbFechaActiva;

            // 2) Formatear fechas
            //string formattedDate = _D_DetalleOrden.TB_PARAMETRO("fechaultconfFac");
            // formattedDate2 = _D_DetalleOrden.TB_PARAMETRO("fechaultconfFac").AddDays(1).ToString("yyyy/MM/dd");

            DateTime currentDate = _D_Inicio.DiaActivo();
            //string formattedDate = currentDate.ToString("yyyyMMdd");
            string formattedDate = _D_DetalleOrden.TB_PARAMETRO("fechaultconfFac");
            string formattedDate2 = "";

            if (DateTime.TryParse(formattedDate, out DateTime fecha3))
            {
                formattedDate2 = fecha3.AddDays(1).ToString("yyyyMMdd");
            }

            string formattedDateFin = currentDate.AddDays(-1).ToString("yyyy/MM/dd");

            // 3) Llamar al SP para obtener el monto confirmado
            const string FACT = "FACT";
            //DataSet ds = ManBD.EjecutaStoreProcedure(
            //    "pGetRepRelacMonedaEx_MontoConfirma",
            //    $"{formattedDate2}','{formattedDateFin}','{glbSucursalActual}','{FACT}",
            //    Command
            //);
            // Sucursal = _D_DetalleOrden.TB_PARAMETRO("SucursalId");
            DataTable ds = _L_CierreCaja.RelacionMonedaEx(formattedDate2, formattedDateFin, Sucursal, FACT);

            // 4) Extraer el valor de Abo_Monto
            if ( ds.Rows.Count > 0)
            {
                var obj = ds.Rows[0]["Abo_Monto"];
                total = (obj == DBNull.Value) ? 0 : Convert.ToDouble(obj);
            }

            // 5) Si hay monto por confirmar, validar tiempo y monto
            if (total != 0)
            {
                fechaMax = _D_DetalleOrden.TB_PARAMETRO("fechaultconfFac");//  ValorParametro("fechaultconfFac", Command).ToString();
                int diaParametro = Convert.ToInt32(_D_DetalleOrden.TB_PARAMETRO("Cnf_Dv_Tiempo"));  //Convert.ToInt32(ValorParametro("Cnf_Dv_Tiempo", Command));
                DateTime fechaParametro = currentDate.AddDays(-diaParametro);
                DateTime fechaConfirmacionDivisas = Convert.ToDateTime(fechaMax);

                // Si la fecha límite ya pasó o el monto supera el umbral
                bool montoExcede = Convert.ToDouble(_D_DetalleOrden.TB_PARAMETRO("Cnf_Dv_Monto")) < total;
                bool fechaExpirada = fechaParametro.CompareTo(fechaConfirmacionDivisas) > 0;

                if (montoExcede || fechaExpirada)
                {
                    _FrmMensajes.co = 3;
                    _FrmMensajes.avisomensaje("Debe realizar la Confirmación de Divisas ¿Desea desbloquear el sistema?");
                    _FrmMensajes.ShowDialog();

                    if (_FrmMensajes.DialogResult == DialogResult.OK)
                    {

                        // Pasas el parámetro directamente en el constructor
                        FrmClaveAutorizada __FrmClaveAutorizada = new FrmClaveAutorizada("006");

                        //Pido Clave Autorizada
                        __FrmClaveAutorizada.Nuevo_Parametro = true;
                        __FrmClaveAutorizada.Parametro_Nuevo = _L_Articulo.BuscarCodigoGerenteDescuento("006");
                        __FrmClaveAutorizada.ShowDialog();

                        if (__FrmClaveAutorizada.DialogResult == DialogResult.OK && __FrmClaveAutorizada.ClaveCorrecta == true)
                        {
                        //    _FrmClaveGerente.Nuevo_Parametro = true;
                        //_FrmClaveGerente.Parametro_Nuevo = _D_DetalleOrden.TB_PARAMETRO("UsClavDesbq");
                        //_FrmClaveGerente.ShowDialog();
                        
                        //if (_FrmClaveGerente.ClaveCorrecta == true)
                        //{
                            return true;
                            //_D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "058", TB_USUARIO.COD_EMPLEADO, $"OS:  Altura D: {txtAltD.Text} Altura I: {txtAltI.Text} MVertical: {txtVertical.Text}, Autoriza: {TB_USUARIO.COD_EMPLEADO}");
                        }
                        else
                        {
                            return false;
                        }

                    }
                    else
                    {
                        return false;
                    }

                    //return true;
                    //if (opcion == DialogResult.Yes)
                    //{
                    //    using (var claveAuto = new FrmClaveDesbloqueo())
                    //    {
                    //        claveAuto.ShowDialog();
                    //        ArchPend = !claveAuto.Autorizadoo;
                    //    }
                    //}
                    //else
                    //{
                    //    ArchPend = true;
                    //}
                }
            }
            return true;
        }

        public bool ValidarRecepTrnSol()
        {
           DataTable ds = _L_CierreCaja.FechasTrnSol(Sucursal);

            DateTime Fecha_Bloqueo_Transferencias_Monturas = Convert.ToDateTime(ds.Rows[0]["Fecha_Tr_Montura"]);
            DateTime Fecha_Bloqueo_Transferencias_Lc = Convert.ToDateTime(ds.Rows[0]["Fecha_Tr_Lc"]);
            DateTime Fecha_Bloqueo_Solicitud_M = Convert.ToDateTime(ds.Rows[0]["Fecha_Soli_M"]);
            DateTime Fecha_Bloqueo_Solicitud_LC = Convert.ToDateTime(ds.Rows[0]["Fecha_Soli_Lc"]);

            // 2) Parámetros de bloqueo
            int parametroBloqueoTransferenciasMonturas = Convert.ToInt32(_D_DetalleOrden.TB_PARAMETRO("BloqueoTransMLS"));
            int parametroBloqueoTransferenciasLc = Convert.ToInt32(_D_DetalleOrden.TB_PARAMETRO("BloqueoTransLC"));
            int parametroBloqueoSolicitudM = Convert.ToInt32(_D_DetalleOrden.TB_PARAMETRO("BloqueoSolicMLS"));
            int parametroBloqueoSolicitudLc = Convert.ToInt32(_D_DetalleOrden.TB_PARAMETRO("BloqueoSolicLC"));

            DateTime glbFechaActiva = _D_Inicio.DiaActivo();

            int comparisonResult2 = glbFechaActiva.AddDays(-parametroBloqueoTransferenciasMonturas).CompareTo(Fecha_Bloqueo_Transferencias_Monturas);
            int comparisonResult3 = glbFechaActiva.AddDays(-parametroBloqueoTransferenciasLc).CompareTo(Fecha_Bloqueo_Transferencias_Lc);
            int comparisonResult4 = glbFechaActiva.AddDays(-parametroBloqueoSolicitudM).CompareTo(Fecha_Bloqueo_Solicitud_M);
            int comparisonResult5 = glbFechaActiva.AddDays(-parametroBloqueoSolicitudLc).CompareTo(Fecha_Bloqueo_Solicitud_LC);

            // 4) Validar bloqueo y mostrar diálogo
            if (comparisonResult2 > 0   || comparisonResult3 > 0     || comparisonResult4 > 0       || comparisonResult5 > 0)
            {
                _FrmMensajes.co = 3;
                _FrmMensajes.avisomensaje("Bloqueado por no recibir transferencias o solicitudes ¿Desea desbloquear el sistema?");
                _FrmMensajes.ShowDialog();

                if (_FrmMensajes.DialogResult == DialogResult.OK)
                {
                    // Pasas el parámetro directamente en el constructor
                    FrmClaveAutorizada _FrmClaveAutorizada = new FrmClaveAutorizada("007");

                    _FrmClaveAutorizada.Nuevo_Parametro = true;
                    _FrmClaveAutorizada.Parametro_Nuevo = _D_DetalleOrden.TB_PARAMETRO("Codigo_nomina");
                    _FrmClaveAutorizada.ShowDialog();

                    if (_FrmClaveAutorizada.DialogResult == DialogResult.OK && _FrmClaveAutorizada.ClaveCorrecta == true)
                    {
                        _D_Anulacion.CaragarAuditor(_D_Inicio.Sucursal(), "088", TB_USUARIO.COD_EMPLEADO, $"Autorizacion por Transferencias o Solicitudes Autorizado por:  {TB_USUARIO.COD_EMPLEADO}");

                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }

            return true;
        }

        private void btnPromoCasada_Click(object sender, EventArgs e)
        {
            //// Limpiar controles existentes
            //foreach (Control control in PnlListadoOrdenes.Controls)
            //{
            //    if (control is Form form)
            //    {
            //        form.Close();
            //        form.Dispose();
            //    }
            //}

            // Limpiar solo instancias de FrmPromoCasada

            System.Drawing.Color col2 = System.Drawing.ColorTranslator.FromHtml("#257b78");
            System.Drawing.Color col4 = System.Drawing.ColorTranslator.FromHtml("#2f6b64");
            System.Drawing.Color col3 = System.Drawing.ColorTranslator.FromHtml("#07a79b");

            if (this.BackColor == col2)
            {
                BtnInicio.BackColor = Color.FromArgb(4, 185, 166);
                btnconfiguracion.BackColor = col2;
                BtnListadoOrdenes.BackColor = col2;
                btnClienteEspera.BackColor = col2;
                btnPagoMovil.BackColor = col2;
                btnListaFactura.BackColor = col2;
                btnCargarOrdenes.BackColor = col2;
            }
            else
            {
                BtnInicio.BackColor = Color.White;
                btnconfiguracion.BackColor = Color.White;
                BtnListadoOrdenes.BackColor = Color.White;
                btnClienteEspera.BackColor = Color.White;
                btnPagoMovil.BackColor = Color.White;
                btnListaFactura.BackColor = Color.White;
                btnCargarOrdenes.BackColor = Color.White;
                btnUtilitarios.BackColor = Color.White;
                btnPromoCasada.BackColor = Color.FromArgb(4, 185, 166);
            }


            //foreach (Control control in PnlListadoOrdenes.Controls.OfType<FrmPromoCasada>().ToList())
            //{
            //    var form = (FrmPromoCasada)control;
            //    form.Close();
            //    form.Dispose();
            //    PnlListadoOrdenes.Controls.Remove(form);
            //}

            PnlListadoOrdenes.Controls.Clear();
            addformulario(_FrmPromoCasada);
            Focus();

            //_FrmListaOrdenes.cerrar();
            //_FrmListaOrdenes.ListadoOrdenosRebot();

            //FrmCargarOrden nuevoFormulario = new FrmCargarOrden();

            // Cargar usando la función que limpia y configura el panel
            //CerrarYRecargarFormulario(nuevoFormulario);

            if (menuUtilitariosExpandido)
                ContraerMenuUtilitarios();



            //// Crear nueva instancia
            //var nuevoForm = new FrmPromoCasada()
            //{
            //    TopLevel = false,
            //    FormBorderStyle = FormBorderStyle.None,
            //    Dock = DockStyle.Fill
            //};

            //if (menuUtilitariosExpandido)
            //    ContraerMenuUtilitarios();

            //PnlListadoOrdenes.Controls.Add(nuevoForm);
            //nuevoForm.Show();
            //nuevoForm.Focus();
        }

        private void PnlListadoOrdenes_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlUtilitarios_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.RemoveMessageFilter(this);
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}