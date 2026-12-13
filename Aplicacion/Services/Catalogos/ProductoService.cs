using Aplicacion.DTOs.Catalogos;
using Aplicacion.DTOs.Utility;
using Aplicacion.Interfaces.Catalogos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicacion.Services.Catalogos
{
    public class ProductoService
    {
        private readonly IProductoRepository _productoRepository;

        public ProductoService(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
        }

        public async Task<ResponseDto<List<ProductoDto>>> Lista()
        {
            var rsp = new ResponseDto<List<ProductoDto>>();
            rsp = await _productoRepository.Lista();
            return rsp;
        }

        public async Task<ResponseDto<List<cboRenglon>>> ListaDeRenglones()
        {
            var rsp = new ResponseDto<List<cboRenglon>>();
            rsp = await _productoRepository.ListaDeRenglones();
            return rsp;
        }

        public async Task<ResponseDto<List<cboUnidadMedida>>> ListaUM()
        {
            var rsp = new ResponseDto<List<cboUnidadMedida>>();
            rsp = await _productoRepository.ListaUM();
            return rsp;
        }

        public async Task<ResponseDto<List<ProductoDto>>> Crear(ProductoDto modelo)
        {
            var rsp = new ResponseDto<List<ProductoDto>>();
            rsp = await _productoRepository.Crear(modelo);
            return rsp;
        }

        public async Task<ResponseDto<List<ProductoDto>>> Editar(ProductoDto modelo)
        {
            var rsp = new ResponseDto<List<ProductoDto>>();
            rsp = await _productoRepository.Editar(modelo);
            return rsp;
        }
    }
}
