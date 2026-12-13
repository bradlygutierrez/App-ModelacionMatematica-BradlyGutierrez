
namespace Dominio.Entities
{
    public class Usuario
    {
        public int IdUsuario { get; set; }

        public string? Nombrefull { get; set; }

        public string? Username { get; set; }

        public string? Correo { get; set; }

        public int? IdRol { get; set; }

        public string? Clave { get; set; }

        public string? Sal { get; set; }

        public bool? EsActivo { get; set; }

        public DateTime? FechaRegistro { get; set; }

        public virtual Rol? IdRolNavigation { get; set; }
    }
}
