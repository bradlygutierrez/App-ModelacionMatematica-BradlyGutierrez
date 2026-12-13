using Aplicacion.DTOs.Catalogos;
using Aplicacion.DTOs.Utility;
using Aplicacion.Interfaces.Catalogos;
using Application.DTOs;

namespace Aplicacion.Services.Catalogos
{
    public class ExpedienteService
    {
        private readonly IExpedienteRepository _expedienteRepository;

        public ExpedienteService(IExpedienteRepository expedienteRepository)
        {
            _expedienteRepository = expedienteRepository;
        }

        public async Task<ResponseDto<List<ExpedienteDto>>> Lista()
        {
            return await _expedienteRepository.Lista();
        }

        public async Task<ResponseDto<List<CatalogoOption>>> ListaModalidades()
        {
            return await _expedienteRepository.ListaModalidades();
        }

        public async Task<ResponseDto<List<CatalogoOption>>> ListaFuentes()
        {
            return await _expedienteRepository.ListaFuentes();
        }

        public async Task<ResponseDto<List<ExpedienteDto>>> Crear(ExpedienteDto modelo)
        {
            return await _expedienteRepository.Crear(modelo);
        }

        public async Task<ResponseDto<List<ExpedienteDto>>> Editar(ExpedienteDto modelo)
        {
            return await _expedienteRepository.Editar(modelo);
        }
    }
}
