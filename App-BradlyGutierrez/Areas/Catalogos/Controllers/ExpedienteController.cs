using Aplicacion.DTOs.Catalogos;
using Aplicacion.Services.Catalogos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App_BradlyGutierrez.Areas.Catalogos.Controllers
{
    [Authorize(Roles = "Administrador, Responsable de Bodega, Ayudante de Bodega")]
    [Area("Catalogos")]
    public class ExpedienteController : Controller
    {
        private readonly ExpedienteService _expedienteService;

        public ExpedienteController(ExpedienteService expedienteService)
        {
            _expedienteService = expedienteService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            var resp = await _expedienteService.Lista();

            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, new { data = resp.Data });
            }

            return BadRequest(resp);
        }

        [HttpGet]
        public async Task<IActionResult> ListaModalidades()
        {
            var resp = await _expedienteService.ListaModalidades();

            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, new { data = resp.Data });
            }

            return BadRequest(resp);
        }

        [HttpGet]
        public async Task<IActionResult> ListaFuentes()
        {
            var resp = await _expedienteService.ListaFuentes();

            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, new { data = resp.Data });
            }

            return BadRequest(resp);
        }

        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] ExpedienteDto modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.IdExpediente))
            {
                modelo.IdExpediente = DateTime.Now.ToString("yyyyMMddHHmmss");
            }

            var resp = await _expedienteService.Crear(modelo);

            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, resp);
            }

            return BadRequest(resp);
        }

        [HttpPut]
        public async Task<IActionResult> Editar([FromBody] ExpedienteDto modelo)
        {
            var resp = await _expedienteService.Editar(modelo);

            if (resp.Estado)
            {
                return StatusCode(StatusCodes.Status200OK, resp);
            }

            return BadRequest(resp);
        }
    }
}
