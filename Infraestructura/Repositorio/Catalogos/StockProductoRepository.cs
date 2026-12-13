using Aplicacion.DTOs.Catalogos;
using Aplicacion.DTOs.Utility;
using Aplicacion.Interfaces.Administracion;
using Aplicacion.Interfaces.Catalogos;
using Application.DTOs;
using Newtonsoft.Json;

namespace Infraestructura.Repositorio.Catalogos
{
    public class StockProductoRepository : IStockProductoRepository
    {
     

        private readonly IApiHttpService _apiHttpService;
        private readonly IAutenticacionApiService _autenticacionApiService;

        public StockProductoRepository(
            IAutenticacionApiService autenticacionApiService, IApiHttpService apiHttpService)
        {
            _autenticacionApiService = autenticacionApiService;
            _apiHttpService = apiHttpService;
        }

        public async Task<ResponseDto<List<StockProductoDto>>> Lista()
        {
            var validarToken = await _autenticacionApiService.ObtenerTokenValido();

            if(!validarToken.Estado)
            {
                return new ResponseDto<List<StockProductoDto>>
                {
                    Estado = false,
                    Data = new List<StockProductoDto>(),
                    Msg = validarToken.Msg,
                };
            }

            var token = validarToken.Data;

            const string endpoint = "api/StockProducto/Listar";

            for (var attempt = 1; attempt <= 2; attempt++)
            {
                try
                {
                    // A request message can only be sent once; create a fresh one for retries.
                   using var response = await _apiHttpService.EnviarSolicitudGet(endpoint, token);
                   var body = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return new ResponseDto<List<StockProductoDto>>
                        {
                            Estado = false,
                            Data = new List<StockProductoDto>(),
                            Msg = $"La API respondió {(int)response.StatusCode} ({response.ReasonPhrase}) en " +
                                  $"{response.RequestMessage?.RequestUri}. Respuesta: {body}"
                        };
                    }

                    if (string.IsNullOrWhiteSpace(body))
                    {
                        return new ResponseDto<List<StockProductoDto>>
                        {
                            Estado = false,
                            Data = new List<StockProductoDto>(),
                            Msg = "La API devolvió una respuesta vacía."
                        };
                    }

                    var result = JsonConvert.DeserializeObject<ResponseDto<List<StockProductoDto>>>(body);

                    if (result == null)
                    {
                        return new ResponseDto<List<StockProductoDto>>
                        {
                            Estado = false,
                            Data = new List<StockProductoDto>(),
                            Msg = "La API devolvió un JSON inválido."
                        };
                    }
                        
                    result.Data ??= new List<StockProductoDto>();
                    result.Estado = true;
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
                    return new ResponseDto<List<StockProductoDto>>
                    {
                        Estado = false,
                        Data = new List<StockProductoDto>(),
                        Msg = $"No fue posible consultar productos: {ex.GetBaseException().Message}"
                    };
                }
            }

            return new ResponseDto<List<StockProductoDto>>
            {
                Estado = false,
                Data = new List<StockProductoDto>(),
                Msg = "No fue posible consultar productos después de reintentar."
            };


        }

        public async Task<ResponseDto<List<CatalogoOption>>> ListaDeEstantes()
        {
            var validarToken = await _autenticacionApiService.ObtenerTokenValido();

            if (!validarToken.Estado)
            {
                return new ResponseDto<List<CatalogoOption>>
                {
                    Estado = false,
                    Data = new List<CatalogoOption>(),
                    Msg = validarToken.Msg,
                };
            }

            var token = validarToken.Data;

            using var response = await _apiHttpService.EnviarSolicitudGet("api/StockProducto/ListaEstantes", token);

            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return new ResponseDto<List<CatalogoOption>>
                {
                    Estado = false,
                    Data = new List<CatalogoOption>(),
                    Msg = $"Error HTTP: {(int)response.StatusCode}"
                };
            }

            var resultado = JsonConvert.DeserializeObject<ResponseDto<List<CatalogoOption>>>(body);

