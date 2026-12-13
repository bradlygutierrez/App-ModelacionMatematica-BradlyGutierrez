using Aplicacion.DTOs.Utility;

namespace Aplicacion.Interfaces.Administracion
{
    public interface IAutenticacionApiService
    {
        Task<ResponseDto<string>> ObtenerTokenValido();
    }
}

