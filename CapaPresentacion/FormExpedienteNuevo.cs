using CapaDatos;
using CapaNegocio;
using CapaPresentacion.FuncionesGenerales;
using CapaPresentacion.Validaciones.CausaNueva.Datos;
using CapaPresentacion.Validaciones.CausaNueva.Validacion;
using Newtonsoft.Json;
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
        public bool isCreadoExpediente = false;
        private ErrorProvider errorProvider = new ErrorProvider();


        public FormExpedienteNuevo(int idIngreso)
        {
            InitializeComponent();

            idIngresoGlobal = idIngreso;
            txtIdIngreso.Text = idIngresoGlobal.ToString();
        }

        private async void FormExpedienteNuevo_Load(object sender, EventArgs e)
        {
            //// Ajustar el tamaño del formulario            
            FormularioAyudas.AjustarFormulario(this);

            //Carga de combos sobre listas para ingreso
            NListasGenerales nListasGenerales = new NListasGenerales();

            this.Enabled = false;
            (DTablasCausa tablasCausaResponse, string errorResponse) = await nListasGenerales.ListasTablasCausa();
            this.Enabled = true;

            if (tablasCausaResponse == null)
            {
                MessageBox.Show("Advertencia al cargar las listas: " + errorResponse, "Judiciales", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }
            else
            {

                //JUZGADOS
                cmbJuzgado.ValueMember = "id_juzgado";
                cmbJuzgado.DisplayMember = "juzgado";
                cmbJuzgado.DataSource = tablasCausaResponse.juzgados.ToList();
            }
            //fin Carga de combos sobre  listas para ingreso

        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            NExpedienteEjecucion nExpedienteEjecucion = new NExpedienteEjecucion();

            //limpiar errores de provider
            errorProvider.Clear();

            //validacion de formulario
            //var datosformulario = new CausaNuevaDatos
            //{
            //    txtCausa = txtCausa.Text.Trim(),
            //    cmbPrisionReclusion = cmbPrisionReclusion.SelectedValue?.ToString() ?? string.Empty,
            //    txtExpediente = txtExpediente.Text.Trim(),
            //    txtNumJuicio = txtNumJuicio.Text.Trim(),
            //    txtNumImpugnacion = txtNumImpugnacion.Text.Trim(),
            //    txtNumJuvenil = txtNumJuvenil.Text.Trim(),
            //    cmbTipoDelito = cmbTipoDelito.SelectedValue?.ToString() ?? string.Empty,
            //    cmbEstadoProcesal = cmbEstadoProcesal.SelectedValue?.ToString() ?? string.Empty,
            //    cmbJurisdiccion = cmbJurisdiccion.SelectedValue?.ToString() ?? string.Empty,
            //    cmbJuzgado = cmbJuzgado.SelectedValue?.ToString() ?? string.Empty,
            //    cmbOtroJuzgado = cmbOtroJuzgado.SelectedValue?.ToString() ?? string.Empty,
            //    txtDetalleJuzgado = txtDetalleJuzgado.Text.Trim(),
            //    cmbReincidencia = cmbReincidencia.SelectedValue?.ToString() ?? string.Empty,
            //    cmbTipoDefensor = cmbTipoDefensor.SelectedValue?.ToString() ?? string.Empty,
            //    txtAbogado = txtAbogado.Text
            //};

            //var validator = new CausaNuevaValidation();
            //var result = validator.Validate(datosformulario);

            //if (!result.IsValid)
            //{
            //    MessageBox.Show("Complete correctamente los campos del formulario", "Judiciales", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    foreach (var failure in result.Errors)
            //    {
            //        Control control = Controls.Find(failure.PropertyName, true)[0];
            //        errorProvider.SetError(control, failure.ErrorMessage);
            //    }
            //    return;
            //}
            //fin validar formulario

            var data = new
            {
                ingreso_interno_id = idIngresoGlobal,
                numero_expediente = txtExpediente.Text.Trim(),
                fecha_inicio_expediente = dtpFechaExpediente.Value,
                juzgado_ejecucion_id = cmbJuzgado.SelectedValue.ToString(),
                es_pena_unificada = chkEstaUnificada.Checked,
                pena_total_anios = Convert.ToInt32(txtPenaAnios.Text),
                pena_total_meses = Convert.ToInt32(txtPenaMeses.Text),
                pena_total_dias = Convert.ToInt32(txtPenaDias.Text),
                fecha_cumple_pena = dtpFechaCumple.Value,
                es_principal = chkEsCausaPrincipal.Checked,
                observaciones = txtObservaciones.Text.Trim(),

            };

            string dataExpediente = JsonConvert.SerializeObject(data);

            try
            {
                this.Enabled = false;
                (DExpedienteEjecucion expediente, string errorExpediente) = await nExpedienteEjecucion.CrearExpediente(dataExpediente);
                this.Enabled = true;

                if (expediente != null)
                {

                    MessageBox.Show("Expediente creado correctamente", "Judiciales", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    isCreadoExpediente = true;
                    this.DialogResult = DialogResult.OK; // Para indicar que cerró bien
                    this.Close();
                }
                else
                {

                    MessageBox.Show(errorExpediente, "Judiciales", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception ex)
            {
                // Manejo de otros tipos de errores MySQL
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
