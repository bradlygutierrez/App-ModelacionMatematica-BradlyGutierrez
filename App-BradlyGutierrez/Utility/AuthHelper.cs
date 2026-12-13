using Aplicacion.DTOs.Administracion;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace App_BradlyGutierrez.Utility
{
    public class AuthHelper
    {
        public static async Task SignInUsuarioAsync(HttpContext httpContext, UsuarioDto usuario, bool mantenerSesion = false)
        {
            //Se crea la lista de claims
            var claims = new List<Claim>  {
            new Claim(ClaimTypes.Name, usuario.Username),
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Role, usuario.NombreRol),
            new Claim(ClaimTypes.Email, usuario.Correo),
            new Claim("NombreFull", usuario.Nombrefull)
        };

            /*
             *  Se crea una identidad basada en los claims anteriores.
                Se especifica que se usará el esquema de autenticación por cookies
             */

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                AllowRefresh = true,  //permite que la cookie se pueda renovar.
                IsPersistent = mantenerSesion  //si es false, la cookie se elimina al cerrar el navegador.
                                               //Si fuera true, se mantendría (por ejemplo, si el usuario marca "Recordarme"). modelo.MantenerSesion
            };

            /* El siguiente paso es firmar al usuario en el sistema y el inicio de sesión.

               🔹 Este método firma al usuario en el sistema.
               🔹 Se crea un ClaimsPrincipal con la identidad y se guarda en una cookie.
               🔹 A partir de aquí, el usuario está autenticado y sus claims estarán disponibles en User.

                    ¿Cómo se usa esto después?
                    Una vez autenticado, puedes acceder a los claims así:
                    User.Identity.Name // usuario.Username
                    User.FindFirst(ClaimTypes.Role)?.Value // usuario.NombreRol

                    Y puedes proteger controladores o acciones con:
                    [Authorize(Roles = "Admin")]
             */

            await httpContext.SignInAsync(
                //CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties
            );
        }
    }
}
