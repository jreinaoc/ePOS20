using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using CapaServiciosExternos.Modelos;
using CapaEntidades;

namespace CapaServiciosExternos
{
    /// <summary>
    /// Servicio de consulta al consolidado de clientes (API WebApplication5 -> ConsolidadosACC).
    /// Sigue el mismo patrón que CasheaService / GiftCardService.
    /// Soporta URLs redundantes: si una URL falla por red/timeout se itera a la siguiente.
    /// </summary>
    public class ConsolidadosService
    {
        private const string GetClienteEndpoint = "/api/ACC_Temp/GetACC_TB_CTEPPAL/";
        private const string ActualizarClienteEndpoint = "/api/ACC_Temp/ActualizarACC_TB_CTEPPAL/";
        private const string CrearClienteEndpoint = "/api/ACC_Temp/ACC_TB_CTEPPAL";

        // Fallback: solo se usa si TB_CONFIG_SERVICIOSEXTERNOS no tiene ninguna fila para CONSOLIDADOS.
        // Orden: 1 = principal, 2 = secundaria, 3 = terciaria.
        private static readonly string[] UrlsRespaldo =
        {
            "http://vcaronibd1\\vcaronibd1/BD021JR1",
            "http://vcaronibd1\\vcaronibd1/BD021JR1/Backup",
            "http://fallback-interno/consolidado"
        };

        /// <summary>Devuelve las URLs configuradas en TB_CONFIG_SERVICIOSEXTERNOS (Servicio=CONSOLIDADOS).</summary>
        private static string[] ObtenerUrls()
        {
            List<string> urls = new List<string>();

            // 1. URLs cargadas desde config (ordenadas por el cargador: Consolidados_BaseUrl*, BaseUrl, BaseUrl2, BaseUrl3)
            if (ConfigServiciosExternos.Consolidados_Urls != null)
            {
                foreach (string url in ConfigServiciosExternos.Consolidados_Urls)
                {
                    if (!string.IsNullOrWhiteSpace(url))
                    {
                        string trimmed = url.Trim();
                        if (trimmed.Length > 0)
                        {
                            // Evitar duplicados
                            bool existe = false;
                            foreach (string u in urls)
                            {
                                if (string.Equals(u, trimmed, StringComparison.OrdinalIgnoreCase))
                                {
                                    existe = true;
                                    break;
                                }
                            }
                            if (!existe)
                            {
                                urls.Add(trimmed);
                            }
                        }
                    }
                }
            }

            // 2. Agregar Consolidados_BaseUrl si existe y no está duplicado
            if (urls.Count == 0 && !string.IsNullOrWhiteSpace(ConfigServiciosExternos.Consolidados_BaseUrl))
            {
                urls.Add(ConfigServiciosExternos.Consolidados_BaseUrl.Trim());
            }

            // 3. Fallback
            if (urls.Count == 0)
            {
                urls.AddRange(UrlsRespaldo);
            }

            return urls.ToArray();
        }

        private ConsolidadosResult<AccCtePpalResponse> ResultadoError(string url, int statusCode, string message)
        {
            return new ConsolidadosResult<AccCtePpalResponse>
            {
                Url = url ?? string.Empty,
                IsSuccess = false,
                StatusCode = statusCode,
                Message = message,
                Data = null
            };
        }

        private ConsolidadosResult<AccCtePpalResponse> ResultadoExito(string url, int statusCode, string message, AccCtePpalResponse data)
        {
            return new ConsolidadosResult<AccCtePpalResponse>
            {
                Url = url ?? string.Empty,
                IsSuccess = true,
                StatusCode = statusCode,
                Message = message,
                Data = data
            };
        }

