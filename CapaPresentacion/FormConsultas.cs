using CapaDatos;
using CapaNegocio;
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
    public partial class FormConsultas : Form
    {
        public FormConsultas()
        {
            InitializeComponent();
        }

        private async void FormConsultas_Load(object sender, EventArgs e)
        {

            FormularioAyudas.AjustarFormulario(this);

            NInterno nInterno = new NInterno();
            List<DInterno> listaInternos = new List<DInterno>();

            this.Enabled = false;
            (List<DInterno> listaInternosEncontrados, string errorResponse) = await nInterno.ListaInternoSTodosXUnidad();
            this.Enabled = true;

            if (listaInternosEncontrados == null)
            {
                MessageBox.Show(errorResponse, "Internos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            listaInternos = listaInternosEncontrados;

            var datosFiltrados = listaInternos
                .Select(c => new
                {
                    ID = c.id_interno,
                    Apellido = c.apellido,
                    Nombre = c.nombre,
                    Prontuario = c.prontuario,
                    NumAlc1 = c.num_alc_1,
                    NumAlc2 = c.num_alc_2,
                    NumAlc3 = c.num_alc_3,
                    Sexo = c.sexo.sexo

                })
                .ToList();

            dtgvInternos.DataSource = datosFiltrados;

            if (listaInternos.Count == 0)
            {
                MessageBox.Show("No se encontraron registros", "Internos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                dtgvInternos.Columns[0].Width = 90;
                dtgvInternos.Columns[1].Width = 200;
                dtgvInternos.Columns[2].Width = 200;
                dtgvInternos.Columns[3].Width = 90;
                dtgvInternos.Columns[4].Width = 90;
                dtgvInternos.Columns[5].Width = 90;
                dtgvInternos.Columns[6].Width = 90;
                dtgvInternos.Columns[7].Width = 90;

                dtgvInternos.Focus();
            }
        }
    }
}
