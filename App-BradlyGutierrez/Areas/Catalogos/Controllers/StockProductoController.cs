using Aplicacion.Services.Catalogos;
using Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App_BradlyGutierrez.Areas.Catalogos.Controllers
{
    [Authorize(Roles = "Administrador, Responsable de Bodega, Ayudante de Bodega")]
    [Area("Catalogos")]

    public class StockProductoController : Controller
    {
        readonly StockProductoService _stockProductoService; 

        public StockProductoController(StockProductoService stockProductoService)
        {
            _stockProductoService = stockProductoService;
        }


        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var resp = await _stockProductoService.Lista();

            if(resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, new { data = resp.Data });
            }

            return BadRequest(resp);

        }

        [HttpGet]
        public async Task<IActionResult> ListaDeEstantes()
        {
            var resp = await _stockProductoService.ListaDeEstantes();
            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, new { data = resp.Data });
            }
            return BadRequest(resp);
        }


        [HttpGet]
        public async Task<IActionResult> ListaDeProductos()
        {
            var resp = await _stockProductoService.ListaDeProductos();
            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, new { data = resp.Data });
            }
            return BadRequest(resp);
        }

        [HttpGet]
        public async Task<IActionResult> ListaDeProyectos()
        {
            var resp = await _stockProductoService.ListaDeProyectos();
            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, new { data = resp.Data });
            }
            return BadRequest(resp);
        }

        [HttpGet]
        public async Task<IActionResult> ListaDeFuentes()
        {
            var resp = await _stockProductoService.ListaDeFuentes();
            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, new { data = resp.Data });
            }
            return BadRequest(resp);
        }


        [HttpPost]

        public async Task<IActionResult> Registrar([FromBody] StockProductoDto modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.IdStockProducto))
            {
                modelo.IdStockProducto = $"{modelo.CodProducto}-{modelo.CodEstante}-{modelo.CodProyecto:D2}-{modelo.CodFuente:D2}";
            }

            var resp = await _stockProductoService.Crear(modelo);
            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, resp);
            }
            return BadRequest(resp);
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] StockProductoDto modelo)
        {
            var resp = await _stockProductoService.Editar(modelo);
            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, resp);
            }
            return BadRequest(resp);
        }

    }
}