        private async Task<ConsolidadosResult<AccCtePpalResponse>> EnviarConIteracion(string endpoint, string json, HttpMethod metodo, AccCtePpalResponse clienteParaRetornar)
        {
            string[] urls = ObtenerUrls();
            if (urls.Length == 0)
            {
                return ResultadoError(string.Empty, 400, "No hay URLs de consolidado configuradas");
            }

            string ultimoUrl = string.Empty;
            string ultimoError = string.Empty;

            foreach (string urlBase in urls)
            {
                string baseTrim = urlBase.TrimEnd(new char[] { '\\', '/' });
                string fullUrl = baseTrim + endpoint;
                ultimoUrl = fullUrl;

                try
                {
                    using (HttpClient client = new HttpClient())
                    {
                        client.Timeout = TimeSpan.FromSeconds(15);

                        using (HttpRequestMessage request = new HttpRequestMessage(metodo, fullUrl))
                        {
                            if (!string.IsNullOrEmpty(json))
                            {
                                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                            }

                            HttpResponseMessage response = await client.SendAsync(request);
                            string body = await response.Content.ReadAsStringAsync();

                            if (response.IsSuccessStatusCode)
                            {
                                AccCtePpalResponse data = null;
                                if (metodo == HttpMethod.Get)
                                {
                                    try
                                    {
                                        data = JsonConvert.DeserializeObject<AccCtePpalResponse>(body);
                                    }
                                    catch
                                    {
                                        data = null;
                                    }
                                    return ResultadoExito(fullUrl, (int)response.StatusCode, "Cliente encontrado en consolidado", data);
                                }
                                else
                                {
                                    data = clienteParaRetornar;
                                    return ResultadoExito(fullUrl, (int)response.StatusCode, body, data);
                                }
                            }

                            // Respuesta HTTP del servidor (404, 409, 500, etc.) - no es fallo de red; devolvemos inmediatamente
                            return new ConsolidadosResult<AccCtePpalResponse>
                            {
                                Url = fullUrl,
                                IsSuccess = false,
                                StatusCode = (int)response.StatusCode,
                                Message = body,

                                Data = null
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    ultimoError = "Error de conexión o Timeout: " + ex.Message;
                    continue; // intentar siguiente URL
                }
            }

            return new ConsolidadosResult<AccCtePpalResponse>
            {
                Url = ultimoUrl,
                IsSuccess = false,
                StatusCode = 500,
                Message = "Todas las URLs fallaron. Último error: " + ultimoError,
                Data = null
            };
        }

        /// <summary>[GET] Busca un cliente en el consolidado por cédula + nacionalidad.</summary>
        public async Task<ConsolidadosResult<AccCtePpalResponse>> GetClienteAsync(string cedula, string nacio)
        {
            if (string.IsNullOrEmpty(cedula) || string.IsNullOrEmpty(nacio))
            {
                return ResultadoError(string.Empty, 400, "Parámetros incompletos para consultar (cedula/nacio)");
            }

            string endpoint = GetClienteEndpoint + cedula + "/" + nacio;
            return await EnviarConIteracion(endpoint, null, HttpMethod.Get, null);
        }

        /// <summary>[PUT] Actualiza un cliente existente en el consolidado.</summary>
        public async Task<ConsolidadosResult<AccCtePpalResponse>> ActualizarClienteAsync(string cedula, string nacio, AccCtePpalResponse cliente)
        {
            if (string.IsNullOrEmpty(cedula) || string.IsNullOrEmpty(nacio) || cliente == null)
            {
                return ResultadoError(string.Empty, 400, "Parámetros incompletos para actualizar (cedula/nacio/cliente)");
            }

            string endpoint = ActualizarClienteEndpoint + cedula + "/" + nacio;
            string json = JsonConvert.SerializeObject(cliente);
            return await EnviarConIteracion(endpoint, json, HttpMethod.Put, cliente);
        }

        /// <summary>[POST] Crea un cliente nuevo en el consolidado.</summary>
        public async Task<ConsolidadosResult<AccCtePpalResponse>> CrearClienteAsync(AccCtePpalResponse cliente)
        {
            if (cliente == null)
            {
                return ResultadoError(string.Empty, 400, "Parámetros incompletos para crear cliente (cliente)");
            }

            string endpoint = CrearClienteEndpoint;
            string json = JsonConvert.SerializeObject(cliente);
            return await EnviarConIteracion(endpoint, json, HttpMethod.Post, cliente);
        }
    }
}