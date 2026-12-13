using Aplicacion.DTOs.Administracion;
using Aplicacion.DTOs.Utility;
using Aplicacion.Interfaces.Administracion;

namespace Aplicacion.Services.Administracion
{
    public class AccesoService
    {
        private readonly IAccesoRepository _accesoRepository;

        public AccesoService(IAccesoRepository accesoRepository)
        {
            _accesoRepository = accesoRepository;
        }

        public async Task<ResponseDto<UsuarioDto>> ObtenerCredenciales(LoginDto login)
        {
            var rsp = new ResponseDto<UsuarioDto>();
            rsp = await _accesoRepository.ObtenerCredenciales(login);
            return rsp;
        }
    }
}
