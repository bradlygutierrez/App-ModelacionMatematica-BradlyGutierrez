using Aplicacion.DTOs.Catalogos;
using Aplicacion.Services.Catalogos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App_BradlyGutierrez.Areas.Catalogos.Controllers
{
    [Authorize (Roles = "Administrador, Responsable de Bodega, Ayudante de Bodega")]
    [Area("Catalogos")]
    public class ProductoController : Controller
    {
        private readonly ProductoService _productoService;

        public ProductoController(ProductoService productoService)
        {
            _productoService = productoService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var rsp = await _productoService.Lista();

            if (rsp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, new { data = rsp.Data });
            }

            return BadRequest(rsp);
        }

        [HttpGet]
        public async Task<IActionResult> ListaUM()
        {
            try
            {
                var rsp = await _productoService.ListaUM();

                if (rsp.Estado)
                {
                    return StatusCode(StatusCodes.Status200OK, new { data = rsp.Data });
                }

                return BadRequest(rsp);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public async Task<IActionResult> ListaRenglon()
        {
            try
            {
                var rsp = await _productoService.ListaDeRenglones();

                if (rsp.Estado)
                {
                    return StatusCode(StatusCodes.Status200OK, new { data = rsp.Data });
                }
                return BadRequest(rsp);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        [HttpPost]
        public async Task<IActionResult> Guardar([FromBody] ProductoDto modelo)
        {

            modelo.FecchaReg = DateTime.Now;
            modelo.UsuarioReg = User.Identity?.Name;
            var rsp = await _productoService.Crear(modelo);

            if (rsp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, rsp);
            }
            else
            {
                return BadRequest(rsp);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] ProductoDto modelo)
        {

            modelo.UsuarioReg = User.Identity?.Name;
            modelo.FecchaReg = DateTime.Now;
            modelo.UsuarioMod = User.Identity?.Name;
            modelo.FecchaMod = DateTime.Now;
            var rsp = await _productoService.Editar(modelo);
            if (rsp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, rsp);
            }
            else
            {
                return BadRequest(rsp);
            }
        }
    }
}
