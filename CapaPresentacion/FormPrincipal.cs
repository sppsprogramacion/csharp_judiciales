using CapaPresentacion.FuncionesGenerales;
using CommonCache;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();

            bool esAdmin = CurrentUser.Instance.roles != null && CurrentUser.Instance.roles.Contains("judicialAdmin");

            if (esAdmin)
            {
                btnAdministrarUsuarios.Visible = true;
            }
            else
            {
                btnAdministrarUsuarios.Visible = false;
            }
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            FormularioAyudas.AjustarFormulario(this);

            this.ControlBox = false;

            lblEncabezado.Text = lblEncabezado.Text + " - " + CurrentUser.Instance.organismo.organismo;
            lblUsuario.Text = CurrentUser.Instance.nombre.ToUpper() + " " + CurrentUser.Instance.apellido.ToUpper();
        }

        private void btnCerrarSistema_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnVerInternos_Click(object sender, EventArgs e)
        {
            FormInternos formInternos = new FormInternos();

            formInternos.ShowDialog();
        }

        

        private void btnTraslados_Click(object sender, EventArgs e)
        {
            FormTraslados formTraslados = new FormTraslados();
            formTraslados.ShowDialog();

        }

        private void btnAdministrarUsuarios_Click(object sender, EventArgs e)
        {

            FormAdministrarUsuarios formAdministrarUsuarios = new FormAdministrarUsuarios();
            formAdministrarUsuarios.ShowDialog();
        }

        private void picUsuario_Click(object sender, EventArgs e)
        {
            FormCuentaUsuario formCuentaUsuario = new FormCuentaUsuario();

            formCuentaUsuario.ShowDialog();
        }

        private void btnConsultas_Click(object sender, EventArgs e)
        {
            FormConsultas formConsultas = new FormConsultas();
            formConsultas.ShowDialog();
        }
    }
}
