using System.Net;
using System.Net.Http.Headers;

namespace Aplicacion.Interfaces.Administracion
{
    public interface IApiHttpService
    {
        Task<HttpResponseMessage> EnviarSolicitudGet(string endpoint, string token);

        Task<HttpResponseMessage> EnviarSolicitudPost<T>(string endpoint, string token, T modelo);
        Task<HttpResponseMessage> EnviarSolicitudPut<T>(string endpoint, string token, T modelo);
    }
}
