
namespace Aplicacion.DTOs.Administracion
{
    public class UsuarioDto
    {
        public int IdUsuario { get; set; }

        public string? Nombrefull { get; set; }

        public string? Username { get; set; }

        public string? Correo { get; set; }

        public int? IdRol { get; set; }

        public String? NombreRol { get; set; }

        public string? Clave { get; set; }

        public string? Sal { get; set; }

        public int? EsActivo { get; set; }

        public DateTime? FechaRegistro { get; set; }

        public String? Password { get; set; }
    }
}
