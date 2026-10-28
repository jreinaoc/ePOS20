using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaVisual_Login
{
    public partial class FrmMensajes : Form
    {
       public Button Btnaceptar = new Button();

        public Button Btacept = new Button(); 

        public Button BtnSi = new Button();

        public Button BtnNo = new Button();

        public int co;

        public string avisomensaje(string mensaje)
        {
            LblMensaje.Text = mensaje;
            return mensaje;
            
        }

        public FrmMensajes()
        {
            InitializeComponent();
        }

        private void FrmMensajes_Load(object sender, EventArgs e)
        {
            if (co == 1)
            {
                Size = new System.Drawing.Size(402, 254);
                this.Btacept.BackColor = Color.Aquamarine;
                this.Btacept.Text = "Aceptar";
                this.Btacept.Font = new Font("Century Gothic", 12, FontStyle.Bold, GraphicsUnit.Point);
                this.Btacept.Location = new System.Drawing.Point(286, 190);
                this.Btacept.Size = new System.Drawing.Size(82, 27);
                this.Btacept.FlatStyle = FlatStyle.Flat;
                this.Btacept.FlatAppearance.BorderSize = 0;
                LblMensaje.Location = new System.Drawing.Point(100, 50);
                LblMensaje.TextAlign = ContentAlignment.MiddleCenter;
                this.Controls.Add(Btacept);
                Btacept.Click += Btacept_Click;
                Btacept.Tag = true;
                Btacept.Visible = true;
                LogoError.Visible = false;
                BtnSi.Visible = false;
                BtnNo.Visible = false;

            }

            if (co == 2)
            {
                Size = new System.Drawing.Size(402, 254);
                this.Btacept.BackColor = Color.Aquamarine;
                this.Btacept.Text = "Aceptar";
                this.Btacept.Font = new Font("Century Gothic", 12, FontStyle.Bold, GraphicsUnit.Point);
                this.Btacept.Location = new System.Drawing.Point(286, 190);
                this.Btacept.Size = new System.Drawing.Size(82, 27);
                this.Btacept.FlatStyle = FlatStyle.Flat;
                this.Btacept.FlatAppearance.BorderSize = 0;
                LblMensaje.Location = new System.Drawing.Point(130, 50);
                LblMensaje.TextAlign = ContentAlignment.MiddleCenter;
                this.Controls.Add(Btacept);
                Btacept.Click += Btacept_Click;
                Btacept.Tag = true;
                Btacept.Visible = true;
                LogoError.Visible = true;
                BtnSi.Visible = false;
                BtnNo.Visible = false;

            }

            if (co == 3)
            {
                Size = new System.Drawing.Size(402, 254);
                this.BtnSi.BackColor = Color.Aquamarine;
                this.BtnSi.Text = "SI";
                this.BtnSi.Font = new Font("Century Gothic", 12, FontStyle.Bold, GraphicsUnit.Point);
                this.BtnSi.Location = new System.Drawing.Point(236, 190);
                this.BtnSi.Size = new System.Drawing.Size(82, 27);
                this.BtnSi.FlatStyle = FlatStyle.Flat;
                this.BtnSi.FlatAppearance.BorderSize = 0;
                this.BtnNo.BackColor = Color.IndianRed;
                this.BtnNo.Text = "NO";
                this.BtnNo.Font = new Font("Century Gothic", 12, FontStyle.Bold, GraphicsUnit.Point);
                this.BtnNo.Location = new System.Drawing.Point(90, 190);
                this.BtnNo.Size = new System.Drawing.Size(82, 27);
                this.BtnNo.FlatStyle = FlatStyle.Flat;
                this.BtnNo.FlatAppearance.BorderSize = 0;

                LblMensaje.Location = new System.Drawing.Point(90, 50);
                LblMensaje.TextAlign = ContentAlignment.MiddleCenter;

                LogoError.Visible = false;
                this.Controls.Add(BtnSi);
                this.Controls.Add(BtnNo);
                BtnSi.Click += BtnSi_Click;
                BtnNo.Click += BtnNo_Click;
                Btacept.Visible = false;
                BtnNo.Visible = true;
                BtnSi.Visible = true;
                BtnSi.Enabled = true;
            }

            if (co == 4)
            {
                Size = new System.Drawing.Size(402, 254);
                this.BtnSi.BackColor = Color.Aquamarine;
                this.BtnSi.Text = "Marcar asistencia";
                this.BtnSi.Font = new Font("Century Gothic", 11, FontStyle.Bold, GraphicsUnit.Point);
                this.BtnSi.Location = new System.Drawing.Point(180, 190);
                this.BtnSi.Size = new System.Drawing.Size(170, 30);
                this.BtnSi.FlatStyle = FlatStyle.Flat;
                this.BtnSi.FlatAppearance.BorderSize = 0;

                this.BtnNo.BackColor = Color.IndianRed;
                this.BtnNo.Text = "Cancelar";
                this.BtnNo.Font = new Font("Century Gothic", 11, FontStyle.Bold, GraphicsUnit.Point);
                this.BtnNo.Location = new System.Drawing.Point(52, 190);
                this.BtnNo.Size = new System.Drawing.Size(110, 30);
                this.BtnNo.FlatStyle = FlatStyle.Flat;
                this.BtnNo.FlatAppearance.BorderSize = 0;

                LblMensaje.Location = new System.Drawing.Point(100, 50);
                LblMensaje.TextAlign = ContentAlignment.MiddleCenter;
                LogoError.Visible = true;

                this.Controls.Add(BtnSi);
                this.Controls.Add(BtnNo);
                BtnSi.Click += BtnSi_Click;
                BtnNo.Click += BtnNo_Click;
                Btacept.Visible = false;
                BtnNo.Visible = true;
                BtnSi.Visible = true;
                BtnSi.Enabled = true;
            }

        }



        public void Btacept_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            this.Close();

        }

        private void BtnSi_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnNo_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void LblMensaje_Click(object sender, EventArgs e)
        {

        }

        public static void MostrarError(string mensaje)
        {
            var form = new FrmMensajes();
            form.co = 2; // co = 2 para error
            form.avisomensaje(mensaje);
            form.ShowDialog();
        }

        public static void MostrarInformacion(string mensaje)
        {
            var form = new FrmMensajes();
            form.co = 1; // co = 1 para informacion (solo Aceptar)
            form.avisomensaje(mensaje);
            form.ShowDialog();
        }

        /// <summary>
        /// Muestra el error de asistencia con un botón adicional "Marcar asistencia".
        /// Si el usuario lo pulsa, abre el formulario FrmAsistencia en modal.
        /// </summary>
        public static void MostrarErrorAsistencia(string mensaje)
        {
            var form = new FrmMensajes();
            form.co = 4; // co = 4 para error con botón "Marcar asistencia"
            form.avisomensaje(mensaje);

            DialogResult resultado = form.ShowDialog();
            if (resultado == DialogResult.OK)
            {
                using (var frmAsistencia = new FrmAsistencia())
                {
                    frmAsistencia.ShowDialog();
                }
            }
        }

        public static DialogResult MostrarPregunta(string mensaje, string titulo)
        {
            var form = new FrmMensajes();
            form.Text = titulo;
            form.co = 3; // co = 3 para pregunta
            form.avisomensaje(mensaje);
            return form.ShowDialog();
        }
    }
}

