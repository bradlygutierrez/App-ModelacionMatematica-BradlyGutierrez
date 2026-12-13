using Aplicacion.DTOs.Administracion;
using Aplicacion.Interfaces.Administracion;
using Aplicacion.Services.Administracion;
using App_BradlyGutierrez.Utility;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;

namespace App_BradlyGutierrez.Areas.Administracion.Controllers
{
    [Area("Administracion")]

    public class AccesoController : Controller
    {

        private readonly IAccesoRepository _accesoService;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;

        public AccesoController(IAccesoRepository accesoService, IMapper mapper, IConfiguration config)
        {
            _accesoService = accesoService;
            _mapper = mapper;
            _config = config;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {

            //Cambié esta linea para que sea el mismo Nombre de parámetro que en el servicice. 
            var rsp = await _accesoService.ObtenerCredenciales(loginDto);

            if (!rsp.Estado)
            {
                return StatusCode(StatusCodes.Status401Unauthorized, rsp);
            }

            UsuarioDto usuario = _mapper.Map<UsuarioDto>(rsp.Objeto);

            if (usuario != null)
            {
                await AuthHelper.SignInUsuarioAsync(HttpContext, usuario, false);
                return StatusCode(StatusCodes.Status200OK, rsp); //return RedirectToAction("Index", "Dashboard", new { area = usuario.NombreRol });
            }

            ModelState.AddModelError("", "Credenciales inválidas");
            return View();

            //ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            //AuthenticationProperties properties = new AuthenticationProperties()
            //{
            //    AllowRefresh = true,  //permite que la cookie se pueda renovar.
            //    IsPersistent = false  //si es false, la cookie se elimina al cerrar el navegador.
            //                          //Si fuera true, se mantendría (por ejemplo, si el usuario marca "Recordarme"). modelo.MantenerSesion
            //};
        }
    }
}
