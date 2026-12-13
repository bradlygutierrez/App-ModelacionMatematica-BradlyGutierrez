using Aplicacion.Interfaces.Administracion;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;

using System.Text;

namespace Aplicacion.Services.Administracion
{
    public class ApiHttpService : IApiHttpService
    {
        private readonly HttpClient _httpClient;

        public ApiHttpService(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<HttpResponseMessage> EnviarSolicitudGet(string endpoint, string token)
        {
               using var request = new HttpRequestMessage(HttpMethod.Get, endpoint)
                {
                    Version = HttpVersion.Version11,
                    VersionPolicy = HttpVersionPolicy.RequestVersionExact
                };

            ConfigHttpRequest(request, token);


            return await _httpClient.SendAsync(
                    request,
                    HttpCompletionOption.ResponseHeadersRead
                );   
        }

        public async Task<HttpResponseMessage> EnviarSolicitudPost<T>(string endpoint, string token, T modelo)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Version = HttpVersion.Version11,
                VersionPolicy = HttpVersionPolicy.RequestVersionExact
            };

            ConfigHttpRequest(request, token, modelo);

            return await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
        }

        public async Task<HttpResponseMessage> EnviarSolicitudPut<T>(string endpoint, string token, T modelo)
        {
            using var request = new HttpRequestMessage(HttpMethod.Put, endpoint)
            {
                Version = HttpVersion.Version11,
                VersionPolicy = HttpVersionPolicy.RequestVersionExact
            };

            ConfigHttpRequest(request, token, modelo);

            return await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
        }

        private void ConfigHttpRequest(HttpRequestMessage request, string token)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

           // request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        private void ConfigHttpRequest<T>(HttpRequestMessage request, string token,T modelo )
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            //request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var content = new StringContent(JsonConvert.SerializeObject(modelo), Encoding.UTF8, "application/json");

            request.Content = content;

        }
    }
}
