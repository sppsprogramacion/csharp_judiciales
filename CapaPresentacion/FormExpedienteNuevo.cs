using CapaPresentacion.FuncionesGenerales;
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
    public partial class FormExpedienteNuevo : Form
    {
        public int idIngresoGlobal = 0;
        public FormExpedienteNuevo(int idIngreso)
        {
            InitializeComponent();

            idIngresoGlobal = idIngreso;

        }

        private void FormExpedienteNuevo_Load(object sender, EventArgs e)
        {
            //// Ajustar el tamaño del formulario            
            FormularioAyudas.AjustarFormulario(this);


        }
    }
}
