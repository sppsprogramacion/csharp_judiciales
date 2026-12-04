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
    public class NIngresoInterno
    {
        //CREAR INGRESO
        public async Task<(DIngresoInterno, string error)> CrearIngreso(string ingresoInterno)
        {
            IIngresoInernoDao ingresoInernoDao = new IngresoInternoDaoImplement();

            (DIngresoInterno ingresoResponse, string errorResponse) = await ingresoInernoDao.CrearIngreso(ingresoInterno);

            return (ingresoResponse, errorResponse);
        }
        //FIN CREAR INTERNO......................................................


        //RETORNAR LISTA X ORGANISMO
        public async Task<(List<DIngresoInterno>, string error)> ListaIngresoInternosXOrganismo()
        {
            IIngresoInernoDao ingresoInernoDao = new IngresoInternoDaoImplement();

            (List<DIngresoInterno> listaIngresoInternos, string error) = await ingresoInernoDao.ListaIngresosXOrganismo();

            return (listaIngresoInternos, error);
        }
        //FIN RETORNAR LISTA X ORGANISMO..................................



        //RETORNAR  X ID INTERNO
        public async Task<(DIngresoInterno, string error)> BuscarxInterno(int id_interno)
        {
            IIngresoInernoDao ingresoInernoDao = new IngresoInternoDaoImplement();

            (DIngresoInterno dIngreso, string error) = await ingresoInernoDao.BuscarIngresoXInterno(id_interno);


            return (dIngreso, error);
        }
        //FIN RETORNAR  XID INTERNO..................................

        //BUSCAR POR ID INGRESO
        public async Task<(DIngresoInterno, string error)> BuscarxIdIngreso(int idIngreso)
        {
            IIngresoInernoDao ingresoInernoDao = new IngresoInternoDaoImplement();

            (DIngresoInterno dIngreso, string error) = await ingresoInernoDao.BuscarIngresoXId(idIngreso);


            return (dIngreso, error);
        }
        //FIN BUSCAR POR ID INGRESO..............................................................

        //CONTAR INGRESOS POR ORGANISMO
        public async Task<(List<DConteoIngresos>, string error)> ListaConteoIngresosXOrganismo()
        {
            IIngresoInernoDao ingresoInernoDao = new IngresoInternoDaoImplement();

            (List<DConteoIngresos> listaConteo, string error) = await ingresoInernoDao.ContarIngresosXOrganismo();

            return (listaConteo, error);
        }
        //FIN CONTAR INGRESOS POR ORGANISMO..................................

        //INGRESO DESDE OTRA UNIDAD
        public async Task<(bool, string error)> InresoDesdeOtraUnidad(int idIngreso, string dataIngreso)
        {
            IIngresoInernoDao ingresoInternoDao = new IngresoInternoDaoImplement();

            (bool ingresoResponse, string error) = await ingresoInternoDao.IngresoDesdeOtraUnidad(idIngreso, dataIngreso);

            return (ingresoResponse, error);
        }
        //FIN INGRESO DESDE OTRA UNIDAD..............................................................

        //EGRESO
        public async Task<(bool, string error)> EgresoInterno(int idIngreso, string dataEgreso)
        {
            IIngresoInernoDao ingresoInternoDao = new IngresoInternoDaoImplement();

            (bool egresoResponse, string error) = await ingresoInternoDao.EgresoInterno(idIngreso, dataEgreso);

            return (egresoResponse, error);
        }
        //FIN EGRESO..............................................................


        //ESTABLECER ALOJAMIENTO
        public async Task<(bool, string error)> EstablecerAlojamiento(int idIngreso, string dataAlojamiento)
        {
            IIngresoInernoDao ingresoInternoDao = new IngresoInternoDaoImplement();

            (bool alojamientoResponse, string error) = await ingresoInternoDao.EstablecerAlojamiento(idIngreso, dataAlojamiento);

            return (alojamientoResponse, error);
        }
        //FIN ESTABLECER ALOJAMIENTO..............................................................

        //ESTABLECER CONDUCTA-CONCEPTO
        public async Task<(bool, string error)> EstablecerConductaConcepto(int idIngreso, string dataConductaconcepto)
        {
            IIngresoInernoDao ingresoInternoDao = new IngresoInternoDaoImplement();

            (bool conductaConceptoResponse, string error) = await ingresoInternoDao.EstablecerConductaConcepto(idIngreso, dataConductaconcepto);

            return (conductaConceptoResponse, error);
        }
        //FIN ESTABLECER CONDUCTA-CONCEPTO..............................................................


        //ESTABLECER PROGRESIVIDAD
        public async Task<(bool, string error)> EstablecerProgresividad(int idIngreso, string dataProgresividad)
        {
            IIngresoInernoDao ingresoInternoDao = new IngresoInternoDaoImplement();

            (bool progresividadResponse, string error) = await ingresoInternoDao.EstablecerProgresividad(idIngreso, dataProgresividad);

            return (progresividadResponse, error);
        }
        //FIN ESTABLECER PROGRESIVIDAD..............................................................

        //EDITAR INGRESO
        public async Task<(bool, string error)> EditarIngreso(int idIngreso, string dataIngreso)
        {
            IIngresoInernoDao ingresoInternoDao = new IngresoInternoDaoImplement();

            (bool ingresoResponse, string error) = await ingresoInternoDao.EditarIngreso(idIngreso, dataIngreso);

            return (ingresoResponse, error);
        }
        //FIN EDITAR INGRESO..............................................................

        //RETORNAR X APELLIDO
        //public async Task<(List<DInterno>, string error)> ListaInternosXApellido(string apellido)
        //{
        //    IInternosDao internoDao = new InternoDaoImplement();

        //    (List<DInterno> listaInternos, string error) = await internoDao.ListaInternosXApellido(apellido);

        //    return (listaInternos, error);
        //}
        //FIN RETORNAR X APELLIDO..................................

        //RETORNAR  X ID
        //public async Task<(DInterno, string error)> BuscarInternoXID(int id)
        //{
        //    IInternosDao internosDao = new InternoDaoImplement();

        //    (DInterno dInterno, string error) = await internosDao.BuscarInternoXId(id);


        //    return (dInterno, error);
        //}
        //FIN RETORNAR  XID..................................
    }

}
