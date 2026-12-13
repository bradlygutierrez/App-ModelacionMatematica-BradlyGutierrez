using Aplicacion.DTOs.Catalogos;
using Aplicacion.DTOs.Utility;
using Aplicacion.Interfaces.Administracion;
using Aplicacion.Interfaces.Catalogos;
using Infraestructura.Repositorio.Administracion;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace Infraestructura.Repositorio.Catalogos
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly HttpClient _httpClient;
        private readonly IApiRepository _serviciosApi;

        public ProductoRepository(IApiRepository serviciosApi, IHttpClientFactory httpClientFactory)
        {

            _serviciosApi = serviciosApi;
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<ResponseDto<List<ProductoDto>>> Lista()
        {
            var token = JwtTokenStore.GetToken();
            if (string.IsNullOrWhiteSpace(token))
            {
                try
                {
                    token = await _serviciosApi.ObtenerToken();
                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        JwtTokenStore.SetToken(token);
                    }
                }
                catch (Exception ex)
                {
                    return new ResponseDto<List<ProductoDto>>
                    {
                        Estado = false,
                        Data = new List<ProductoDto>(),
                        Msg = $"No fue posible obtener el token de autenticación: {ex.GetBaseException().Message}"
                    };
                }

                if (string.IsNullOrWhiteSpace(token))
                {
                    return new ResponseDto<List<ProductoDto>>
                    {
                        Estado = false,
                        Data = new List<ProductoDto>(),
                        Msg = "La API no devolvió un token de autenticación."
                    };
                }
            }

            const string endpoint = "api/Producto/ListarProductos";

            for (var attempt = 1; attempt <= 2; attempt++)
            {
                try
                {
                    // A request message can only be sent once; create a fresh one for retries.
                    using var request = new HttpRequestMessage(HttpMethod.Get, endpoint)
                    {
                        Version = HttpVersion.Version11,
                        VersionPolicy = HttpVersionPolicy.RequestVersionExact
                    };
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    using var response = await _httpClient.SendAsync(
                        request,
                        HttpCompletionOption.ResponseHeadersRead);
                    var body = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return new ResponseDto<List<ProductoDto>>
                        {
                            Estado = false,
                            Data = new List<ProductoDto>(),
                            Msg = $"La API respondió {(int)response.StatusCode} ({response.ReasonPhrase}) en " +
                                  $"{response.RequestMessage?.RequestUri}. Respuesta: {body}"
                        };
                    }

                    if (string.IsNullOrWhiteSpace(body))
                    {
                        return new ResponseDto<List<ProductoDto>>
                        {
                            Estado = false,
                            Data = new List<ProductoDto>(),
                            Msg = "La API devolvió una respuesta vacía."
                        };
                    }

                    var result = JsonConvert.DeserializeObject<ResponseDto<List<ProductoDto>>>(body);
                    if (result == null)
                    {
                        return new ResponseDto<List<ProductoDto>>
                        {
                            Estado = false,
                            Data = new List<ProductoDto>(),
                            Msg = "La API devolvió un JSON inválido."
                        };
                    }

                    result.Estado = true;
                    result.Data ??= new List<ProductoDto>();
                    return result;
                }
                catch (HttpRequestException) when (attempt == 1)
                {
                    // The server/proxy closed the connection before sending headers.
                    // Retry once on a new connection; the request is safe because it is GET.
                    await Task.Delay(TimeSpan.FromMilliseconds(250));
                }
                catch (HttpRequestException ex)
                {
                    return new ResponseDto<List<ProductoDto>>
                    {
                        Estado = false,
                        Data = new List<ProductoDto>(),
                        Msg = $"No fue posible consultar productos: {ex.GetBaseException().Message}"
                    };
                }
            }

            return new ResponseDto<List<ProductoDto>>
            {
                Estado = false,
                Data = new List<ProductoDto>(),
                Msg = "No fue posible consultar productos después de reintentar."
            };
        }

        public async Task<ResponseDto<List<cboRenglon>>> ListaDeRenglones()
        {
            var rsp = new ResponseDto<List<cboRenglon>>();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", JwtTokenStore.GetToken());
            var response = await _httpClient.GetAsync("api/Producto/ListaRenglon");

            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                rsp = JsonConvert.DeserializeObject<ResponseDto<List<cboRenglon>>>(json_respuesta);
                rsp.Estado = true;
            }

            return rsp;
        }

        public async Task<ResponseDto<List<cboUnidadMedida>>> ListaUM()
        {
            var rsp = new ResponseDto<List<cboUnidadMedida>>();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", JwtTokenStore.GetToken());
            var response = await _httpClient.GetAsync("api/Producto/ListaUM");

            if (response.IsSuccessStatusCode)
            {
                var json_respuesta = await response.Content.ReadAsStringAsync();
                rsp = JsonConvert.DeserializeObject<ResponseDto<List<cboUnidadMedida>>>(json_respuesta);
                rsp.Estado = true;
            }
            return rsp;
        }
        public async Task<ResponseDto<List<ProductoDto>>> Crear(ProductoDto modelo)
        {
            var rsp = new ResponseDto<List<ProductoDto>>();

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", JwtTokenStore.GetToken());
            var content = new StringContent(JsonConvert.SerializeObject(modelo), Encoding.UTF8, "application/json");
            var respuesta = await _httpClient.PostAsync("api/Producto/Guardar", content);
            if (respuesta.IsSuccessStatusCode)
            {
                var json = await respuesta.Content.ReadAsStringAsync();
                var producto = string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonConvert.DeserializeObject<ResponseDto<ProductoDto>>(json);

                rsp.Estado = true;
                rsp.Msg = producto?.Msg ?? "Producto registrado correctamente.";
                var productoGuardado = producto?.Data ?? modelo;
                productoGuardado.DescripcionUm = modelo.DescripcionUm;
                productoGuardado.NombreRenglon = modelo.NombreRenglon;
                rsp.Objeto = productoGuardado;
            }
            else
            {
                var detalle = await respuesta.Content.ReadAsStringAsync();
                rsp.Estado = false;
                rsp.Msg = $"La API rechazó el registro ({(int)respuesta.StatusCode}): {detalle}";
                rsp.Objeto = null;
            }
            return rsp;
        }

        public async Task<ResponseDto<List<ProductoDto>>> Editar(ProductoDto modelo)
        {
            var rsp = new ResponseDto<List<ProductoDto>>();

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", JwtTokenStore.GetToken());
            var content = new StringContent(JsonConvert.SerializeObject(modelo), Encoding.UTF8, "application/json");
            var respuesta = await _httpClient.PutAsync("api/Producto/Editar", content);
            if (respuesta.IsSuccessStatusCode)
            {
                var json = await respuesta.Content.ReadAsStringAsync();
                var producto = JsonConvert.DeserializeObject<ResponseDto<bool>>(json);
                if (producto.Data)
                {
                    rsp.Estado = true;
                    rsp.Msg = producto.Msg;
                    rsp.Objeto = modelo;
                }
                else
                {
                    rsp.Estado = false;
                    rsp.Msg = producto.Msg;
                    rsp.Objeto = null;
                }
            }
            else
            {
                var detalle = await respuesta.Content.ReadAsStringAsync();
                rsp.Estado = false;
                rsp.Msg = $"La API rechazó la actualización ({(int)respuesta.StatusCode}): {detalle}";
                rsp.Objeto = null;
            }
            return rsp;
        }

    }

}
