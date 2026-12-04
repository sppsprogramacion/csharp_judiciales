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

            NIngresoInterno nIngresoInterno = new NIngresoInterno();
            List<DIngresoInterno> listaIngresoInternos = new List<DIngresoInterno>();

            this.Enabled = false;
            (List<DIngresoInterno> listaIngresoInternosEncontrados, string errorResponse) = await nIngresoInterno.ListaIngresoInternosXOrganismo();
            this.Enabled = true;

            if (listaIngresoInternosEncontrados == null)
            {
                MessageBox.Show(errorResponse, "Internos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.CargarDatagrid(listaIngresoInternosEncontrados);

            
        }

        //CARGAR DATAGRID
        private void CargarDatagrid(List<DIngresoInterno> listaInternos)
        {
            var datosFiltrados = listaInternos
                .Select(c => new
                {
                    ID = c.interno.id_interno,
                    Apellido = c.interno.apellido,
                    Nombre = c.interno.nombre,
                    Prontuario = c.interno.prontuario,
                    NumAlc1 = c.interno.num_alc_1,
                    NumAlc2 = c.interno.num_alc_2,
                    NumAlc3 = c.interno.num_alc_3,
                    Sexo = c.interno.sexo.sexo,
                    FechaIngresoSPPS = c.fecha_primer_ingreso,
                    Expediente = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .expediente ?? ""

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
                dtgvInternos.Columns[0].Width = 50;
                dtgvInternos.Columns[1].Width = 200;
                dtgvInternos.Columns[2].Width = 200;
                dtgvInternos.Columns[3].Width = 70;
                dtgvInternos.Columns[4].Width = 70;
                dtgvInternos.Columns[5].Width = 70;
                dtgvInternos.Columns[6].Width = 70;
                dtgvInternos.Columns[7].Width = 70;

                dtgvInternos.Focus();
            }
        }
        //FIN CARGAR DATA GRID
    }
}
