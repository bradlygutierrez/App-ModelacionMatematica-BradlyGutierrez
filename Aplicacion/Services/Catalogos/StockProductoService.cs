using Aplicacion.DTOs.Catalogos;
using Aplicacion.DTOs.Utility;
using Aplicacion.Interfaces.Catalogos;
using Application.DTOs;

namespace Aplicacion.Services.Catalogos
{
    public class StockProductoService
    {
        readonly IStockProductoRepository _stockProductoRepository;
        public StockProductoService(IStockProductoRepository stockProductoRepository)
        {
            _stockProductoRepository = stockProductoRepository;
        }

        public async Task<ResponseDto<List<StockProductoDto>>> Lista()
        {
            var rsp = new ResponseDto<List<StockProductoDto>>();
            rsp = await _stockProductoRepository.Lista();
            return rsp;
        }

        public async Task<ResponseDto<List<CatalogoOption>>> ListaDeEstantes()
        {
            return await _stockProductoRepository.ListaDeEstantes();
        }

        public async Task<ResponseDto<List<CatalogoOption>>> ListaDeProductos()
        {
            return await _stockProductoRepository.ListaDeProductos();
        }

        public async Task<ResponseDto<List<CatalogoOption>>> ListaDeProyectos()
        {
            return await _stockProductoRepository.ListaDeProyectos();
        }

        public async Task<ResponseDto<List<CatalogoOption>>> ListaDeFuentes()
        {
            return await _stockProductoRepository.ListaDeFuentes();
        }

        public async Task<ResponseDto<List<StockProductoDto>>> Crear(StockProductoDto modelo)
        {
            return await _stockProductoRepository.Crear(modelo);
        }

        public async Task<ResponseDto<List<StockProductoDto>>> Editar(StockProductoDto modelo)
        {
            return await _stockProductoRepository.Editar(modelo);
        }
    }
}
