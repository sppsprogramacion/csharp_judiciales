using CapaDatos;
using CapaNegocio;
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

        
        private async void dtgvInternos_KeyDown(object sender, KeyEventArgs e)
        {
            //AL PRESIONAR ENTER MOSTRAR EL TRAMITE
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                int idInterno = Convert.ToInt32(dtgvInternos.CurrentRow.Cells["IdInerno"].Value.ToString());

                if (dtgvInternos.SelectedRows.Count > 0)
                {
                    if (idInterno > 0)
                    {
                        NIngresoInterno nIngreso = new NIngresoInterno();
                        this.Enabled = false;
                        (DIngresoInterno ingresoInterno, string errorResponse) = await nIngreso.BuscarxInterno(idInterno);
                        this.Enabled = true;

                        if (ingresoInterno == null)
                        {
                            if (errorResponse != null)
                            {
                                MessageBox.Show(errorResponse, "Internos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            MessageBox.Show("El interno no se encuentra alojado en una unidad", "Judiciales", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            FormInternoVer formInternoVer = new FormInternoVer(null, idInterno, "consulta");
                            formInternoVer.ShowDialog();
                        }
                        else
                        {
                            if (ingresoInterno.organismo_alojamiento_id == CurrentUser.Instance.organismo.id_organismo)
                            {
                                FormInternoAdministrar forminternoadministrar = new FormInternoAdministrar(ingresoInterno);
                                forminternoadministrar.ShowDialog();

                            }
                            else
                            {
                                FormInternoVer formInternoVer = new FormInternoVer(ingresoInterno, ingresoInterno.interno_id, "consulta");
                                formInternoVer.ShowDialog();

                            }
                        }

                    }
                    else
                    {
                        MessageBox.Show("Debe seleccionar un interno.");
                    }
                }
            }
        }

        private async void btnVerInternos_Click(object sender, EventArgs e)
        {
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
                    IdInerno = c.interno.id_interno,
                    Apellido = c.interno.apellido,
                    Nombre = c.interno.nombre,
                    Prontuario = c.interno.prontuario,
                    NumAlc1 = c.interno.num_alc_1,
                    NumAlc2 = c.interno.num_alc_2,
                    NumAlc3 = c.interno.num_alc_3,
                    Sexo = c.interno.sexo.sexo,
                    FechaIngresoSPPS = c.fecha_primer_ingreso,
                    EstadoProcesal = c.estado_procesal.estado_procesal,
                    Jurisdiccion = c.jurisdiccion.jurisdiccion,
                    Expediente = c.expediente_juicio,
                    Reingreso = c.reingreso.reingreso,
                    FechaAlojamiento = c.fecha_alojamiento,
                    Defensor = c.tipo_defensor.tipo_defensor,
                    Abogado = c.abogado,
                    NumCausa = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .expediente ?? "",
                    Causa = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .causa ?? "",
                    PrisionReclusion = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .prision_reclusion.prision_reclusion ?? "",
                    TipoDelito = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .tipo_delito.tipo_delito ?? "",
                    EstadoProcesalCausa = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .estado_procesal.estado_procesal ?? "",
                    JurisdiccionCausa = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .jurisdiccion.jurisdiccion ?? "",
                    Juzgado = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .juzgado.juzgado ?? "",
                    Reincidencia = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .reincidencia.reincidencia ?? "",
                    DefensorCausa = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .tipo_defensor.tipo_defensor ?? "",
                    AbogadoCausa = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .abogado ?? "",
                    TieneComputo = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .tiene_computo ?? false,
                    UltimaDetencion = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .fecha_ultima_detencion,
                    FechaCondena = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .fecha_condena.ToString() ?? "",
                    DetaAntAnios = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .detencion_anterior_anios,
                    DetaAntMeses = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .detencion_anterior_meses,
                    DetaAntDias = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .detencion_anterior_dias,
                    TribunalCondena = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .tribunal_condena.juzgado ?? "",
                    PenaAnios = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .pena_anios,
                    PenaMeses = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .pena_meses,
                    PenaDias = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .pena_dias,
                    FechaCumple = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .fecha_cumple_pena.ToString() ?? "",
                    EstaUnificada = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .esta_unificada ?? false,
                    AgotoCondena = c.causas?
                            .FirstOrDefault(x => x.es_principal == true)?
                            .agoto_condena ?? false,
                })
                .ToList();

            dtgvInternos.DataSource = datosFiltrados;

            lblTotalInternos.Text = listaInternos.Count.ToString();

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