            if(resultado == null)
            {
                return new ResponseDto<List<CatalogoOption>>
                {
                    Estado = false,
                    Data = new List<CatalogoOption>(),
                    Msg = "La API devolvió una respuesta inválida."
                };
            }
            resultado.Data ??= new List<CatalogoOption>();
            resultado.Estado = true;
            return resultado; 
        }

        public async Task<ResponseDto<List<CatalogoOption>>> ListaDeFuentes()
        {
            var validarToken = await _autenticacionApiService.ObtenerTokenValido();

            if (!validarToken.Estado)
            {
                return new ResponseDto<List<CatalogoOption>>
                {
                    Estado = false,
                    Data = new List<CatalogoOption>(),
                    Msg = validarToken.Msg,
                };
            }

            var token = validarToken.Data;

            using var response = await _apiHttpService.EnviarSolicitudGet(
                "api/StockProducto/ListaFuentes",
                token
            );

            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return new ResponseDto<List<CatalogoOption>>
                {
                    Estado = false,
                    Data = new List<CatalogoOption>(),
                    Msg = $"Error HTTP: {(int)response.StatusCode}"
                };
            }

            var resultado =
                JsonConvert.DeserializeObject<ResponseDto<List<CatalogoOption>>>(body);

            if (resultado == null)
            {
                return new ResponseDto<List<CatalogoOption>>
                {
                    Estado = false,
                    Data = new List<CatalogoOption>(),
                    Msg = "La API devolvió una respuesta inválida."
                };
            }

            resultado.Data ??= new List<CatalogoOption>();
            resultado.Estado = true;
            return resultado;
        }

        public async Task<ResponseDto<List<CatalogoOption>>> ListaDeProductos()
        {
            var validarToken = await _autenticacionApiService.ObtenerTokenValido();

            if (!validarToken.Estado)
            {
                return new ResponseDto<List<CatalogoOption>>
                {
                    Estado = false,
                    Data = new List<CatalogoOption>(),
                    Msg = validarToken.Msg,
                };
            }

            var token = validarToken.Data;

            using var response = await _apiHttpService.EnviarSolicitudGet(
                "api/StockProducto/ListaProductos",
                token
            );

            if (!response.IsSuccessStatusCode) {
                return new ResponseDto<List<CatalogoOption>>
                {
                    Estado = false,
                    Data = new List<CatalogoOption>(),
                    Msg = $"Error HTTP: {(int)response.StatusCode}"
                };
            
            
            }

            var body = await response.Content.ReadAsStringAsync();

            var resultado =
                JsonConvert.DeserializeObject<ResponseDto<List<CatalogoOption>>>(body);

            if (resultado == null)
            {
                return new ResponseDto<List<CatalogoOption>>
                {
                    Data = new List<CatalogoOption>(),
                    Msg = "El Api devolvió un resultado inválido",
                    Estado = false
                };
            }

            resultado.Data ??= new List<CatalogoOption>();
            resultado.Estado = true;
            return resultado;

        }

        public async Task<ResponseDto<List<CatalogoOption>>> ListaDeProyectos()
        {

            var validarToken = await _autenticacionApiService.ObtenerTokenValido();

            if (!validarToken.Estado)
            {
                return new ResponseDto<List<CatalogoOption>>
                {
                    Estado = false,
                    Data = new List<CatalogoOption>(),
                    Msg = validarToken.Msg,
                };
            }

            var token = validarToken.Data;

            using var respuesta = await _apiHttpService.EnviarSolicitudGet("api/StockProducto/ListaProyectos", token);

            var body = await respuesta.Content.ReadAsStringAsync();

            if (!respuesta.IsSuccessStatusCode)
            {
                return new ResponseDto<List<CatalogoOption>>
                {
                    Estado = false,
                    Data = new List<CatalogoOption>(),
                    Msg = $"Error HTTP: {(int)respuesta.StatusCode}"
                }; 
            }

            var resultado = JsonConvert.DeserializeObject<ResponseDto<List<CatalogoOption>>>(body);

            if (resultado == null)
            {
                return new ResponseDto<List<CatalogoOption>>
                {
                    Estado = false,
                    Data = new List<CatalogoOption>(),
                    Msg = "La API devolvió una respuesta inválida."
                };
            }

            resultado.Data ??= new List<CatalogoOption>();            
            resultado.Estado = true;
            return resultado;
        }

        public async Task<ResponseDto<List<StockProductoDto>>> Crear(StockProductoDto modelo)
        {
            var validarToken = await _autenticacionApiService.ObtenerTokenValido();

            if (!validarToken.Estado)
            {
                return new ResponseDto<List<StockProductoDto>>
                {
                    Estado = false,
                    Data = new List<StockProductoDto>(),
                    Msg = validarToken.Msg
                };
            }

            const string endpoint = "api/StockProducto/Guardar";

            try
            {
                using var respuesta = await _apiHttpService.EnviarSolicitudPost(
                    endpoint,
                    validarToken.Data,
                    modelo
                );

                var json = await respuesta.Content.ReadAsStringAsync();

                if (!respuesta.IsSuccessStatusCode)
                {
                    return new ResponseDto<List<StockProductoDto>>
                    {
                        Estado = false,
                        Data = new List<StockProductoDto>(),
                        Msg = $"La API rechazó el registro ({(int)respuesta.StatusCode}): {json}"
                    };
                }

                var resultado = string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonConvert.DeserializeObject<ResponseDto<StockProductoDto>>(json);

                if (resultado == null)
                {
                    resultado = new ResponseDto<StockProductoDto>();
                }

                var listaActualizada = await Lista();

                if (!listaActualizada.Estado)
                {
                    return new ResponseDto<List<StockProductoDto>>
                    {
                        Estado = true,
                        Data = new List<StockProductoDto>(),
                        Msg = "El producto se registró correctamente, pero no fue posible actualizar la lista."
                    };
                }

                return new ResponseDto<List<StockProductoDto>>
                {
                    Estado = true,
                    Data = listaActualizada.Data,
                    Msg = resultado.Msg ?? "Stock del producto registrado correctamente."
                };
            }
            catch (HttpRequestException ex)
            {
                return new ResponseDto<List<StockProductoDto>>
                {
                    Estado = false,
                    Data = new List<StockProductoDto>(),
                    Msg = $"Error de comunicación con la API: {ex.Message}"
                };
            }
            catch (JsonException ex)
            {
                return new ResponseDto<List<StockProductoDto>>
                {
                    Estado = false,
                    Data = new List<StockProductoDto>(),
                    Msg = $"Error al interpretar la respuesta de la API: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto<List<StockProductoDto>>> Editar(StockProductoDto modelo)
        {
            var validarToken = await _autenticacionApiService.ObtenerTokenValido();

            if (!validarToken.Estado)
            {
                return new ResponseDto<List<StockProductoDto>>
                {
                    Estado = false,
                    Data = new List<StockProductoDto>(),
                    Msg = validarToken.Msg
                };
            }

            const string endpoint = "api/StockProducto/Editar";

            try
            {
                using var respuesta = await _apiHttpService.EnviarSolicitudPut(
                    endpoint,
                    validarToken.Data,
                    modelo
                );

                var json = await respuesta.Content.ReadAsStringAsync();

                if (!respuesta.IsSuccessStatusCode)
                {
                    return new ResponseDto<List<StockProductoDto>>
                    {
                        Estado = false,
                        Data = new List<StockProductoDto>(),
                        Msg = $"La API rechazó la actualización ({(int)respuesta.StatusCode}): {json}"
                    };
                }

                var resultado = string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonConvert.DeserializeObject<ResponseDto<bool>>(json);

                if (resultado == null)
                {
                    resultado = new ResponseDto<bool>();
                }

                var listaActualizada = await Lista();

                if (!listaActualizada.Estado)
                {
                    return new ResponseDto<List<StockProductoDto>>
                    {
                        Estado = true,
                        Data = new List<StockProductoDto>(),
                        Msg = "El producto se actualizó correctamente, pero no fue posible actualizar la lista."
                    };
                }

                return new ResponseDto<List<StockProductoDto>>
                {
                    Estado = true,
                    Data = listaActualizada.Data,
                    Msg = resultado.Msg ?? "Stock del producto actualizado correctamente."
                };
            }
            catch (HttpRequestException ex)
            {
                return new ResponseDto<List<StockProductoDto>>
                {
                    Estado = false,
                    Data = new List<StockProductoDto>(),
                    Msg = $"Error de comunicación con la API: {ex.GetBaseException().Message}"
                };
            }
            catch (JsonException ex)
            {
                return new ResponseDto<List<StockProductoDto>>
                {
                    Estado = false,
                    Data = new List<StockProductoDto>(),
                    Msg = $"Error al interpretar la respuesta de la API: {ex.Message}"
                };
            }
        }

    }
}
