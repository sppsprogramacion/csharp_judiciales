using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaPresentacion.Validaciones.CausaNueva.Datos
{
    public class CausaNuevaDatos
    {
        public int id_ingreso { get; set; }
        public string txtCausa { get; set; }
        public string cmbPrisionReclusion { get; set; }
        public string txtExpediente { get; set; }
        public string txtNumJuicio { get; set; }
        public string txtNumImpugnacion { get; set; }
        public string txtNumJuvenil { get; set; }
        public string cmbTipoDelito { get; set; }
        public string cmbEstadoProcesal { get; set; }
        public string cmbJurisdiccion { get; set; }
        public string cmbJuzgado { get; set; }
        public string cmbOtroJuzgado { get; set; }
        public string txtDetalleJuzgado { get; set; }
        public string cmbReincidencia { get; set; }
        public DateTime dtpFechaUltimaDetencion { get; set; }
        public string cmbTipoDefensor { get; set; }
        public string txtAbogado { get; set; }

    }
}
