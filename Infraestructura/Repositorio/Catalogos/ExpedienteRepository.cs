using Aplicacion.DTOs.Catalogos;
using Aplicacion.DTOs.Utility;
using Aplicacion.Interfaces.Administracion;
using Aplicacion.Interfaces.Catalogos;
using Application.DTOs;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infraestructura.Repositorio.Catalogos
{
    public class ExpedienteRepository : IExpedienteRepository
    {
        private readonly IApiHttpService _apiHttpService;
        private readonly IAutenticacionApiService _autenticacionApiService;

        public ExpedienteRepository(IApiHttpService apiHttpService, IAutenticacionApiService autenticacionApiService)
        {
            _apiHttpService = apiHttpService;
            _autenticacionApiService = autenticacionApiService;
        }

        public async Task<ResponseDto<List<ExpedienteDto>>> Lista()
        {
            var validarToken = await _autenticacionApiService.ObtenerTokenValido();

            if (!validarToken.Estado)
            {
                return new ResponseDto<List<ExpedienteDto>>
                {
                    Estado = false,
                    Data = new List<ExpedienteDto>(),
                    Msg = validarToken.Msg,
                };
            }

            var token = validarToken.Data;

            const string endpoint = "api/Expediente/Listar";

            for (var attempt = 1; attempt <= 2; attempt++)
            {
                try
                {
                    // A request message can only be sent once; create a fresh one for retries.
                    using var response = await _apiHttpService.EnviarSolicitudGet(endpoint, token);
                    var body = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return new ResponseDto<List<ExpedienteDto>>
                        {
                            Estado = false,
                            Data = new List<ExpedienteDto>(),
                            Msg = $"La API respondió {(int)response.StatusCode} ({response.ReasonPhrase}) en " +
                                  $"{response.RequestMessage?.RequestUri}. Respuesta: {body}"
                        };
                    }

                    if (string.IsNullOrWhiteSpace(body))
                    {
                        return new ResponseDto<List<ExpedienteDto>>
                        {
                            Estado = false,
                            Data = new List<ExpedienteDto>(),
                            Msg = "La API devolvió una respuesta vacía."
                        };
                    }

                    var result = JsonConvert.DeserializeObject<ResponseDto<List<ExpedienteDto>>>(body);

                    if (result == null)
                    {
                        return new ResponseDto<List<ExpedienteDto>>
                        {
                            Estado = false,
                            Data = new List<ExpedienteDto>(),
                            Msg = "La API devolvió un JSON inválido."
                        };
                    }

                    result.Data ??= new List<ExpedienteDto>();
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
                    return new ResponseDto<List<ExpedienteDto>>
                    {
                        Estado = false,
                        Data = new List<ExpedienteDto>(),
                        Msg = $"No fue posible consultar los expedientes: {ex.GetBaseException().Message}"
                    };
                }
            }

            return new ResponseDto<List<ExpedienteDto>>
            {
                Estado = false,
                Data = new List<ExpedienteDto>(),
                Msg = "No fue posible consultar los expedientes después de reintentar."
            };
        }

        public async Task<ResponseDto<List<CatalogoOption>>> ListaFuentes()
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
                "api/Expediente/ListaFuentes",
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

        public async Task<ResponseDto<List<CatalogoOption>>> ListaModalidades()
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
                "api/Expediente/ListaModalidades",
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

        public async Task<ResponseDto<List<ExpedienteDto>>> Crear(ExpedienteDto modelo)
        {
            var validarToken = await _autenticacionApiService.ObtenerTokenValido();

            if (!validarToken.Estado)
            {
                return new ResponseDto<List<ExpedienteDto>>
                {
                    Estado = false,
                    Data = new List<ExpedienteDto>(),
                    Msg = validarToken.Msg
                };
            }

            const string endpoint = "api/Expediente/Guardar";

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
                    return new ResponseDto<List<ExpedienteDto>>
                    {
                        Estado = false,
                        Data = new List<ExpedienteDto>(),
                        Msg = $"La API rechazó el registro ({(int)respuesta.StatusCode}): {json}"
                    };
                }

                var resultado = string.IsNullOrWhiteSpace(json)
                    ? null
                    : JsonConvert.DeserializeObject<ResponseDto<ExpedienteDto>>(json);

                if (resultado == null)
                {
                    resultado = new ResponseDto<ExpedienteDto>();
                }

                var listaActualizada = await Lista();

                if (!listaActualizada.Estado)
                {
                    return new ResponseDto<List<ExpedienteDto>>
                    {
                        Estado = true,
                        Data = new List<ExpedienteDto>(),
                        Msg = "El expediente se registró correctamente, pero no fue posible actualizar la lista."
                    };
                }

                return new ResponseDto<List<ExpedienteDto>>
                {
                    Estado = true,
                    Data = listaActualizada.Data,
                    Msg = resultado.Msg ?? "El expediente se registró correctamente."
                };
            }
            catch (HttpRequestException ex)
            {
                return new ResponseDto<List<ExpedienteDto>>
                {
                    Estado = false,
                    Data = new List<ExpedienteDto>(),
                    Msg = $"Error de comunicación con la API: {ex.Message}"
                };
            }
            catch (JsonException ex)
            {
                return new ResponseDto<List<ExpedienteDto>>
                {
                    Estado = false,
                    Data = new List<ExpedienteDto>(),
                    Msg = $"Error al interpretar la respuesta de la API: {ex.Message}"
                };
            }
        }

        public async Task<ResponseDto<List<ExpedienteDto>>> Editar(ExpedienteDto modelo)
        {
            var validarToken = await _autenticacionApiService.ObtenerTokenValido();

            if (!validarToken.Estado)
            {
                return new ResponseDto<List<ExpedienteDto>>
                {
                    Estado = false,
                    Data = new List<ExpedienteDto>(),
                    Msg = validarToken.Msg
                };
            }

            const string endpoint = "api/Expediente/Editar";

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
                    return new ResponseDto<List<ExpedienteDto>>
                    {
                        Estado = false,
                        Data = new List<ExpedienteDto>(),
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
                    return new ResponseDto<List<ExpedienteDto>>
                    {
                        Estado = true,
                        Data = new List<ExpedienteDto>(),
                        Msg = "El expediente se actualizó correctamente, pero no fue posible actualizar la lista."
                    };
                }

                return new ResponseDto<List<ExpedienteDto>>
                {
                    Estado = true,
                    Data = listaActualizada.Data,
                    Msg = resultado.Msg ?? "El expediente se actualizó correctamente."
                };
            }
            catch (HttpRequestException ex)
            {
                return new ResponseDto<List<ExpedienteDto>>
                {
                    Estado = false,
                    Data = new List<ExpedienteDto>(),
                    Msg = $"Error de comunicación con la API: {ex.GetBaseException().Message}"
                };
            }
            catch (JsonException ex)
            {
                return new ResponseDto<List<ExpedienteDto>>
                {
                    Estado = false,
                    Data = new List<ExpedienteDto>(),
                    Msg = $"Error al interpretar la respuesta de la API: {ex.Message}"
                };
            }
        }
    }
    
} 
