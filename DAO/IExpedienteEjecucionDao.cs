using CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public interface IExpedienteEjecucionDao
    {
        Task<(DExpedienteEjecucion, string error)> CrearExpediente(string expediente);
        Task<(DExpedienteEjecucion, string error)> BuscarExpedienteXId(int idExpediente);
        Task<(List<DExpedienteEjecucion>, string error)> ListaExpedientesXIngreso(int idIgreso);
        Task<(bool, string error)> AgregarCausa(int idCausa, string dataAnular);
        Task<(bool, string error)> QuitarCausa(int idCausa, string dataCondena);
        Task<(bool, string error)> EditarExpediente(int idCausa, string causa);
        Task<(bool, string error)> EliminarExpediente(int idCausa, string dataCondena);

    }
}
