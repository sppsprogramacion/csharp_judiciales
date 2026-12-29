using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DExpedienteEjecucion
    {
        public int id_expediente_ejecucion { get; set; }
        public int ingreso_interno_id { get; set; }
        public DIngresoInterno ingreso_interno { get; set; }        
        public string numero_expediente { get; set; }
        public DateTime? fecha_inicio_expediente { get; set; }        
        public string juzgado_ejecucion_id { get; set; }
        public DJuzgado juzgado_ejecucion { get; set; }
        public bool es_pena_unificada { get; set; }
        public int pena_total_anios { get; set; }
        public int pena_total_meses { get; set; }
        public int pena_total_dias { get; set; }
        public DateTime? fecha_cumple_pena { get; set; }
        public bool vigente { get; set; }
        public bool es_principal { get; set; }
        public string expediente_destino_id { get; set; }
        public DExpedienteEjecucion expediente_destino { get; set; }
        public string observaciones { get; set; }
        public string obs_historial_causa { get; set; }
        public DateTime fecha_carga { get; set; }
        public int organismo_carga_id { get; set; }
        public DOrganismo organismo_carga { get; set; }
        public int usuario_carga_id { get; set; }
        public DUsuario usuario_carga { get; set; }
        public bool eliminado { get; set; }


        public List<DCausa> causas { get; set; }

        
    }
}
