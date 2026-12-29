using CapaDatos;
using CommonCache;
using DAO;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Conexion;

namespace DAOImplement
{
    public class ExpedienteEjecucionDAOImplement : IExpedienteEjecucionDao
    {
        private string url_base = MiConexion.getConexion();
        HttpClient httpClient = new HttpClient();


        //CREAR EXPEDIENTE
        public async Task<(DExpedienteEjecucion, string error)> CrearExpediente(string expediente)
        {

            DExpedienteEjecucion dataExpediente = new DExpedienteEjecucion();

            string token = SessionManager.Token; // Aquí pones tu token real

            try
            {
                // Agregar el token en los headers
                this.httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                // Crear el contenido de la solicitud HTTP
                StringContent content = new StringContent(expediente, Encoding.UTF8, "application/json");

                // Enviar la solicitud HTTP POST
                HttpResponseMessage httpResponse = await this.httpClient.PostAsync(url_base + "/expedientes-ejecucion", content);

                if (httpResponse.IsSuccessStatusCode)
                {
                    var contentRespuesta = await httpResponse.Content.ReadAsStringAsync();
                    dataExpediente = JsonConvert.DeserializeObject<DExpedienteEjecucion>(contentRespuesta);

                    // Puedes procesar el token o el resultado adicional aquí.
                    // Establecer el usuario actual
                    return (dataExpediente, null);
                }
                else
                {
                    string errorMessage = await httpResponse.Content.ReadAsStringAsync();
                    var mensaje = JObject.Parse(errorMessage)["message"]?.ToString();
                    return (null, $"Error al crear: {mensaje}");
                }
            }
            catch (HttpRequestException httpRequestException)
            {
                // Capturar errores de la solicitud HTTP
                return (null, $"Error de conexión: {httpRequestException.Message}");
            }
            catch (JsonException jsonException)
            {
                // Capturar errores en la serialización/deserialización de JSON                
                return (null, $"Error inesperado al confirmar");
            }
            catch (Exception ex)
            {
                // Manejo de errores (log, mensaje al usuario, etc.)
                Console.WriteLine($"Error: {ex.Message}");
                return (null, $"Error inesperado: {ex.Message}");
            }

        }
        //FIN CREAR EXPEDIENTE...................................................................
        //..................................................................................

        //LISTA EXPEDIENTES POR INGRESO
        public async Task<(List<DExpedienteEjecucion>, string error)> ListaExpedientesXIngreso(int idIgreso)
        {
            //variable token
            string token = SessionManager.Token;
            List<DExpedienteEjecucion> listaExpedientes = new List<DExpedienteEjecucion>();

            try
            {
                //agregar tpken a la cabecera
                this.httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                HttpResponseMessage httpResponse = await httpClient.GetAsync(url_base + "/expedientes-ejecucion/lista-xingreso?id_ingreso=" + idIgreso);

                if (httpResponse.IsSuccessStatusCode)
                {
                    var contentRespuesta = await httpResponse.Content.ReadAsStringAsync();
                    listaExpedientes = JsonConvert.DeserializeObject<List<DExpedienteEjecucion>>(contentRespuesta);
                    return (listaExpedientes, null);
                }
                else
                {
                    string errorMessage = await httpResponse.Content.ReadAsStringAsync();
                    var mensaje = JObject.Parse(errorMessage)["message"]?.ToString();
                    return (null, $"Error en la busqueda: {mensaje}");
                }
            }
            catch (HttpRequestException httpRequestException)
            {
                // Capturar errores de la solicitud HTTP
                return (null, $"Error de conexión: {httpRequestException.Message}");
            }
            catch (JsonException jsonException)
            {
                // Capturar errores en la serialización/deserialización de JSON                
                return (null, $"Error inesperado");
            }
            catch (Exception ex)
            {
                // Manejo de errores (log, mensaje al usuario, etc.)
                Console.WriteLine($"Error: {ex.Message}");
                return (null, $"Error inesperado: {ex.Message}");
            }
        }
        //FIN LISTA EXPEDIENTES POR INGRESO..................................................
        //....................................................................................

        public Task<(DExpedienteEjecucion, string error)> BuscarExpedienteXId(int idExpediente)
        {
            throw new NotImplementedException();
        }

        public Task<(bool, string error)> AgregarCausa(int idCausa, string dataAnular)
        {
            throw new NotImplementedException();
        }
        public Task<(bool, string error)> QuitarCausa(int idCausa, string dataCondena)
        {
            throw new NotImplementedException();
        }

        public Task<(bool, string error)> EditarExpediente(int idCausa, string causa)
        {
            throw new NotImplementedException();
        }

        public Task<(bool, string error)> EliminarExpediente(int idCausa, string dataCondena)
        {
            throw new NotImplementedException();
        }
    }
}
