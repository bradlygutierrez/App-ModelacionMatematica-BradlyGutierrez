using Aplicacion.DTOs.Catalogos;
using Aplicacion.DTOs.Utility;


namespace Aplicacion.Interfaces.Catalogos
{
    public interface IExpedienteRepository
    {
        Task<ResponseDto<List<ExpedienteDto>>> Lista();

        Task<ResponseDto<List<CatalogoOption>>> ListaModalidades();

        Task<ResponseDto<List<CatalogoOption>>> ListaFuentes();
        
        Task<ResponseDto<List<ExpedienteDto>>> Crear(ExpedienteDto modelo);

        Task<ResponseDto<List<ExpedienteDto>>> Editar(ExpedienteDto modelo);
    }
}
