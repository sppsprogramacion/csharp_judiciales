using CapaDatos;
using DAO;
using DAOImplement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
    public class NExpedienteEjecucion
    {


        //CREAR EXPEDIENTE
        public async Task<(DExpedienteEjecucion, string error)> CrearExpediente(string expediente)
        {
            IExpedienteEjecucionDao expedienteDao = new ExpedienteEjecucionDAOImplement();

            (DExpedienteEjecucion expedienteResponse, string errorResponse) = await expedienteDao.CrearExpediente(expediente);

            return (expedienteResponse, errorResponse);
        }
        //FIN CREAR EXPEDIENTE......................................................

        //LISTA DE EXPEDIENTES X INGRESO
        public async Task<(List<DExpedienteEjecucion>, string error)> ListaExpedientesXIngreso(int idIngreso)
        {
            IExpedienteEjecucionDao expedienteDao = new ExpedienteEjecucionDAOImplement();

            (List<DExpedienteEjecucion> listaExpedientes, string errorResponse) = await expedienteDao.ListaExpedientesXIngreso(idIngreso);

            return (listaExpedientes, errorResponse);
        }
        //FIN LISTA DE EXPEDIENTES X INGRESO..................................
    }
}
