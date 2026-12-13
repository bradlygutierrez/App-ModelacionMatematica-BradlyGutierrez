using Aplicacion.DTOs.Catalogos;
using Aplicacion.Services.Catalogos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App_BradlyGutierrez.Areas.Catalogos.Controllers
{
    [Authorize(Roles = "Administrador, Responsable de Bodega, Ayudante de Bodega")]
    [Area("Catalogos")]
    public class ModalidadCompraController : Controller
    {
        private readonly ModalidadCompraService _modalidadCompraService;

        public ModalidadCompraController(ModalidadCompraService modalidadCompraService)
        {
            _modalidadCompraService = modalidadCompraService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var resp = await _modalidadCompraService.Lista();

            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, new { data = resp.Data });
            }

            return BadRequest(resp);
        }

        [HttpPost]
        public async Task<IActionResult> Guardar([FromBody] ModalidadCompraDto modelo)
        {
            var resp = await _modalidadCompraService.Guardar(modelo);

            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, resp);
            }

            return BadRequest(resp);
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] ModalidadCompraDto modelo)
        {
            var resp = await _modalidadCompraService.Editar(modelo);

            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, resp);
            }

            return BadRequest(resp);
        }
    }
}
