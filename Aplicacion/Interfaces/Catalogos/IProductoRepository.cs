using Aplicacion.DTOs.Catalogos;
using Aplicacion.DTOs.Utility;

namespace Aplicacion.Interfaces.Catalogos
{
     public interface IProductoRepository
    {
        Task<ResponseDto<List<ProductoDto>>> Lista();
        Task<ResponseDto<List<cboUnidadMedida>>> ListaUM();
        Task<ResponseDto<List<cboRenglon>>> ListaDeRenglones();
        Task<ResponseDto<List<ProductoDto>>> Crear(ProductoDto modelo);
        Task<ResponseDto<List<ProductoDto>>> Editar(ProductoDto modelo);

    }
}
