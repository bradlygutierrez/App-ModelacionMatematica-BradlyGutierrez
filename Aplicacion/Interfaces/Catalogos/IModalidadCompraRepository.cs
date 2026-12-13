using Aplicacion.DTOs.Catalogos;
using Aplicacion.DTOs.Utility;

namespace Aplicacion.Interfaces.Catalogos
{
    public interface IModalidadCompraRepository
    {
        public Task<ResponseDto<List<ModalidadCompraDto>>> Lista();
        public Task<ResponseDto<List<ModalidadCompraDto>>> Guardar(ModalidadCompraDto modelo);
        public Task<ResponseDto<List<ModalidadCompraDto>>> Editar(ModalidadCompraDto modelo);
    }
}
