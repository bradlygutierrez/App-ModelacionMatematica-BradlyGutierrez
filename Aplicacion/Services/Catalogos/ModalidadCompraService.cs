using Aplicacion.DTOs.Catalogos;
using Aplicacion.DTOs.Utility;
using Aplicacion.Interfaces.Catalogos;

namespace Aplicacion.Services.Catalogos
{
    public class ModalidadCompraService
    {
        private readonly IModalidadCompraRepository _modalidadCompraRepository;

        public ModalidadCompraService(IModalidadCompraRepository modalidadCompraRepository)
        {
            _modalidadCompraRepository = modalidadCompraRepository;
        }

        public async Task<ResponseDto<List<ModalidadCompraDto>>> Lista()
        {
            return await _modalidadCompraRepository.Lista();
        }

        public async Task<ResponseDto<List<ModalidadCompraDto>>> Guardar(ModalidadCompraDto modelo)
        {
            return await _modalidadCompraRepository.Guardar(modelo);
        }

        public async Task<ResponseDto<List<ModalidadCompraDto>>> Editar(ModalidadCompraDto modelo)
        {
            return await _modalidadCompraRepository.Editar(modelo);
        }
    }
}
