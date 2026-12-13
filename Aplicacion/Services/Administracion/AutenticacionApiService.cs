using Aplicacion.DTOs.Utility;
using System.Net.Http.Headers;
using Aplicacion.Interfaces.Administracion;
using System;
using System.Collections.Generic;
using System.Text;


/* 
 * Documentación creada por: Bradly Gutierrez
 * * Clase de servicio para la autenticación de la API.
 * La función para validar el token válido que se encontraba en los repositorios de los catálogos, 
 * se movió a esta clase de servicio para centralizar la lógica de autenticación y evitar duplicación de código.
 */


namespace Aplicacion.Services.Administracion
{
    public class AutenticacionApiService : IAutenticacionApiService
    {

        private readonly IApiRepository _serviciosApi;

        public AutenticacionApiService(IApiRepository serviciosApi)
        {
            _serviciosApi = serviciosApi;
        }
        public async Task<ResponseDto<string>> ObtenerTokenValido()
        {
            var token = JwtTokenStore.GetToken();

            try
            {
                token = await _serviciosApi.ObtenerToken();

                if (!string.IsNullOrWhiteSpace(token))
                {
                    JwtTokenStore.SetToken(token);

                    return new ResponseDto<string>
                    {
                        Estado = true,
                        Data = token,
                    };
                }

                return new ResponseDto<string>
                {
                    Estado = false,
                    Msg = "La API no devolvió un token de autenticación.",
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<string>
                {
                    Estado = false,
                    Msg = $"No fue posible obtener el token: {ex.GetBaseException().Message}",
                };
            }

        }
    }
}
