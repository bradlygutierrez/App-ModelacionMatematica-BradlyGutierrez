using Aplicacion.DTOs.Administracion;
using Aplicacion.Interfaces.Administracion;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;


namespace Infraestructura.Repositorio.Administracion
{
    public class ApiRepository : IApiRepository
    {
        private static String _usuario;
        private static String _clave;
        private static String _urlApi;

        public ApiRepository()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // Ahora SetBasePath estará disponible
                .AddJsonFile("appsettings.json").Build();

            _usuario = builder.GetSection("ApiSettings:usuario").Value!;
            _clave = builder.GetSection("ApiSettings:clave").Value!;
            _urlApi = builder.GetSection("ApiSettings:baseUrl").Value!;
        }


        public async Task<string> ObtenerToken()
        {
            using var client = new HttpClient
            {
                BaseAddress = new Uri(_urlApi.TrimEnd('/') + "/")
            };
            var credenciales = new CredencialesDto
            {
                usuario = _usuario,
                clave = _clave
            };

            var content = new StringContent(JsonConvert.SerializeObject(credenciales), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync("api/Autenticacion/GenerarToken", content);
            var json_respuesta = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"La API rechazó la autenticación ({(int)response.StatusCode} {response.ReasonPhrase}). " +
                    $"Respuesta: {json_respuesta}");
            }

            var resultado = JsonConvert.DeserializeObject<ResultadoCredencialesDto>(json_respuesta);
            if (resultado == null || string.IsNullOrWhiteSpace(resultado.Token))
            {
                throw new InvalidOperationException("La API respondió correctamente, pero no devolvió un token válido.");
            }

            return resultado.Token;
        }
    }
}
