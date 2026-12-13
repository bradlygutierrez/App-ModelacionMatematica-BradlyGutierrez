using System;
using System.Collections.Generic;
using System.Text;
using Aplicacion.DTOs.Catalogos;
using Aplicacion.DTOs.Utility;
using Application.DTOs;

namespace Aplicacion.Interfaces.Catalogos
{
    public interface IStockProductoRepository
    {
        Task<ResponseDto<List<StockProductoDto>>> Lista();
        Task<ResponseDto<List<CatalogoOption>>> ListaDeProductos();

        Task<ResponseDto<List<CatalogoOption>>> ListaDeEstantes();
        
        Task<ResponseDto<List<CatalogoOption>>> ListaDeProyectos();

        Task<ResponseDto<List<CatalogoOption>>> ListaDeFuentes();

        Task<ResponseDto<List<StockProductoDto>>> Crear(StockProductoDto modelo);

        Task<ResponseDto<List<StockProductoDto>>> Editar(StockProductoDto modelo);
    }
}
