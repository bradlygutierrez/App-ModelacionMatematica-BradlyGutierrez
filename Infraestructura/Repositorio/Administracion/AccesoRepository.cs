using Aplicacion.DTOs.Administracion;
using Aplicacion.DTOs.Utility;
using Aplicacion.Interfaces.Administracion;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace Infraestructura.Repositorio.Administracion
{
    public class AccesoRepository : IAccesoRepository
    {
        private readonly HttpClient _httpClient;
        private readonly IApiRepository _servicioApi;

        public AccesoRepository(IApiRepository servicioApi, IHttpClientFactory httpClientFactory)
        {
            _servicioApi = servicioApi;
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<ResponseDto<UsuarioDto>> ObtenerCredenciales(LoginDto login)
        {
            var rsp = new ResponseDto<UsuarioDto>();

            string _token = await _servicioApi.ObtenerToken();

            JwtTokenStore.SetToken(_token);

            // Asignar el token dinámicamente antes de la solicitud
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);



            var content = new StringContent(JsonConvert.SerializeObject(login), Encoding.UTF8, "application/json");
            var respuesta = await _httpClient.PostAsync("api/Administracion/Login", content);
            if (respuesta.IsSuccessStatusCode)
            {
                var json = await respuesta.Content.ReadAsStringAsync();
                var usuario = JsonConvert.DeserializeObject<ResponseDto<UsuarioDto>>(json);
                rsp.Objeto = usuario.Data;
                if (usuario.Data != null) 
                {
                    rsp.Estado = true;
                    rsp.Msg = "Autenticación exitosa";
                    JwtTokenStore.SetToken(_token);
                }
                else
                {
                    rsp.Estado = false;
                    rsp.Msg = "Autenticación no exitosa";
                }
            }
            return rsp;
        }
    }
}
